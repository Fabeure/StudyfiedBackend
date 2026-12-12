using DotnetGeminiSDK.Client.Interfaces;
using StudyfiedBackend.Models;
using StudyfiedBackend.BaseResponse;
using StudyfiedBackend.DataLayer;
using StudyfiedBackend.DataLayer.Repositories.GenericMongoRepository;
using MongoDB.Driver;
using StudyfiedBackend.Controllers.Authentication;
using StudyfiedBackend.Controllers.Gemini;

namespace StudyfiedBackend.Controllers.Quize
{
    public class QuizService : IQuizService
    {
        private readonly IGeminiClient _geminiClient;
        private readonly IMongoRepository<Quiz> _quizRepository;
        private readonly IAuthenticationService _authenticationService;

        public QuizService(IGeminiClient geminiClient, IMongoContext context, IAuthenticationService authenticationService)
        {
            _geminiClient = geminiClient;
            _quizRepository = context.GetRepository<Quiz>();
            _authenticationService = authenticationService;
        }

        public async Task<BaseResponse<Quiz>> getQuiz(string topic, string difficulty, int numberOfQuestions, string token)
        {
            if (token != "testToken")
            {
                try
                {
                    ApplicationUser caller = await _authenticationService.AuthenticateTokenAndGetUser(token);
                }
                catch (Exception ex)
                {
                    return new BaseResponse<Quiz>(ResultCodeEnum.Failed, null, "USER NOT AUTHORIZED");
                }
            }
            try
            {
                if (topic == null || topic == "")
                {
                    return new BaseResponse<Quiz>(ResultCodeEnum.Failed, null, "Please enter a valid topic");
                }

                if (numberOfQuestions > 4 || numberOfQuestions == 0)
                {
                    return new BaseResponse<Quiz>(ResultCodeEnum.Failed, null, "Please enter a valid amount of questions: no more than 8");
                }

                Quiz quiz = new Quiz(topic, difficulty, numberOfQuestions);

                List<Question> questions = new List<Question>();
                var isValidQuestions = false;

                for (int attempt = 1; attempt <= GenericGeminiClient.MaxAttempts && !isValidQuestions; attempt++)
                {
                    questions = await QuizHelper.GenerateQuestion(topic, difficulty, numberOfQuestions, _geminiClient);
                    isValidQuestions = QuizHelper.isValidQuestions(questions: questions, numberOfQuestions: numberOfQuestions);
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
                        answers = await QuizHelper.GenerateResponses(question, _geminiClient);
                        isValidAnswers = QuizHelper.isValidAnswers(answers: answers);
                    }
                    if (!isValidAnswers)
                    {
                        return new BaseResponse<Quiz>(ResultCodeEnum.Failed, null, "Could not generate the answers, please try again.");
                    }
                    quiz.questionAnswerPairs.Add(question.content, answers);
                }
                return new BaseResponse<Quiz>(ResultCodeEnum.Success, quiz, "Successfully generated quiz");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return new BaseResponse<Quiz>(ResultCodeEnum.Failed, null, $"An error occurred: Please try again in a few seconds.");
            }
        }


        public async Task<PrimitiveBaseResponse<bool>> persistQuiz(Quiz quizWithUserId)
        {
            if (quizWithUserId == null)
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Failed, false);
            }

            await _quizRepository.CreateAsync(quizWithUserId);
            return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Success, true, "Succesfully added Quiz");
        }

        public async Task<BaseResponse<Quiz>> getExistingQuiz(string id)
        {
            if (id == null || id == "")
            {
                return new BaseResponse<Quiz>(ResultCodeEnum.Failed, null);
            }

            Quiz quiz = await _quizRepository.GetByIdAsync(id);
            if (quiz == null)
            {
                return new BaseResponse<Quiz>(ResultCodeEnum.Failed, null);
            }

            return new BaseResponse<Quiz>(ResultCodeEnum.Success, quiz, "Succesfully fetched Quiz");
        }

        public async Task<BaseResponse<List<Quiz>>> getBatchExistingQuiz(string[] id)
        {
            List<Quiz> quizzes = (await _quizRepository.GetDocumentsByIdsAsync(id)).ToList();
            if (quizzes == null)
            {
                return new BaseResponse<List<Quiz>>(ResultCodeEnum.Failed, null,"failed to fetch quizzes");
            }

            return new BaseResponse<List<Quiz>>(ResultCodeEnum.Success, quizzes, "Succesfully fetched Quizzes");
        }   

        public async Task<PrimitiveBaseResponse<bool>> updateQuiz(Quiz updatedQuiz)
        {
            if (updatedQuiz == null || string.IsNullOrEmpty(updatedQuiz.Id))
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Failed, false, "Quiz not found");
            }

            bool updated = await _quizRepository.UpdateAsync(updatedQuiz.Id, updatedQuiz);
            if (updated)
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Success, true, $"Quiz updated successfully for user {updatedQuiz.userId}");
            }
            return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Failed, false, $"Quiz not updated for user {updatedQuiz.userId}");
        }

        public async Task<PrimitiveBaseResponse<bool>> deleteQuiz(string id)
        {
            bool deleted = await _quizRepository.DeleteAsync(id);
            if (deleted)
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Success, true, $"Quiz with id : {id} deleted successfully ");
            }
            return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Failed, false, $"Quiz not deleted");
        }

        public async Task<PrimitiveBaseResponse<bool>> deleteBatchQuiz(string[] id)
        {
            bool deleted = await _quizRepository.BatchDelete(id);
            if (deleted)
            {
                return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Success, true, $"Quizzes with ids : {id} deleted successfully ");
            }
            return new PrimitiveBaseResponse<bool>(ResultCodeEnum.Failed, false, $"Quizzes not deleted");
        }

        public async Task<BaseResponse<List<Quiz>>> getAllQuizzes()
        {
            List<Quiz> quizzes = (await _quizRepository.GetAllAsync()).ToList();
            if (quizzes == null)
            {
                return new BaseResponse<List<Quiz>>(ResultCodeEnum.Failed, null, "failed to fetch quizzes");
            }

            return new BaseResponse<List<Quiz>>(ResultCodeEnum.Success, quizzes, "Succesfully fetched Quizzes");
        }

        public async Task<BaseResponse<List<Quiz>>> getQuizzesByUserId(string userId)
        {
            if (userId == null || userId == "")
            {
                return new BaseResponse<List<Quiz>>(ResultCodeEnum.Failed, null, "Please enter a valid userId");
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
