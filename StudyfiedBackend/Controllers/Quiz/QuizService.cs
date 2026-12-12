using DotnetGeminiSDK.Client.Interfaces;
using StudyfiedBackend.Models;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.DataLayer;
using StudyfiedBackend.DataLayer.Repositories.GenericMongoRepository;
using MongoDB.Driver;
using StudyfiedBackend.Controllers.Gemini;

namespace StudyfiedBackend.Controllers.Quize
{
    public class QuizService : IQuizService
    {
        private readonly IGeminiClient _geminiClient;
        private readonly IMongoRepository<Quiz> _quizRepository;

        public QuizService(IGeminiClient geminiClient, IMongoContext context)
        {
            _geminiClient = geminiClient;
            _quizRepository = context.GetRepository<Quiz>();
        }

        public async Task<BaseResponse<Quiz>> getQuiz(string topic, string difficulty, int numberOfQuestions)
        {
            Quiz quiz;
            try
            {
                quiz = new Quiz(topic, difficulty, numberOfQuestions);
            }
            catch (ArgumentException ex)
            {
                return new BaseResponse<Quiz>(ResultCodeEnum.BadRequest, null, ex.Message);
            }

            try
            {
                List<Question> questions = new List<Question>();
                var isValidQuestions = false;

                for (int attempt = 1; attempt <= GenericGeminiClient.MaxAttempts && !isValidQuestions; attempt++)
                {
                    await GenericGeminiClient.WaitBeforeAttempt(attempt);
                    questions = await QuizHelper.GenerateQuestion(topic, difficulty, numberOfQuestions, _geminiClient);
                    isValidQuestions = quiz.IsValidQuestions(questions);
                }
                if (!isValidQuestions)
                {
                    return new BaseResponse<Quiz>(ResultCodeEnum.Failed, null, "Could not generate the questions, please try again.");
                }

                foreach (Question question in questions)
                {
                    List<Answer> answers = new List<Answer>();
                    var isValidAnswers = false;

                    for (int attempt = 1; attempt <= GenericGeminiClient.MaxAttempts && !isValidAnswers; attempt++)
                    {
                        await GenericGeminiClient.WaitBeforeAttempt(attempt);
                        answers = await QuizHelper.GenerateResponses(question, _geminiClient);
                        isValidAnswers = Quiz.IsValidAnswers(answers);
                    }
                    if (!isValidAnswers)
                    {
                        return new BaseResponse<Quiz>(ResultCodeEnum.Failed, null, "Could not generate the answers, please try again.");
                    }
                    quiz.AddQuestion(question.content, answers);
                }
                return new BaseResponse<Quiz>(ResultCodeEnum.Success, quiz, "Successfully generated quiz");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return new BaseResponse<Quiz>(ResultCodeEnum.Failed, null, $"An error occurred: Please try again in a few seconds.");
            }
        }


        public async Task<PrimitiveBaseResponse<bool>> persistQuiz(Quiz quizWithUserId, string userId)
        {
            quizWithUserId.userId = userId;
            if (quizWithUserId == null)
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.BadRequest, false);
            }

            await _quizRepository.CreateAsync(quizWithUserId);
            return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Success, true, "Succesfully added Quiz");
        }

        public async Task<BaseResponse<Quiz>> getExistingQuiz(string id, string userId)
        {
            if (id == null || id == "")
            {
                return new BaseResponse<Quiz>(ResultCodeEnum.BadRequest, null);
            }

            Quiz quiz = await _quizRepository.GetByIdAsync(id);
            if (quiz == null || !quiz.IsOwnedBy(userId))
            {
                return new BaseResponse<Quiz>(ResultCodeEnum.NotFound, null);
            }

            return new BaseResponse<Quiz>(ResultCodeEnum.Success, quiz, "Succesfully fetched Quiz");
        }

        public async Task<BaseResponse<List<Quiz>>> getBatchExistingQuiz(string[] id, string userId)
        {
            List<Quiz> quizzes = (await _quizRepository.GetDocumentsByIdsAsync(id)).Where(item => item.IsOwnedBy(userId)).ToList();
            if (quizzes == null)
            {
                return new BaseResponse<List<Quiz>>(ResultCodeEnum.Failed, null,"failed to fetch quizzes");
            }

            return new BaseResponse<List<Quiz>>(ResultCodeEnum.Success, quizzes, "Succesfully fetched Quizzes");
        }   

        public async Task<PrimitiveBaseResponse<bool>> updateQuiz(Quiz updatedQuiz, string userId)
        {
            if (updatedQuiz == null || string.IsNullOrEmpty(updatedQuiz.Id))
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.BadRequest, false, "Quiz not found");
            }
            Quiz existing = await _quizRepository.GetByIdAsync(updatedQuiz.Id);
            if (existing == null || !existing.IsOwnedBy(userId))
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.NotFound, false, "Quiz not found");
            }
            updatedQuiz.userId = userId;
            bool updated = await _quizRepository.UpdateAsync(updatedQuiz.Id, updatedQuiz);
            if (updated)
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Success, true, $"Quiz updated successfully for user {updatedQuiz.userId}");
            }
            return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Failed, false, $"Quiz not updated for user {updatedQuiz.userId}");
        }

        public async Task<PrimitiveBaseResponse<bool>> deleteQuiz(string id, string userId)
        {
            Quiz existing = await _quizRepository.GetByIdAsync(id);
            bool deleted = existing != null && existing.IsOwnedBy(userId) && await _quizRepository.DeleteAsync(id);
            if (deleted)
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Success, true, $"Quiz with id : {id} deleted successfully ");
            }
            return new PrimitiveBaseResponse<bool>(ResultCodeEnum.NotFound, false, $"Quiz not deleted");
        }

        public async Task<PrimitiveBaseResponse<bool>> deleteBatchQuiz(string[] id, string userId)
        {
            var existing = await _quizRepository.GetDocumentsByIdsAsync(id);
            bool deleted = existing.All(item => item.IsOwnedBy(userId)) && await _quizRepository.BatchDelete(id);
            if (deleted)
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Success, true, $"Quizzes with ids : {id} deleted successfully ");
            }
            return new PrimitiveBaseResponse<bool>(ResultCodeEnum.NotFound, false, $"Quizzes not deleted");
        }

        public async Task<BaseResponse<List<Quiz>>> getQuizzesByUserId(string userId)
        {
            if (userId == null || userId == "")
            {
                return new BaseResponse<List<Quiz>>(ResultCodeEnum.BadRequest, null, "Please enter a valid userId");
            }

            var filter = Builders<Quiz>.Filter.Eq("userId", userId);
            List<Quiz> quizzes = (await _quizRepository.GetByFilter(filter)).ToList();
            if (quizzes == null)
            {
                return new BaseResponse<List<Quiz>>(ResultCodeEnum.Failed, null, "failed to fetch quizzes");
            }

            return new BaseResponse<List<Quiz>>(ResultCodeEnum.Success, quizzes, $"found {quizzes.Count()} Quizzes with the user id : {userId}");
        }
    }
}
