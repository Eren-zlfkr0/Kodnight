using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ticket011.Models;

namespace ticket011.Services
{
    public class OpenAIService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<OpenAIService> _logger;
        private readonly string? _apiKey;
        private readonly string? _apiUrl;

        public OpenAIService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<OpenAIService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
            _apiKey = _configuration["AI:ApiKey"] ?? Environment.GetEnvironmentVariable("AI_API_KEY");
            _apiUrl = _configuration["AI:ApiUrl"] ?? Environment.GetEnvironmentVariable("AI_API_URL") ?? "https://api.openai.com/v1/chat/completions";
            
            if (!string.IsNullOrEmpty(_apiKey))
            {
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
            }
        }

        public async Task<AISuggestionResult> SuggestCategoryAndPriorityAsync(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                _logger.LogWarning("AI suggestion called with empty description");
                return new AISuggestionResult
                {
                    SuggestedPriority = Priority.Medium
                };
            }

            try
            {
                _logger.LogInformation("AI category and priority suggestion requested for description length: {Length}", description.Length);

                var prompt = $@"Aşağıdaki ticket açıklamasını analiz et ve kategori ile öncelik öner:

Ticket Açıklaması: {description}

Lütfen şu formatta JSON döndür:
{{
  ""category"": ""İnternet"",  // Kategori adı (Türkçe, kısa)
  ""priority"": ""Medium"",     // Low, Medium, veya High
  ""reasoning"": ""Kısa açıklama""
}}

Kategoriler: İnternet, Yazılım, Donanım, Eğitim, Diğer
Öncelik: Low (düşük), Medium (orta), High (yüksek)";

                var requestBody = new
                {
                    model = _configuration["AI:Model"] ?? Environment.GetEnvironmentVariable("AI_MODEL") ?? "gpt-3.5-turbo",
                    messages = new[]
                    {
                        new { role = "system", content = "Sen bir ticket sistemi AI asistanısın. Ticket açıklamalarını analiz edip kategori ve öncelik öneriyorsun." },
                        new { role = "user", content = prompt }
                    },
                    temperature = 0.3,
                    max_tokens = 200
                };

                var response = await _httpClient.PostAsJsonAsync(_apiUrl, requestBody);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("AI API call failed with status {StatusCode}: {Error}", response.StatusCode, errorContent);
                    return GetFallbackSuggestion(description);
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                var jsonDoc = JsonDocument.Parse(responseContent);
                var content = jsonDoc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();

                if (string.IsNullOrEmpty(content))
                {
                    return GetFallbackSuggestion(description);
                }

                // Parse JSON from response
                var suggestionJson = JsonDocument.Parse(content);
                var category = suggestionJson.RootElement.TryGetProperty("category", out var cat) ? cat.GetString() : null;
                var priorityStr = suggestionJson.RootElement.TryGetProperty("priority", out var pri) ? pri.GetString() : "Medium";
                var reasoning = suggestionJson.RootElement.TryGetProperty("reasoning", out var reas) ? reas.GetString() : null;

                var priority = Enum.TryParse<Priority>(priorityStr, true, out var parsedPriority) 
                    ? parsedPriority 
                    : Priority.Medium;

                _logger.LogInformation("AI suggestion completed: Category={Category}, Priority={Priority}", category, priority);

                return new AISuggestionResult
                {
                    SuggestedCategory = category,
                    SuggestedPriority = priority,
                    Reasoning = reasoning
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling AI service for category/priority suggestion");
                return GetFallbackSuggestion(description);
            }
        }

        public async Task<string> GenerateSummaryAsync(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                return "Özet mevcut değil.";
            }

            try
            {
                _logger.LogInformation("AI summary generation requested for description length: {Length}", description.Length);

                var prompt = $@"Aşağıdaki ticket açıklamasını 2-3 cümleyle özetle (Türkçe):

{description}";

                var requestBody = new
                {
                    model = _configuration["AI:Model"] ?? Environment.GetEnvironmentVariable("AI_MODEL") ?? "gpt-3.5-turbo",
                    messages = new[]
                    {
                        new { role = "system", content = "Sen bir ticket sistemi AI asistanısın. Ticket açıklamalarını kısa ve öz şekilde özetliyorsun." },
                        new { role = "user", content = prompt }
                    },
                    temperature = 0.3,
                    max_tokens = 150
                };

                var response = await _httpClient.PostAsJsonAsync(_apiUrl, requestBody);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("AI API call failed for summary with status {StatusCode}: {Error}", response.StatusCode, errorContent);
                    return GetShortSummary(description);
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                var jsonDoc = JsonDocument.Parse(responseContent);
                var summary = jsonDoc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();

                _logger.LogInformation("AI summary generation completed");
                return summary ?? GetShortSummary(description);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling AI service for summary generation");
                return GetShortSummary(description);
            }
        }

        public async Task<string> GenerateResponseDraftAsync(string ticketDescription, string? previousComments = null)
        {
            if (string.IsNullOrWhiteSpace(ticketDescription))
            {
                return "Merhaba,\n\nTicket'ınızı inceledim. Size yardımcı olmaya çalışacağım.\n\nSaygılarımla.";
            }

            try
            {
                _logger.LogInformation("AI response draft generation requested");

                var prompt = $@"Aşağıdaki ticket açıklaması için profesyonel ve yardımcı bir cevap taslağı oluştur (Türkçe, samimi ama profesyonel ton):

Ticket Açıklaması: {ticketDescription}
{(string.IsNullOrEmpty(previousComments) ? "" : $"\n\nÖnceki Yorumlar:\n{previousComments}")}

Cevap taslağı 3-5 cümle olsun ve çözüm odaklı olsun.";

                var requestBody = new
                {
                    model = _configuration["AI:Model"] ?? Environment.GetEnvironmentVariable("AI_MODEL") ?? "gpt-3.5-turbo",
                    messages = new[]
                    {
                        new { role = "system", content = "Sen bir destek ekibi üyesisin. Ticket'lara profesyonel ve yardımcı cevaplar yazıyorsun." },
                        new { role = "user", content = prompt }
                    },
                    temperature = 0.7,
                    max_tokens = 300
                };

                var response = await _httpClient.PostAsJsonAsync(_apiUrl, requestBody);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("AI API call failed for response draft with status {StatusCode}: {Error}", response.StatusCode, errorContent);
                    return GetDefaultResponseDraft();
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                var jsonDoc = JsonDocument.Parse(responseContent);
                var draft = jsonDoc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();

                _logger.LogInformation("AI response draft generation completed");
                return draft ?? GetDefaultResponseDraft();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling AI service for response draft generation");
                return GetDefaultResponseDraft();
            }
        }

        private AISuggestionResult GetFallbackSuggestion(string description)
        {
            // Simple keyword-based fallback
            var lowerDesc = description.ToLowerInvariant();
            string? category = null;
            var priority = Priority.Medium;

            if (lowerDesc.Contains("wifi") || lowerDesc.Contains("internet") || lowerDesc.Contains("ağ") || lowerDesc.Contains("bağlantı"))
            {
                category = "İnternet";
                priority = Priority.High;
            }
            else if (lowerDesc.Contains("yazılım") || lowerDesc.Contains("software") || lowerDesc.Contains("program"))
            {
                category = "Yazılım";
            }
            else if (lowerDesc.Contains("donanım") || lowerDesc.Contains("hardware") || lowerDesc.Contains("bilgisayar"))
            {
                category = "Donanım";
            }

            if (lowerDesc.Contains("acil") || lowerDesc.Contains("önemli") || lowerDesc.Contains("kritik"))
            {
                priority = Priority.High;
            }

            return new AISuggestionResult
            {
                SuggestedCategory = category,
                SuggestedPriority = priority,
                Reasoning = "Basit analiz ile önerildi"
            };
        }

        private string GetShortSummary(string description)
        {
            if (description.Length <= 100)
                return description;
            
            return description.Substring(0, 100) + "...";
        }

        private string GetDefaultResponseDraft()
        {
            return "Merhaba,\n\nTicket'ınızı inceledim. Sorununuzu çözmek için gerekli adımları atıyorum. Size en kısa sürede geri dönüş yapacağım.\n\nSaygılarımla.";
        }
    }
}

