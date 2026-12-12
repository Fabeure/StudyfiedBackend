using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Dtos;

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
        public Task<BaseResponse<string>> generateResponse(ChatReplyRequest request)
        {
            return _chatBotService.getChatResponse(request.Conversation);
        }
    }
}
