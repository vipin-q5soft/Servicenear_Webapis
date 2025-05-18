using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Servicenear.BussinessCore.Interfaces.AI_Queries;

namespace Servicenear.BussinessCore.Implementations.AI_Queries
{
    public class AiGenerator : IAISQLQueryGenerator
    {
        private readonly string _apiKey = "AIzaSyByRZ8cWKG4LNcJTHQvgrG7UWD6jvxRGIs";
        private readonly string _geminiModel = "gemini-1.5-flash-latest"; // Or "gemini-1.5-pro-latest"
        private static readonly HttpClient _httpClient = new HttpClient(); // Use static HttpClient


        public AiGenerator(string apiKey) // Or "gemini-1.5-pro-latest"
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new ArgumentNullException(nameof(apiKey), "API key cannot be null or whitespace.");
            }
            _apiKey = apiKey;
        }

        public async Task<string> GenerateSqlAsync(string userInput, int branchId)
        {

            var apiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/{_geminiModel}:generateContent?key={_apiKey}";
            var requestBody = new
            {
                // System instruction is handled differently in Gemini
                // We can put it in a separate "system_instruction" block for some models/endpoints
                // Or prepend it to the user content. For simplicity and broader compatibility,
                // we can use the "contents" structure with a specific role or prepend.
                // For newer models like gemini-1.5-flash, system_instruction is preferred.
                system_instruction = new
                {
                    parts = new[] { new { text = SqlPromptBuilder.SystemInstructions(branchId) } }
                },
                contents = new[]
                {
                new {
                    role = "user", // Optional for single turn, but good practice
                    parts = new[] { new { text = userInput } }
                }
            },
                // Optional: Configure generation parameters for cost-effectiveness
                generationConfig = new
                {
                    temperature = 0, // Lower temperature for more deterministic SQL
                    maxOutputTokens = 1024, // Limit output tokens                        // topP = 0.9,
                    topK = 1
                },
            };

            var jsonRequestBody = JsonSerializer.Serialize(requestBody, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase, // Ensure camelCase for API
                IgnoreNullValues = true // Don't send nulls for optional fields
            });

            var content = new StringContent(jsonRequestBody, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(apiUrl, content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {

                // Corrected path for standard Gemini API response
                var jsonResponse = JsonDocument.Parse(responseBody);
                string rawSqlQuery = jsonResponse.RootElement
                    .GetProperty("candidates")[0]       // Get the first candidate
                    .GetProperty("content")             // Get the 'content' object
                    .GetProperty("parts")[0]            // Get the first part within 'content'
                    .GetProperty("text")                // Get the 'text' property from that part
                    .GetString();
                var sqlQuery = rawSqlQuery.Trim(); // Trim whitespace

                var isSafeQuery = SqlSecurityHelper.IsSafeSelectQuery(sqlQuery);
                if(isSafeQuery == false)
                {
                    throw new InvalidOperationException("Generated SQL query is not safe.");
                }
                var cleansafeQuery = SqlSecurityHelper.EnforceTenantFilter(sqlQuery, branchId);
                return cleansafeQuery;
            }
            else
            {
                // Handle error response
                throw new WebException($"Error: {response.StatusCode}, {responseBody}");
            }
        }

    }
}
