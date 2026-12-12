using DotnetGeminiSDK.Client.Interfaces;
using DotnetGeminiSDK.Model.Response;
using FakeItEasy;
using StudyfiedBackend.Controllers.Gemini;

namespace StudyfiedBackendUnitTests.Tests.Gemini
{
    public class GenericGeminiClientTests
    {
        [Fact]
        public async Task GetTextPromptStopsAfterMaxAttempts()
        {
            var gemini = A.Fake<IGeminiClient>();
            A.CallTo(gemini).WithReturnType<Task<GeminiMessageResponse>>().Returns(Task.FromResult<GeminiMessageResponse>(null!));

            await Assert.ThrowsAsync<Exception>(() => GenericGeminiClient.GetTextPrompt(gemini, "topic"));

            A.CallTo(gemini).MustHaveHappened(GenericGeminiClient.MaxAttempts, Times.Exactly);
        }
    }
}
