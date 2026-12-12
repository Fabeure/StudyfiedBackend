using DotnetGeminiSDK.Client.Interfaces;
using DotnetGeminiSDK.Model.Response;
using FakeItEasy;
using FluentAssertions;
using StudyfiedBackend.Controllers.Gemini;
using System.Diagnostics;

namespace StudyfiedBackendUnitTests.Tests.Gemini
{
    public class GenericGeminiClientTests
    {
        [Fact]
        public async Task GetTextPromptBacksOffAndStopsAfterMaxAttempts()
        {
            var gemini = A.Fake<IGeminiClient>();
            A.CallTo(gemini).WithReturnType<Task<GeminiMessageResponse>>().Returns(Task.FromResult<GeminiMessageResponse>(null!));
            var stopwatch = Stopwatch.StartNew();

            await Assert.ThrowsAsync<Exception>(() => GenericGeminiClient.GetTextPrompt(gemini, "topic"));

            A.CallTo(gemini).MustHaveHappened(GenericGeminiClient.MaxAttempts, Times.Exactly);
            // 0.5s + 1s of backoff between the 3 attempts
            stopwatch.Elapsed.Should().BeGreaterThan(TimeSpan.FromSeconds(1.4));
        }
    }
}
