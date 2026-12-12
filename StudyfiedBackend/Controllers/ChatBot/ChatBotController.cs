using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyfiedBackend.BaseResponse;

namespace StudyfiedBackend.Controllers.ChatBot
{
    [Route("api/v1/chatbot")]
    [ApiController]
    public class ChatBotController
    {
        private readonly IChatBotService _chatBotService;

        public ChatBotController(IChatBotService chatBotService)
        {
            _chatBotService = chatBotService;
        }

        [Authorize]
        [HttpPost("replies")]
        public Task<BaseResponse<string>> generateResponse(string conversation)
        {
            return _chatBotService.getChatResponse(conversation);
        }
    }
}
