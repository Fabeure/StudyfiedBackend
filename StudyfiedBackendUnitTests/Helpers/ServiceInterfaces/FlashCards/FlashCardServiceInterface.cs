using AspNetCore.Identity.MongoDbCore.Models;
using DotnetGeminiSDK.Model.Request;
using Newtonsoft.Json;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace StudyfiedBackendUnitTests.Helpers.ServiceInterfaces.FlashCards
{
    internal class FlashCardServiceInterface : BaseServiceInterface
    {
        public FlashCardServiceInterface(HttpClient client) : base(client) {}

        public BaseResponse<List<FlashCard>> getBatchExistingFlashCard(HttpClient client, string[] id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<FlashCard>> getMyFlashCards()
        {
            var url = $"{URLEnums.FLASHCARDS}/getFlashCardsByUserId";
            var response = await _httpClient.GetAsync(url);

            BaseResponse<List<FlashCard>>? deserializedResponse = await response.Content.ReadFromJsonAsync<BaseResponse<List<FlashCard>>>();

            if (deserializedResponse == null || deserializedResponse.ResultItem == null) { throw new Exception(message: "Error deserializing response. Please check your return type"); }
            return deserializedResponse.ResultItem;
        }

        public async Task<bool?> updateFlashCard(FlashCard flashCardToUpdate)
        {
            var url = $"{URLEnums.FLASHCARDS}/updateFlashCard";

            // Prepare JSON string from FlashCard object
            var jsonContent = JsonConvert.SerializeObject(flashCardToUpdate);
            var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync(url, stringContent);
            PrimitiveBaseResponse<bool>? deserializedResponse = await response.Content.ReadFromJsonAsync<PrimitiveBaseResponse<bool>>();

            if (deserializedResponse == null) { throw new Exception(message: "Error deserializing response. Please check your return type"); }
            return deserializedResponse.ResultItem;
        }

        public async Task<FlashCard?> getFlashCardById(string id)
        {
            var url = $"{URLEnums.FLASHCARDS}/getFlashCardById?{nameof(id)}={id}";

            var response = await _httpClient.GetAsync(url);

            BaseResponse<FlashCard>? deserializedResponse = await response.Content.ReadFromJsonAsync<BaseResponse<FlashCard>>();

            if (deserializedResponse == null || deserializedResponse.ResultItem == null) { throw new Exception(message: "Error deserializing response. Please check your return type"); }
            return deserializedResponse.ResultItem;
        }

        public async Task<FlashCard> generateFlashCard(string topic, int numberOfFlashCards)
        {
            var url = $"{URLEnums.FLASHCARDS}/generateFlashCard?{nameof(topic)}={topic}&{nameof(numberOfFlashCards)}={numberOfFlashCards}";

            var response = await _httpClient.PostAsync(url, null);

            BaseResponse<FlashCard>? deserializedResponse = await response.Content.ReadFromJsonAsync<BaseResponse<FlashCard>>();

            if (deserializedResponse == null || deserializedResponse.ResultItem == null) { throw new Exception(message: "Error deserializing response. Please check your return type"); }
            return deserializedResponse.ResultItem;
        }

        public async Task<bool?> persistFlashCard(FlashCard flashCardWithUserId)
        {
            var url = $"{URLEnums.FLASHCARDS}/persistFlashCard";

            // Prepare JSON string from FlashCard object
            var jsonContent = JsonConvert.SerializeObject(flashCardWithUserId);
            var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, stringContent);
            PrimitiveBaseResponse<bool>? deserializedResponse = await response.Content.ReadFromJsonAsync<PrimitiveBaseResponse<bool>>();

            if (deserializedResponse == null) { throw new Exception(message: "Error deserializing response. Please check your return type"); }
            return deserializedResponse.ResultItem;
        }

        public async Task<bool?> deleteFlashCard(string id)
        {
            var url = $"{URLEnums.FLASHCARDS}/deleteFlashCard?{nameof(id)}={id}";
            var response = await _httpClient.DeleteAsync(url);

            PrimitiveBaseResponse<bool>? deserializedResponse = await response.Content.ReadFromJsonAsync<PrimitiveBaseResponse<bool>>();

            if (deserializedResponse == null) { throw new Exception(message: "Error deserializing response. Please check your return type"); }
            return deserializedResponse.ResultItem;
        }

        public async Task<bool?> batchDeleteFlashCards(IEnumerable<string> ids)
        {
            var url = $"{URLEnums.FLASHCARDS}/batchDeleteFlashCards";

            // Prepare JSON string from FlashCard object
            var jsonContent = JsonConvert.SerializeObject(ids);
            var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");


            var response = await _httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Delete, url) { Content = stringContent });

            PrimitiveBaseResponse<bool>? deserializedResponse = await response.Content.ReadFromJsonAsync<PrimitiveBaseResponse<bool>>();

            if (deserializedResponse == null) { throw new Exception(message: "Error deserializing response. Please check your return type"); }
            return deserializedResponse.ResultItem;
        }
    }
}
