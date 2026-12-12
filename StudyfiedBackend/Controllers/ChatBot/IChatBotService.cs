using StudyfiedBackend.BaseResponse;
namespace StudyfiedBackend.Controllers.ChatBot
{
    public interface IChatBotService
    {
        public Task<BaseResponse<string>> getChatResponse(string conversation, string token);
    }
}
