using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.FlashCards
{
    public interface IFlashCardsService
    {
        public Task<BaseResponse<FlashCard>> generateFlashCard(string topic, int numberOfFlashCards);
        public Task<PrimitiveBaseResponse<bool>> persistFlashCard(FlashCard flashCardWithUserId, string userId);
        public Task<BaseResponse<FlashCard>> getFlashCardById(string id, string userId);
        public Task<BaseResponse<List<FlashCard>>> getFlashCardsByUserId(string userId);
        public Task<PrimitiveBaseResponse<bool>> deleteFlashCard(string id, string userId);
        public Task<PrimitiveBaseResponse<bool>> batchDeleteFlashCards(string[] ids, string userId);
        public Task<PrimitiveBaseResponse<bool>> updateFlashCard(FlashCard updatedFlashCard, string userId);
    }
}
