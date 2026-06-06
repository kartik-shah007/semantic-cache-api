using Payroll_Management.Interface;
using Payroll_Management.Models.AI;
using System.Text;
using System.Text.Json;

namespace Payroll_Management.Service
{
    public class SemanticCacheService : ISemanticCacheService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<SemanticCacheService> _logger;

        // The URL to your Python server (You would normally put this in appsettings.json)
        private const string PythonServiceUrl = "http://127.0.0.1:8000/ask";
        public SemanticCacheService(HttpClient httpClient, ILogger<SemanticCacheService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }
        public async Task<AIAnswerResponse> GetAnswerAsync(AskRequest request, string tenantId)
        {
            // 1. Prepare data for Python
            var pythonRequestData = new { prompt = request.Prompt, tenant_id = tenantId };

            // We use JsonSerializerOptions to ignore case just in case Python changes formatting
            var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var jsonContent = new StringContent(
                JsonSerializer.Serialize(pythonRequestData),
                Encoding.UTF8,
                "application/json"
            );
            try
            {
                // 2. Call the Python Semantic Cache API
                var response = await _httpClient.PostAsync(PythonServiceUrl, jsonContent);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"Python service failed with status code: {response.StatusCode}");
                    throw new Exception("Semantic Cache service is currently unavailable.");
                }
                // 3. Parse the result
                var jsonString = await response.Content.ReadAsStringAsync();
                var pythonResult = JsonSerializer.Deserialize<PythonCacheResponse>(jsonString, jsonOptions);
                if (pythonResult == null)
                    throw new Exception("Failed to parse response from Python service.");
                // 4. Map it to our Clean C# Response object
                return new AIAnswerResponse
                {
                    Answer = pythonResult.Answer,
                    WasCached = pythonResult.Source.Equals("cache", StringComparison.OrdinalIgnoreCase),
                    Message = pythonResult.Source.Equals("cache", StringComparison.OrdinalIgnoreCase)
                                ? "Tokens Saved! Pulled from Cache."
                                : "Used Tokens. Fetched from LLM."
                };
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not connect to Python Server. Is main.py running?");
                throw new Exception("AI Cache Service is offline. Please ensure Python backend is running.");
            }
        }
    }
}
