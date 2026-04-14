namespace Backend.Services;

using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

public class AiSummaryService : IAiSummaryService
{
    private readonly IConfiguration _config;
    private readonly ILogger<AiSummaryService> _logger;
    private readonly HttpClient _httpClient;

    public AiSummaryService(IConfiguration config, ILogger<AiSummaryService> logger)
    {
        _config = config;
        _logger = logger;
        _httpClient = new HttpClient();
    }

    public async Task<string?> GenerateSummaryAsync(string description)
    {
        var apiKey = _config["AiSummary:OpenAiApiKey"];

        if (string.IsNullOrEmpty(apiKey))
        {
            _logger.LogWarning("OpenAI API key not configured. Using mock summary.");
            return GenerateMockSummary(description);
        }

        try
        {
            var model = _config["AiSummary:Model"] ?? "gpt-3.5-turbo";
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            var requestBody = new
            {
                model,
                messages = new[]
                {
                    new { role = "system", content = "You are a helpful assistant that summarizes customer support tickets in 1-2 concise sentences. Focus on the core issue and any urgency." },
                    new { role = "user", content = $"Summarize this support ticket:\n\n{description}" }
                },
                max_tokens = 100,
                temperature = 0.3
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseJson);
            var summary = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return summary?.Trim();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate AI summary. Falling back to mock.");
            return GenerateMockSummary(description);
        }
    }

    private static string GenerateMockSummary(string description)
    {
        if (string.IsNullOrWhiteSpace(description)) return "No description provided.";

        var words = description.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length <= 15)
            return description;

        return string.Join(' ', words.Take(15)) + "...";
    }
}
