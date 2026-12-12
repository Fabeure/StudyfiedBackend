using FluentAssertions;
using StudyfiedBackendUnitTests.Helpers;
using StudyfiedBackendUnitTests.Mock.DataLayer;
using System.Net;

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

            var response = await client.PostAsync($"{URLEnums.FLASHCARDS}/generateFlashCard?topic=history&numberOfFlashCards=1", null);

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }
    }
}
