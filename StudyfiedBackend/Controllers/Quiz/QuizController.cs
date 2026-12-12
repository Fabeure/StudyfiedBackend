using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.Quize
{
    [Authorize]
    [Route("api/v1/quizzes")]
    [ApiController]
    public class QuizController : ControllerBase
    {
        private readonly IQuizService quizService;
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public QuizController(IQuizService quizService)
        {
            this.quizService = quizService;
        }

        [HttpPost("generate")]
        public Task<BaseResponse<Quiz>> get(string topic, string difficulty, int numberOfQuestion)
        {
            return quizService.getQuiz(topic, difficulty, numberOfQuestion);
        }

        [HttpPost]
        public Task<PrimitiveBaseResponse<bool>> persistQuiz(Quiz quizWithUserId)
        {
            return quizService.persistQuiz(quizWithUserId, UserId);
        }

        [HttpGet("{id}")]
        public Task<BaseResponse<Quiz>> getExistingQuiz(string id)
        {
            return quizService.getExistingQuiz(id, UserId);
        }

        [HttpGet]
        public Task<BaseResponse<List<Quiz>>> getQuizzes([FromQuery] string[] id)
        {
            return id.Length == 0 ? quizService.getQuizzesByUserId(UserId) : quizService.getBatchExistingQuiz(id, UserId);
        }

        [HttpPut("{id}")]
        public Task<PrimitiveBaseResponse<bool>> updateQuiz(string id, Quiz quiz)
        {
            quiz.Id = id;
            return quizService.updateQuiz(quiz, UserId);
        }

        [HttpDelete("{id}")]
        public Task<PrimitiveBaseResponse<bool>> deleteQuiz(string id)
        {
            return quizService.deleteQuiz(id, UserId);
        }

        [HttpDelete]
        public Task<PrimitiveBaseResponse<bool>> deleteBatchQuiz([FromQuery] string[] id)
        {
            return quizService.deleteBatchQuiz(id, UserId);
        }

    }
}
