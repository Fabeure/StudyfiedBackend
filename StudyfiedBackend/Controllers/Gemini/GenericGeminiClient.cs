using DotnetGeminiSDK.Client.Interfaces;
using DotnetGeminiSDK.Model;
using DotnetGeminiSDK.Model.Response;

namespace StudyfiedBackend.Controllers.Gemini
{
    public static class GenericGeminiClient
    {
        public const int MaxAttempts = 3;

        // Exponential backoff: no wait before attempt 1, then 0.5s, 1s, 2s...
        public static Task WaitBeforeAttempt(int attempt)
        {
            return attempt == 1 ? Task.CompletedTask : Task.Delay(500 * (1 << (attempt - 2)));
        }

        public static async Task<GeminiMessageResponse> GetTextPrompt(IGeminiClient geminiClient, string textPrompt)
        {
            for (int attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                await WaitBeforeAttempt(attempt);
                var response = await geminiClient.TextPrompt(textPrompt);

                if (response != null && isValidResponseContents(response))
                {
                    return response;
                }
            }
            throw new Exception($"No valid Gemini response after {MaxAttempts} attempts");
        }

        public static async Task<GeminiMessageResponse> getImagePrompt(IGeminiClient geminiClient, string textPrompt, string base64image)
        {
            var response = await geminiClient.ImagePrompt(textPrompt, base64image, ImageMimeType.Jpeg);

            if (response != null)
            {
                return response;
            }
            else
            {
                return null;
            }
        }

        public static bool isValidResponseContents(GeminiMessageResponse response)
        {
            return response != null &&
                response.Candidates[0] != null &&
                response.Candidates[0].Content != null &&
                response.Candidates[0].Content.Parts[0] != null &&
                response.Candidates[0].Content.Parts[0].Text != null;
        }
    }
}
