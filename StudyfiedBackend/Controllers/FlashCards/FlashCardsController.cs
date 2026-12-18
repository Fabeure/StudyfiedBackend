using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.FlashCards
{
    [Authorize]
    [Route("api/v1/flashcards")]
    [ApiController]
    public class FlashCardsController : ControllerBase
    {
        private readonly IFlashCardsService flashCardsService;
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public FlashCardsController(IFlashCardsService flashCardsService)
        {
            this.flashCardsService = flashCardsService;
        }

        [HttpPost("generate")]
        public Task<BaseResponse<FlashCard>> generateFlashCard([Required] string topic, int numberOfFlashCards)
        {
            return flashCardsService.generateFlashCard(topic, numberOfFlashCards);
        }

        [HttpPost]
        public Task<BaseResponse<FlashCard>> persistFlashCard(FlashCard flashCardWithUserId)
        {
            return flashCardsService.persistFlashCard(flashCardWithUserId, UserId);
        }

        [HttpGet("{id}")]
        public Task<BaseResponse<FlashCard>> getFlashCardById(string id)
        {
            return flashCardsService.getFlashCardById(id, UserId);
        }

        [HttpGet]
        public Task<BaseResponse<List<FlashCard>>> getFlashCardsByUserId()
        {
            return flashCardsService.getFlashCardsByUserId(UserId);
        }

        [HttpPut("{id}")]
        public Task<PrimitiveBaseResponse<bool>> updateFlashCard(string id, FlashCard flashCard)
        {
            flashCard.Id = id;
            return flashCardsService.updateFlashCard(flashCard, UserId);
        }

        [HttpDelete("{id}")]
        public Task<PrimitiveBaseResponse<bool>> deleteFlashCard(string id)
        {
            return flashCardsService.deleteFlashCard(id, UserId);
        }

        [HttpDelete]
        public Task<PrimitiveBaseResponse<bool>> batchDeleteFlashCards([FromQuery] string[] id)
        {
            return flashCardsService.batchDeleteFlashCards(id, UserId);
        }

    }
}
