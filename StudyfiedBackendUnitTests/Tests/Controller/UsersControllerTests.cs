using FluentAssertions;
using MongoDB.Driver;
using StudyfiedBackend.Models;
using StudyfiedBackendUnitTests.Helpers;
using StudyfiedBackendUnitTests.Mock.DataLayer;
using System.Net;

namespace StudyfiedBackendUnitTests.Tests.Controller
{
    [Collection("Database collection")]
    public class UsersControllerTests : IDisposable
    {
        private readonly FakeServiceWithInMemoryDataLayer fakeClientWithInMemoryDataLayer;

        public UsersControllerTests(FakeServiceWithInMemoryDataLayer fakeClientWithInMemoryDataLayer)
        {
            this.fakeClientWithInMemoryDataLayer = fakeClientWithInMemoryDataLayer;
        }

        [Fact]
        public async Task GetMyUserDoesNotExposePasswordHash()
        {
            var user = new ApplicationUser { Id = Guid.NewGuid(), Name = "Test User", Email = "test@example.com", PasswordHash = "secret-hash" };
            await fakeClientWithInMemoryDataLayer.Database.GetCollection<ApplicationUser>("Users").InsertOneAsync(user);
            var client = fakeClientWithInMemoryDataLayer.CreateClient(fakeClientWithInMemoryDataLayer.JwtKey, userId: user.Id.ToString());

            var response = await client.GetAsync($"{URLEnums.USERS}/{user.Id}");
            var body = await response.Content.ReadAsStringAsync();

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            body.Should().Contain("Test User").And.NotContain("secret-hash");
        }

        public void Dispose() => fakeClientWithInMemoryDataLayer.ResetDatabase();
    }
}
