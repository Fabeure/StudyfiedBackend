using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Models;
using System.Net.Http.Json;

namespace StudyfiedBackendUnitTests.Helpers.ServiceInterfaces.FlashCards
{
    internal class QuizServiceInterface : BaseServiceInterface
    {
        public QuizServiceInterface(HttpClient client) : base(client) { }


        public async Task<Quiz> generateQuiz(string topic, string difficulty, int numberOfQuestion)
        {
            var url = $"{URLEnums.QUIZ}/generate?{nameof(topic)}={topic}&{nameof(difficulty)}={difficulty}&{nameof(numberOfQuestion)}={numberOfQuestion}";

            var response = await _httpClient.PostAsync(url, null);

            BaseResponse<Quiz>? deserializedResponse = await response.Content.ReadFromJsonAsync<BaseResponse<Quiz>>();

            if (deserializedResponse == null || deserializedResponse.ResultItem == null) { throw new Exception(message: "Error deserializing response. Please check your return type"); }
            return deserializedResponse.ResultItem;
        }
    }
}
