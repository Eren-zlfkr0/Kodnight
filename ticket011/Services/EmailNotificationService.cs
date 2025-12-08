using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ticket011.Services
{
    public class EmailNotificationService : INotificationService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailNotificationService> _logger;
        private readonly string? _apiKey;
        private readonly string? _apiUrl;

        public EmailNotificationService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<EmailNotificationService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
            _apiKey = _configuration["Notification:ApiKey"] ?? Environment.GetEnvironmentVariable("NOTIFICATION_API_KEY");
            _apiUrl = _configuration["Notification:ApiUrl"] ?? Environment.GetEnvironmentVariable("NOTIFICATION_API_URL");
        }

        public async Task<bool> SendTicketResolvedNotificationAsync(int ticketId, string title, string description, string status, string? recipientEmail = null)
        {
            try
            {
                _logger.LogInformation("Sending ticket resolved notification for Ticket ID: {TicketId}", ticketId);

                // If no API URL configured, use a mock service (like webhook.site or just log)
                if (string.IsNullOrEmpty(_apiUrl))
                {
                    _logger.LogWarning("Notification API URL not configured. Logging notification instead.");
                    _logger.LogInformation(
                        "TICKET RESOLVED NOTIFICATION - Ticket ID: {TicketId}, Title: {Title}, Status: {Status}, Email: {Email}",
                        ticketId, title, status, recipientEmail ?? "N/A");
                    return true; // Return true for development/testing
                }

                var notificationPayload = new
                {
                    ticketId = ticketId,
                    title = title,
                    description = description.Length > 200 ? description.Substring(0, 200) + "..." : description,
                    status = status,
                    resolvedAt = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC"),
                    recipientEmail = recipientEmail
                };

                var request = new HttpRequestMessage(HttpMethod.Post, _apiUrl);
                
                if (!string.IsNullOrEmpty(_apiKey))
                {
                    request.Headers.Add("Authorization", $"Bearer {_apiKey}");
                }

                request.Content = JsonContent.Create(notificationPayload);

                var response = await _httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Ticket resolved notification sent successfully for Ticket ID: {TicketId}", ticketId);
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError(
                        "Failed to send notification for Ticket ID: {TicketId}. Status: {StatusCode}, Error: {Error}",
                        ticketId, response.StatusCode, errorContent);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending ticket resolved notification for Ticket ID: {TicketId}", ticketId);
                return false;
            }
        }
    }
}

