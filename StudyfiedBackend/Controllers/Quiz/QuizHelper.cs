using DotnetGeminiSDK.Client.Interfaces;
using StudyfiedBackend.Controllers.Gemini;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.Quize

{
    public class QuizHelper
    {
        // Output format the prompts below ask Gemini for.
        private const char ItemSeparator = '#';
        private const char OptionValiditySeparator = ':';

        public static async Task<List<Question>> GenerateQuestion(string topic, string difficulty, int numberOfQuestions, IGeminiClient geminiClient)
        {
            List<Question> questions = new List<Question>();

            string questionsPrompt = BuildQuestionsPrompt(numberOfQuestions: numberOfQuestions,
                difficulty: difficulty,
                topic: topic);

            var geminiResponse = await GenericGeminiClient.GetTextPrompt(geminiClient, questionsPrompt);

            string[] questionsArray = geminiResponse.Candidates[0].Content.Parts[0].Text.Split(ItemSeparator);
            foreach (string question in questionsArray)
            {
                questions.Add(new Question(question));
            }
            questions = questions.Where(q => !string.IsNullOrWhiteSpace(q.content) && !q.content.All(char.IsDigit)).ToList();
            return questions;
        }
        public static async Task<List<Answer>> GenerateResponses(Question question, IGeminiClient geminiClient)
        {
            List<Answer> responses = new List<Answer>();

            string responsesPrompt = BuildResponsesPrompt(question: question.content);

            var geminiResponse = await GenericGeminiClient.GetTextPrompt(geminiClient, responsesPrompt);

            string[] responsesArray = geminiResponse.Candidates[0].Content.Parts[0].Text.Split(ItemSeparator);
            foreach (string response in responsesArray)
            {
                string[] parts = response.Split(OptionValiditySeparator);
                // Case-insensitive and ignores surrounding whitespace.
                if (parts.Length == 2 && bool.TryParse(parts[1], out bool isCorrect))
                {
                    responses.Add(new Answer(parts[0], isCorrect));
                }
            }
            return responses;
        }

        private static string BuildQuestionsPrompt(int numberOfQuestions, string difficulty, string topic)
        {
            string questionByDifficulty = numberOfQuestions + " " + difficulty;

            return ("i want you to generate me " + questionByDifficulty +
                " multichoice questions. Make sure its exactly " + numberOfQuestions +
                " questions. You response should be a plain string, " +
                "and only follow the formatting rules i will give you. Here is the topic : " +
                topic +
                " the format is that questions should be seperated by a '#' between every single one of them. " +
                "Please do not include any return to lines, and give me the question followed by \"#\" ,and only \"#\" without" +
                "any return to lines DO NOT INCLUDE ANY RETURN TO LINES '\n'" +
                "DO NOT FORMAT THE RESPONSE IN ANY OTHER WAY, DO NOT WRITE THE WORD QUESTION FOR ME");
        }

        private static string BuildResponsesPrompt(string question)
        {
            return ("i want you to generate me 4 answer option and validity(true/false) pairs." +
                "Make sure its exactly 4 pairs. You response should be a " +
                "plain string, and only follow the formatting rules i will give you." +
                "Here is the question : " +
                question +
                "each option and validity should be seperated by only and only a ':', " +
                "and each pair of option+validity should be seperated by a '#'." +
                "Please do not include any return to lines, and give me the option, followed by only a ':'," +
                "followed by the its validity (true or false), " +
                "followed by a '#' and then the next option validity pair so on and so on " +
                "of course replace option and validity with the actual " +
                "option and actual validity DO NOT FORMAT THE RESPONSE IN ANY OTHER WAY, " +
                "DO NOT WRITE THE WORD OPTION OR VALIDITY FOR ME");
        }
    }

}
