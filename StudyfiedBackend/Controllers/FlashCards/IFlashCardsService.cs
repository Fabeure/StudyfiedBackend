using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.FlashCards
{
    public interface IFlashCardsService
    {
        public Task<BaseResponse<FlashCard>> generateFlashCard(string topic, int numberOfFlashCards, string token);
        public Task<PrimitiveBaseResponse<bool>> persistFlashCard(FlashCard flashCardWithUserId, string token);
        public Task<BaseResponse<FlashCard>> getFlashCardById(string id);
        public Task<BaseResponse<List<FlashCard>>> getBatchFlashCardsByIds(string[] ids);
        public Task<BaseResponse<List<FlashCard>>> getFlashCardsByUserId(string userId, string token);
        public Task<BaseResponse<List<FlashCard>>> getAllFlashCards();
        public Task<PrimitiveBaseResponse<bool>> deleteFlashCard(string id);
        public Task<PrimitiveBaseResponse<bool>> batchDeleteFlashCards(string[] ids);
        public Task<PrimitiveBaseResponse<bool>> updateFlashCard(FlashCard updatedFlashCard);
    }
}
