using FluentAssertions;
using MongoDB.Bson;
using MongoDB.Driver;
using StudyfiedBackend.Dtos;
using StudyfiedBackendUnitTests.Helpers;
using StudyfiedBackendUnitTests.Mock.DataLayer;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace StudyfiedBackendUnitTests.Tests.Controller
{
    [Collection("Database collection")]
    public class AuthenticationControllerTests
    {
        private readonly FakeServiceWithInMemoryDataLayer fakeClientWithInMemoryDataLayer;

        public AuthenticationControllerTests(FakeServiceWithInMemoryDataLayer fakeClientWithInMemoryDataLayer)
        {
            this.fakeClientWithInMemoryDataLayer = fakeClientWithInMemoryDataLayer;
        }

        [Theory]
        [InlineData(null)]
        [InlineData("a-forged-key-that-the-server-does-not-know")]
        public async Task ProtectedEndpointRejectsMissingOrForgedToken(string? signingKey)
        {
            var client = fakeClientWithInMemoryDataLayer.CreateClient(signingKey);

            var response = await client.PostAsync($"{URLEnums.FLASHCARDS}/generate?topic=history&numberOfFlashCards=1", null);

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Theory]
        [InlineData("Development", HttpStatusCode.OK)]
        [InlineData("Production", HttpStatusCode.Unauthorized)]
        public async Task DevAuthBypassOnlyWorksInDevelopment(string environment, HttpStatusCode expected)
        {
            var client = fakeClientWithInMemoryDataLayer.CreateClientWithDevAuthBypass(environment);

            var response = await client.PostAsync($"{URLEnums.FLASHCARDS}/generate?topic=history&numberOfFlashCards=1", null);

            response.StatusCode.Should().Be(expected);
        }

        private const string Password = "Correct-Pass1";

        [Fact]
        public async Task LoginRejectsWrongPassword()
        {
            var client = fakeClientWithInMemoryDataLayer.CreateClient(null);
            var email = await RegisterAsync(client);

            (await LoginAsync(client, email, "Wrong-Pass1")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await LoginAsync(client, email, Password)).StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task LoginLocksOutAfterFiveWrongPasswords()
        {
            var client = fakeClientWithInMemoryDataLayer.CreateClient(null);
            var email = await RegisterAsync(client);

            for (var i = 0; i < 5; i++)
                await LoginAsync(client, email, "Wrong-Pass1");

            (await LoginAsync(client, email, Password)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task RefreshReturnsWorkingTokens()
        {
            var client = fakeClientWithInMemoryDataLayer.CreateClient(null);
            var login = await RegisterAndLoginAsync(client);

            var response = await RefreshAsync(client, login.RefreshToken);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var refreshed = (await response.Content.ReadFromJsonAsync<LoginResponse>())!;
            refreshed.RefreshToken.Should().NotBe(login.RefreshToken);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", refreshed.AccessToken);
            (await client.PostAsync($"{URLEnums.FLASHCARDS}/generate?topic=history&numberOfFlashCards=1", null)).StatusCode.Should().Be(HttpStatusCode.OK);
            (await RefreshAsync(client, refreshed.RefreshToken)).StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task RefreshRejectsAnAlreadyUsedToken()
        {
            var client = fakeClientWithInMemoryDataLayer.CreateClient(null);
            var login = await RegisterAndLoginAsync(client);

            (await RefreshAsync(client, login.RefreshToken)).StatusCode.Should().Be(HttpStatusCode.OK);
            (await RefreshAsync(client, login.RefreshToken)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task RefreshRejectsATokenAfterLogout()
        {
            var client = fakeClientWithInMemoryDataLayer.CreateClient(null);
            var login = await RegisterAndLoginAsync(client);

            (await LogoutAsync(client, login.RefreshToken)).StatusCode.Should().Be(HttpStatusCode.NoContent);
            (await RefreshAsync(client, login.RefreshToken)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
            (await LogoutAsync(client, "unknown-token")).StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task RefreshRejectsAGarbageToken()
        {
            var client = fakeClientWithInMemoryDataLayer.CreateClient(null);

            (await RefreshAsync(client, "garbage")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task RefreshTokenIsStoredHashedWithADateExpiry()
        {
            var client = fakeClientWithInMemoryDataLayer.CreateClient(null);
            var login = await RegisterAndLoginAsync(client);

            var stored = await fakeClientWithInMemoryDataLayer.Database.GetCollection<BsonDocument>("RefreshTokens")
                .Find(Builders<BsonDocument>.Filter.Eq("UserId", login.UserId)).SingleAsync();

            stored.ToJson().Should().NotContain(login.RefreshToken);
            // The TTL index only deletes BSON dates.
            stored["ExpiresAt"].IsBsonDateTime.Should().BeTrue();
        }

        private static async Task<LoginResponse> RegisterAndLoginAsync(HttpClient client)
        {
            var response = await LoginAsync(client, await RegisterAsync(client), Password);
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            return (await response.Content.ReadFromJsonAsync<LoginResponse>())!;
        }

        private static Task<HttpResponseMessage> RefreshAsync(HttpClient client, string refreshToken)
            => client.PostAsJsonAsync($"{URLEnums.AUTH}/refresh", new { RefreshToken = refreshToken });

        private static Task<HttpResponseMessage> LogoutAsync(HttpClient client, string refreshToken)
            => client.PostAsJsonAsync($"{URLEnums.AUTH}/logout", new { RefreshToken = refreshToken });

        private static async Task<string> RegisterAsync(HttpClient client)
        {
            var email = $"{Guid.NewGuid():N}@example.com";
            var response = await client.PostAsJsonAsync($"{URLEnums.AUTH}/register", new { FullName = "Test User", Email = email, Password, ConfirmPassword = Password });
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            return email;
        }

        private static Task<HttpResponseMessage> LoginAsync(HttpClient client, string email, string password)
            => client.PostAsJsonAsync($"{URLEnums.AUTH}/login", new { Email = email, Password = password });
    }
}
