using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.Quize
{
    public interface IQuizService
    {
        public Task<BaseResponse<Quiz>> getQuiz(string topic, string difficulty, int numberOfQuestion);
        public Task<PrimitiveBaseResponse<bool>> persistQuiz(Quiz quizWithUserId, string userId);
        public Task<BaseResponse<Quiz>> getExistingQuiz(string id, string userId);
        public Task<BaseResponse<List<Quiz>>> getBatchExistingQuiz(string[] id, string userId);
        public Task<BaseResponse<List<Quiz>>> getQuizzesByUserId(string userId);
        public Task<PrimitiveBaseResponse<bool>> deleteQuiz(string id, string userId);
        public Task<PrimitiveBaseResponse<bool>> updateQuiz(Quiz updatedQuiz, string userId);
        public Task<PrimitiveBaseResponse<bool>> deleteBatchQuiz(string[] id, string userId);
    }
}
