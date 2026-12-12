using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.Quize
{
    public interface IQuizService
    {
        public Task<BaseResponse<Quiz>> getQuiz(string topic, string difficulty, int numberOfQuestion, string token);
        public Task<PrimitiveBaseResponse<bool>> persistQuiz(Quiz quizWithUserId);
        public Task<BaseResponse<Quiz>> getExistingQuiz(string id);
        public Task<BaseResponse<List<Quiz>>> getBatchExistingQuiz(string[] id);
        public Task<BaseResponse<List<Quiz>>> getQuizzesByUserId(string userId);
        public Task<BaseResponse<List<Quiz>>> getAllQuizzes();
        public Task<PrimitiveBaseResponse<bool>> deleteQuiz(string id);
        public Task<PrimitiveBaseResponse<bool>> updateQuiz(Quiz updatedQuiz);
        public Task<PrimitiveBaseResponse<bool>> deleteBatchQuiz(string[] id);
    }
}
