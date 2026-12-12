using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using MongoDbGenericRepository.Attributes;

namespace StudyfiedBackend.Models
{
    [CollectionName("Quiz")]
    public class Quiz
    {
        public const int MaxQuestions = 4;

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; } = string.Empty;

        public string? userId { get; set; }

        public string? topic { get; set; }

        public string? difficulty { get; set; }

        public int? numberOfQuestion { get; set; }
        public Dictionary<string, List<Answer>> questionAnswerPairs { get; set; } = new Dictionary<string, List<Answer>>();

        public Quiz()
        {
            // Parameterless constructor
        }
        public Quiz(string topic, string difficulty, int numberOfQuestion, string userId = "NA")
        {
            if (string.IsNullOrWhiteSpace(topic))
            {
                throw new ArgumentException("Please enter a valid topic");
            }
            if (numberOfQuestion < 1 || numberOfQuestion > MaxQuestions)
            {
                throw new ArgumentException($"Please enter between 1 and {MaxQuestions} questions");
            }
            this.userId = userId;
            this.topic = topic;
            this.difficulty = difficulty;
            this.numberOfQuestion = numberOfQuestion;
        }

        public bool IsValidQuestions(List<Question> questions)
        {
            return questions.Count == numberOfQuestion && questions.All(question => !string.IsNullOrWhiteSpace(question.content));
        }

        // Every option has text and at least one option is correct.
        public static bool IsValidAnswers(List<Answer> answers)
        {
            return answers.Count > 0 && answers.All(answer => !string.IsNullOrWhiteSpace(answer.content)) && answers.Any(answer => answer.status);
        }

        public void AddQuestion(string question, List<Answer> answers)
        {
            if (!IsValidAnswers(answers))
            {
                throw new ArgumentException("A question needs options with text and at least one correct answer");
            }
            questionAnswerPairs.Add(question, answers);
        }

        public bool hasUser()
        {
            return this.userId != "NA";
        }

        public bool IsOwnedBy(string userId)
        {
            return this.userId == userId;
        }
    }

}


