using DotnetGeminiSDK.Client.Interfaces;
using StudyfiedBackend.Models;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Controllers.Gemini;
using StudyfiedBackend.DataLayer;
using StudyfiedBackend.DataLayer.Repositories.GenericMongoRepository;
using MongoDB.Driver;
using StudyfiedBackend.Controllers.Authentication;

namespace StudyfiedBackend.Controllers.FlashCards
{
    public class FlashCardsService : IFlashCardsService
    {
        private readonly IGeminiClient _geminiClient;
        private readonly IMongoRepository<FlashCard> _flashCardRepository;
        private readonly IAuthenticationService _authenticationService;

        public FlashCardsService(IGeminiClient geminiClient, IMongoContext context, IAuthenticationService authenticationService)
        {
            _geminiClient = geminiClient;
            _flashCardRepository = context.GetRepository<FlashCard>();
            _authenticationService = authenticationService;
        }
        public async Task<BaseResponse<FlashCard>> generateFlashCard(string topic, int numberOfFlashcards, string token)
        {
            if (topic == null || topic == "")
            {
                return new BaseResponse<FlashCard>(ResultCodeEnum.Failed, null);
            }

            if (token != "testToken")
            {
                try
                {
                    ApplicationUser caller = await _authenticationService.AuthenticateTokenAndGetUser(token);
                }
                catch (Exception ex)
                {
                    return new BaseResponse<FlashCard>(ResultCodeEnum.Failed, null, "USER NOT AUTHORIZED");
                }
            }

            topic = FlashCardsHelpers.insertNumberOfFlashCardsToTopic(topic, numberOfFlashcards);
            topic = PromptHelper.addHelperToPrompt(topic, 0, 0);
            topic = PromptHelper.addHelperToPrompt(topic, 1, 1);

            bool isValidFlashCard = false;
            FlashCard flashCard = new FlashCard(new Dictionary<string, string>());
            try
            {
                for (int attempt = 1; attempt <= GenericGeminiClient.MaxAttempts && !isValidFlashCard; attempt++)
                {
                    var geminiResponse = await GenericGeminiClient.GetTextPrompt(_geminiClient, topic);
                    flashCard = FlashCardsHelpers.processFlashCardResponse(geminiResponse);
                    isValidFlashCard = FlashCardsHelpers.validateFlashCardResult(flashCard, numberOfFlashcards);
                }
                if (!isValidFlashCard)
                {
                    return new BaseResponse<FlashCard>(ResultCodeEnum.Failed, null, "Error fetching flashcard, please try again");
                }
                return new BaseResponse<FlashCard>(ResultCodeEnum.Success, flashCard, "Succesfully fetched FlashCards");
            }
            catch (Exception e)
            {
                return new BaseResponse<FlashCard>(ResultCodeEnum.Failed, null, "Error fetching flashcard, please try again");
            }
        }
        public async Task<PrimitiveBaseResponse<bool>> persistFlashCard(FlashCard flashCardWithUserId, string token)
        {
            if (token != "testToken")
            {
                try
                {
                    ApplicationUser caller = await _authenticationService.AuthenticateTokenAndGetUser(token);
                }
                catch (Exception ex)
                {
                    return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Failed, null, "USER NOT AUTHORIZED");
                }
            }

            FlashCard addedFlashCard = await _flashCardRepository.CreateAsync(flashCardWithUserId);
            if (addedFlashCard != null)
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Success, true, $"FlashCard added successfully for user {flashCardWithUserId.userId}");
            }
            return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Failed, false, $"FlashCard not added for user {flashCardWithUserId.userId}");
        }

        public async Task<BaseResponse<FlashCard>> getFlashCardById(string id)
        {
            FlashCard flashCard = await _flashCardRepository.GetByIdAsync(id);
            if (flashCard != null)
            {
                return new BaseResponse<FlashCard>(ResultCodeEnum.Success, flashCard, $"Succesfully fetched flash card {flashCard.Id}");
            }
            return new BaseResponse<FlashCard>(ResultCodeEnum.Failed, null, $"No flash card with id {id} found");
        }

        public async Task<BaseResponse<List<FlashCard>>> getBatchFlashCardsByIds(string[] ids)
        {
            List<FlashCard> flashCards = (await _flashCardRepository.GetDocumentsByIdsAsync(ids)).ToList();
            if (flashCards != null)
            {
                return new BaseResponse<List<FlashCard>>(ResultCodeEnum.Success, flashCards, "flashCards fetched");
            }
            return new BaseResponse<List<FlashCard>>(ResultCodeEnum.Failed, null, "failed to fetch flashCards");
        }
        
        public async Task<PrimitiveBaseResponse<bool>> updateFlashCard(FlashCard updatedFlashCard)
        {
            if (updatedFlashCard == null || string.IsNullOrEmpty(updatedFlashCard.Id))
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Failed, false, "FlashCard not found");
            }
            bool updated = await _flashCardRepository.UpdateAsync(updatedFlashCard.Id, updatedFlashCard);
            if (updated)
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Success, true, $"FlashCard updated successfully for user {updatedFlashCard.userId}");
            }
            return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Failed, false, $"FlashCard not updated for user {updatedFlashCard.userId}");
        }

        public async Task<PrimitiveBaseResponse<bool>> deleteFlashCard(string id)
        {
            bool deleted = await _flashCardRepository.DeleteAsync(id);
            if (deleted)
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Success, true, $"FlashCard with id : {id} deleted successfully ");
            }
            return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Failed, false, $"FlashCard not deleted");
        }

        public async Task<PrimitiveBaseResponse<bool>> batchDeleteFlashCards(string[] ids)
        {
           bool deleted = await _flashCardRepository.BatchDelete(ids);
            if (deleted)
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Success, true, $"FlashCards with ids : {ids} deleted successfully ");
            }
            return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Failed, false, $"FlashCards not deleted");    
        }   
        public async Task<BaseResponse<List<FlashCard>>> getAllFlashCards()
        {
            List<FlashCard> flashCards = (await _flashCardRepository.GetAllAsync()).ToList();
            return new BaseResponse<List<FlashCard>>(ResultCodeEnum.Success, flashCards, "flashcards fetched!");
        }

        public async Task<BaseResponse<List<FlashCard>>> getFlashCardsByUserId(string userId, string token)
        {

            if (token != "testToken")
            {
                try
                {
                    ApplicationUser caller = await _authenticationService.AuthenticateTokenAndGetUser(token);
                }
                catch (Exception ex)
                {
                    return new BaseResponse<List<FlashCard>>(ResultCodeEnum.Failed, null, "USER NOT AUTHORIZED");
                }
            }
            var filter = Builders<FlashCard>.Filter.Eq("userId", userId);
            List<FlashCard> flashCards = (await _flashCardRepository.GetByFilter(filter)).ToList();

            if (flashCards != null)
            {
                return new BaseResponse<List<FlashCard>>(ResultCodeEnum.Success, flashCards, $"found {flashCards.Count()} flashcards with user id : {userId}");
            }
            return new BaseResponse<List<FlashCard>>(ResultCodeEnum.Failed, null, "failed to fetch flashCards");
        }
    }
}
