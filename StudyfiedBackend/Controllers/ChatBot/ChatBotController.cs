using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyfiedBackend.BaseResponse;

namespace StudyfiedBackend.Controllers.ChatBot
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatBotController
    {
        private readonly IChatBotService _chatBotService;

        public ChatBotController(IChatBotService chatBotService)
        {
            _chatBotService = chatBotService;
        }

        [Authorize]
        [HttpGet("generateResponse")]
        public Task<BaseResponse<string>> generateResponse(string conversation)
        {
            return _chatBotService.getChatResponse(conversation);
        }
    }
}
