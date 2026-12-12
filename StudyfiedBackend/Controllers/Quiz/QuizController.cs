using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.Quize
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuizController : ControllerBase
    {
        private readonly IQuizService quizService;

        public QuizController(IQuizService quizService)
        {
            this.quizService = quizService;
        }

        [Authorize]
        [HttpPost("getQuiz")]
        public Task<BaseResponse<Quiz>> get(string topic, string difficulty, int numberOfQuestion)
        {
            return quizService.getQuiz(topic, difficulty, numberOfQuestion);
        }

        [HttpPost("persistQuiz")]
        public Task<PrimitiveBaseResponse<bool>> persistQuiz(Quiz quizWithUserId)
        {
            return quizService.persistQuiz(quizWithUserId);
        }

        [HttpGet("getExistingQuiz")]
        public Task<BaseResponse<Quiz>> getExistingQuiz(string id)
        {
            return quizService.getExistingQuiz(id);
        }

        [HttpGet("getBatchExistingQuiz")]
        public Task<BaseResponse<List<Quiz>>> getBatchExistingQuiz(string[] id)
        {
            return quizService.getBatchExistingQuiz(id);
        }

        [HttpGet("getQuizzesByUserId")]
        public Task<BaseResponse<List<Quiz>>> getQuizzesByUserId(string userId)
        {
            return quizService.getQuizzesByUserId(userId);
        }

        [HttpGet("getAllQuizzes")]
        public Task<BaseResponse<List<Quiz>>> getAllQuizzes()
        {
            return quizService.getAllQuizzes();
        }

        [HttpPut("updateQuiz")]
        public Task<PrimitiveBaseResponse<bool>> updateQuiz(Quiz quiz)
        {
            return quizService.updateQuiz(quiz);
        }

        [HttpDelete("deleteQuiz")]
        public Task<PrimitiveBaseResponse<bool>> deleteQuiz(string id)
        {
            return quizService.deleteQuiz(id);
        }

        [HttpDelete("deleteBatchQuiz")]
        public Task<PrimitiveBaseResponse<bool>> deleteBatchQuiz(string[] id)
        {
            return quizService.deleteBatchQuiz(id);
        }

    }
}
