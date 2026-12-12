using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.FlashCards
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlashCardsController : ControllerBase
    {
        private readonly IFlashCardsService flashCardsService;

        public FlashCardsController(IFlashCardsService flashCardsService)
        {
            this.flashCardsService = flashCardsService;
        }

        [Authorize]
        [HttpPost("generateFlashCard")]
        public Task<BaseResponse<FlashCard>> generateFlashCard(string topic, int numberOfFlashCards)
        {
            return flashCardsService.generateFlashCard(topic, numberOfFlashCards);
        }

        [Authorize]
        [HttpPost("persistFlashCard")]
        public Task<PrimitiveBaseResponse<bool>> persistFlashCard(FlashCard flashCardWithUserId)
        {
            return flashCardsService.persistFlashCard(flashCardWithUserId);
        }

        [HttpGet("getFlashCardById")]
        public Task<BaseResponse<FlashCard>> getFlashCardById(string id)
        {
            return flashCardsService.getFlashCardById(id);
        }

        [Authorize]
        [HttpGet("getFlashCardsByUserId")]
        public Task<BaseResponse<List<FlashCard>>> getFlashCardsByUserId(string userId)
        {
            return flashCardsService.getFlashCardsByUserId(userId);
        }

        [HttpGet("getAllFlashCards")]
        public Task<BaseResponse<List<FlashCard>>> getAllFlashCards()
        {
            return flashCardsService.getAllFlashCards();
        }

        [HttpPut("updateFlashCard")]
        public Task<PrimitiveBaseResponse<bool>> updateFlashCard(FlashCard flashCard)
        {
            return flashCardsService.updateFlashCard(flashCard);
        }

        [HttpDelete("deleteFlashCard")]
        public Task<PrimitiveBaseResponse<bool>> deleteFlashCard(string id)
        {
            return flashCardsService.deleteFlashCard(id);
        }

        [HttpDelete("batchDeleteFlashCards")]
        public Task<PrimitiveBaseResponse<bool>> batchDeleteFlashCards(string[] ids)
        {
            return flashCardsService.batchDeleteFlashCards(ids);
        }

    }
}
