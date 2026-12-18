using FluentAssertions;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackendUnitTests.Mock.DataLayer;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace StudyfiedBackendUnitTests.Tests.Controller
{
    [Collection("Database collection")]
    public class InputValidationTests
    {
        private readonly FakeServiceWithInMemoryDataLayer fakeClientWithInMemoryDataLayer;

        public InputValidationTests(FakeServiceWithInMemoryDataLayer fakeClientWithInMemoryDataLayer)
        {
            this.fakeClientWithInMemoryDataLayer = fakeClientWithInMemoryDataLayer;
        }

        [Theory]
        [InlineData("api/v1/flashcards/generate?numberOfFlashCards=3", null, "topic")]
        [InlineData("api/v1/resumes/generate", "[]", "encodedImages")]
        [InlineData("api/v1/resumes/generate", "[\"\"]", "encodedImages")]
        public async Task InvalidInputReturnsBadRequestWithMessage(string url, string? jsonBody, string field)
        {
            var content = jsonBody == null ? null : new StringContent(jsonBody, Encoding.UTF8, "application/json");

            var response = await fakeClientWithInMemoryDataLayer.FakeHttpClient.PostAsync(url, content);
            var body = await response.Content.ReadFromJsonAsync<BaseResponse<object>>();

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            body!.ResultCode.Should().Be(ResultCodeEnum.BadRequest);
            body.UserMessage.Should().Contain(field);
        }
    }
}
