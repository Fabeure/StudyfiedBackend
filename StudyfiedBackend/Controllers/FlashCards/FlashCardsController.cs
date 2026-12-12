using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.FlashCards
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class FlashCardsController : ControllerBase
    {
        private readonly IFlashCardsService flashCardsService;
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public FlashCardsController(IFlashCardsService flashCardsService)
        {
            this.flashCardsService = flashCardsService;
        }

        [HttpPost("generateFlashCard")]
        public Task<BaseResponse<FlashCard>> generateFlashCard(string topic, int numberOfFlashCards)
        {
            return flashCardsService.generateFlashCard(topic, numberOfFlashCards);
        }

        [HttpPost("persistFlashCard")]
        public Task<PrimitiveBaseResponse<bool>> persistFlashCard(FlashCard flashCardWithUserId)
        {
            return flashCardsService.persistFlashCard(flashCardWithUserId, UserId);
        }

        [HttpGet("getFlashCardById")]
        public Task<BaseResponse<FlashCard>> getFlashCardById(string id)
        {
            return flashCardsService.getFlashCardById(id, UserId);
        }

        [HttpGet("getFlashCardsByUserId")]
        public Task<BaseResponse<List<FlashCard>>> getFlashCardsByUserId()
        {
            return flashCardsService.getFlashCardsByUserId(UserId);
        }

        [HttpPut("updateFlashCard")]
        public Task<PrimitiveBaseResponse<bool>> updateFlashCard(FlashCard flashCard)
        {
            return flashCardsService.updateFlashCard(flashCard, UserId);
        }

        [HttpDelete("deleteFlashCard")]
        public Task<PrimitiveBaseResponse<bool>> deleteFlashCard(string id)
        {
            return flashCardsService.deleteFlashCard(id, UserId);
        }

        [HttpDelete("batchDeleteFlashCards")]
        public Task<PrimitiveBaseResponse<bool>> batchDeleteFlashCards(string[] ids)
        {
            return flashCardsService.batchDeleteFlashCards(ids, UserId);
        }

    }
}
