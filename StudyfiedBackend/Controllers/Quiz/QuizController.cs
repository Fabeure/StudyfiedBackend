using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.Quize
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class QuizController : ControllerBase
    {
        private readonly IQuizService quizService;
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public QuizController(IQuizService quizService)
        {
            this.quizService = quizService;
        }

        [HttpPost("getQuiz")]
        public Task<BaseResponse<Quiz>> get(string topic, string difficulty, int numberOfQuestion)
        {
            return quizService.getQuiz(topic, difficulty, numberOfQuestion);
        }

        [HttpPost("persistQuiz")]
        public Task<PrimitiveBaseResponse<bool>> persistQuiz(Quiz quizWithUserId)
        {
            return quizService.persistQuiz(quizWithUserId, UserId);
        }

        [HttpGet("getExistingQuiz")]
        public Task<BaseResponse<Quiz>> getExistingQuiz(string id)
        {
            return quizService.getExistingQuiz(id, UserId);
        }

        [HttpGet("getBatchExistingQuiz")]
        public Task<BaseResponse<List<Quiz>>> getBatchExistingQuiz(string[] id)
        {
            return quizService.getBatchExistingQuiz(id, UserId);
        }

        [HttpGet("getQuizzesByUserId")]
        public Task<BaseResponse<List<Quiz>>> getQuizzesByUserId()
        {
            return quizService.getQuizzesByUserId(UserId);
        }

        [HttpPut("updateQuiz")]
        public Task<PrimitiveBaseResponse<bool>> updateQuiz(Quiz quiz)
        {
            return quizService.updateQuiz(quiz, UserId);
        }

        [HttpDelete("deleteQuiz")]
        public Task<PrimitiveBaseResponse<bool>> deleteQuiz(string id)
        {
            return quizService.deleteQuiz(id, UserId);
        }

        [HttpDelete("deleteBatchQuiz")]
        public Task<PrimitiveBaseResponse<bool>> deleteBatchQuiz(string[] id)
        {
            return quizService.deleteBatchQuiz(id, UserId);
        }

    }
}
