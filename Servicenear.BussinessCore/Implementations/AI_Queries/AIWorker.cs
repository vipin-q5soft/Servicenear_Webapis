using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Implementations.AI_Queries
{
    public class AiGenerator
    {
        private readonly string _apiKey ="AIzaSyByRZ8cWKG4LNcJTHQvgrG7UWD6jvxRGIs";

        public AiGenerator(string apiKey)
        {
            _apiKey = apiKey;
        }

        public async Task<string> GenerateSqlAsync(string userInput)
        {
            var prompt = SqlPromptBuilder.BuildPrompt(userInput);

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");

            var requestBody = new
            {
                model = "gpt-4", // or "gpt-3.5-turbo"
                messages = new[]
                {
                new { role = "system", content = "You are an AI assistant that writes SQL queries." },
                new { role = "user", content = prompt }
            }
            };

            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("https://api.openai.com/v1/chat/completions", content);
            var responseBody = await response.Content.ReadAsStringAsync();

            using var jsonDoc = JsonDocument.Parse(responseBody);
            return jsonDoc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();
        }
    }

}
