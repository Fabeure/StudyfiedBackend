using DotnetGeminiSDK.Model.Response;
using StudyfiedBackend.Models;

namespace StudyfiedBackend.Controllers.FlashCards
{
    public static class FlashCardsHelpers
    {

        public static string insertNumberOfFlashCardsToTopic(string topic, int numberOfFlashcards)
        {
            return numberOfFlashcards + " question answer pairs about " + topic;
        }
        public static FlashCard processFlashCardResponse(GeminiMessageResponse response)
        {
            string responseText = response.Candidates[0].Content.Parts[0].Text;
            return new FlashCard(doProcessFlashCardObject(data: responseText));
        }

        public static Dictionary<string, string> doProcessFlashCardObject(string data)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();

            // Split the string into individual title-info pairs
            data = data.Trim();
            string[] pairs = data.Split(';');

            foreach (string pair in pairs)
            {
                string[] parts = pair.Split(':');

                if (parts.Length == 2)
                {
                    string question = parts[0].Trim();
                    string answer = parts[1].Trim();

                    result[question] = answer;
                }
            }

            return result;
        }
    }
}
