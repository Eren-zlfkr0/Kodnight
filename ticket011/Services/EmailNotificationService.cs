using System.Net.Http.Json;
using System.Net.Mail;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ticket011.Models;

namespace ticket011.Services
{
    public class EmailNotificationService : INotificationService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailNotificationService> _logger;
        private readonly string? _apiKey;
        private readonly string? _apiUrl;
        private readonly string? _notificationType;
        private readonly string? _smtpHost;
        private readonly int _smtpPort;
        private readonly string? _smtpUsername;
        private readonly string? _smtpPassword;
        private readonly string? _smtpFromEmail;
        private readonly string? _smtpFromName;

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
            _notificationType = _configuration["Notification:Type"] ?? Environment.GetEnvironmentVariable("NOTIFICATION_TYPE") ?? "generic";
            
            // Gmail SMTP settings
            _smtpHost = _configuration["Notification:SmtpHost"] ?? Environment.GetEnvironmentVariable("NOTIFICATION_SMTP_HOST") ?? "smtp.gmail.com";
            _smtpPort = int.Parse(_configuration["Notification:SmtpPort"] ?? Environment.GetEnvironmentVariable("NOTIFICATION_SMTP_PORT") ?? "587");
            _smtpUsername = _configuration["Notification:SmtpUsername"] ?? Environment.GetEnvironmentVariable("NOTIFICATION_SMTP_USERNAME");
            _smtpPassword = _configuration["Notification:SmtpPassword"] ?? Environment.GetEnvironmentVariable("NOTIFICATION_SMTP_PASSWORD");
            _smtpFromEmail = _configuration["Notification:SmtpFromEmail"] ?? Environment.GetEnvironmentVariable("NOTIFICATION_SMTP_FROM_EMAIL") ?? _smtpUsername;
            _smtpFromName = _configuration["Notification:SmtpFromName"] ?? Environment.GetEnvironmentVariable("NOTIFICATION_SMTP_FROM_NAME") ?? "Ticket Sistemi";
        }

        public async Task<bool> SendTicketResolvedNotificationAsync(Ticket ticket, string? recipientEmail = null)
        {
            try
            {
                _logger.LogInformation("Sending ticket resolved notification for Ticket ID: {TicketId}", ticket.Id);

                // Check if Gmail SMTP is configured
                if (_notificationType.ToLower() == "gmail" || (!string.IsNullOrEmpty(_smtpUsername) && !string.IsNullOrEmpty(_smtpPassword)))
                {
                    return await SendEmailViaSmtpAsync(ticket, recipientEmail);
                }

                // If no API URL configured, use a mock service (like webhook.site or just log)
                if (string.IsNullOrEmpty(_apiUrl))
                {
                    _logger.LogWarning("Notification API URL not configured. Logging notification instead.");
                    LogNotificationDetails(ticket, recipientEmail);
                    return true; // Return true for development/testing
                }

                // Create notification payload based on notification type
                object notificationPayload = _notificationType.ToLower() switch
                {
                    "slack" => CreateSlackPayload(ticket, recipientEmail),
                    "email" => CreateEmailPayload(ticket, recipientEmail),
                    _ => CreateGenericPayload(ticket, recipientEmail)
                };

                var request = new HttpRequestMessage(HttpMethod.Post, _apiUrl);
                
                if (!string.IsNullOrEmpty(_apiKey))
                {
                    // Support different auth methods
                    var authType = _configuration["Notification:AuthType"] ?? "Bearer";
                    if (authType.Equals("Basic", StringComparison.OrdinalIgnoreCase))
                    {
                        var credentials = Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes($"{_apiKey}:"));
                        request.Headers.Add("Authorization", $"Basic {credentials}");
                    }
                    else
                    {
                        request.Headers.Add("Authorization", $"Bearer {_apiKey}");
                    }
                }

                // Set content type based on notification type
                if (_notificationType.ToLower() == "slack")
                {
                    request.Content = JsonContent.Create(notificationPayload, options: new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    });
                }
                else
                {
                    request.Content = JsonContent.Create(notificationPayload);
                }

                var response = await _httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Ticket resolved notification sent successfully for Ticket ID: {TicketId}", ticket.Id);
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError(
                        "Failed to send notification for Ticket ID: {TicketId}. Status: {StatusCode}, Error: {Error}",
                        ticket.Id, response.StatusCode, errorContent);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending ticket resolved notification for Ticket ID: {TicketId}", ticket.Id);
                return false;
            }
        }

        private async Task<bool> SendEmailViaSmtpAsync(Ticket ticket, string? recipientEmail)
        {
            try
            {
                if (string.IsNullOrEmpty(recipientEmail))
                {
                    recipientEmail = ticket.CreatedBy?.Email;
                }

                if (string.IsNullOrEmpty(recipientEmail))
                {
                    _logger.LogWarning("No recipient email address found for ticket {TicketId}", ticket.Id);
                    return false;
                }

                if (string.IsNullOrEmpty(_smtpUsername) || string.IsNullOrEmpty(_smtpPassword))
                {
                    _logger.LogError("SMTP username or password not configured");
                    return false;
                }

                using var mailMessage = new MailMessage();
                mailMessage.From = new MailAddress(_smtpFromEmail ?? _smtpUsername!, _smtpFromName);
                mailMessage.To.Add(recipientEmail);
                mailMessage.Subject = $"Ticket #{ticket.Id} Çözüldü: {ticket.Title}";
                mailMessage.Body = CreateEmailBody(ticket);
                mailMessage.IsBodyHtml = true;

                using var smtpClient = new SmtpClient(_smtpHost, _smtpPort);
                smtpClient.EnableSsl = true;
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = new System.Net.NetworkCredential(_smtpUsername, _smtpPassword);
                smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtpClient.Timeout = 30000; // 30 seconds

                await smtpClient.SendMailAsync(mailMessage);
                
                _logger.LogInformation("Ticket resolved notification email sent successfully via SMTP for Ticket ID: {TicketId} to {Email}", 
                    ticket.Id, recipientEmail);
                return true;
            }
            catch (SmtpException ex)
            {
                _logger.LogError(ex, "SMTP error sending email for Ticket ID: {TicketId}. Status: {StatusCode}", 
                    ticket.Id, ex.StatusCode);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email via SMTP for Ticket ID: {TicketId}", ticket.Id);
                return false;
            }
        }

        private string CreateEmailBody(Ticket ticket)
        {
            var body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #4CAF50; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background-color: #f9f9f9; padding: 20px; border: 1px solid #ddd; }}
        .info-row {{ margin: 10px 0; padding: 10px; background-color: white; border-left: 4px solid #4CAF50; }}
        .info-label {{ font-weight: bold; color: #555; }}
        .footer {{ text-align: center; padding: 20px; color: #777; font-size: 12px; }}
        .badge {{ display: inline-block; padding: 5px 10px; border-radius: 3px; font-size: 12px; font-weight: bold; }}
        .badge-success {{ background-color: #4CAF50; color: white; }}
        .badge-high {{ background-color: #f44336; color: white; }}
        .badge-medium {{ background-color: #ff9800; color: white; }}
        .badge-low {{ background-color: #9e9e9e; color: white; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>✅ Ticket Çözüldü</h1>
        </div>
        <div class='content'>
            <div class='info-row'>
                <span class='info-label'>Ticket ID:</span> #{ticket.Id}
            </div>
            <div class='info-row'>
                <span class='info-label'>Başlık:</span> {ticket.Title}
            </div>
            <div class='info-row'>
                <span class='info-label'>Durum:</span> 
                <span class='badge badge-success'>{GetStatusDisplayName(ticket.Status)}</span>
            </div>
            <div class='info-row'>
                <span class='info-label'>Kategori:</span> {ticket.Category ?? "Belirtilmemiş"}
            </div>
            <div class='info-row'>
                <span class='info-label'>Öncelik:</span> 
                <span class='badge badge-{ticket.Priority.ToString().ToLower()}'>{GetPriorityDisplayName(ticket.Priority)}</span>
            </div>
            <div class='info-row'>
                <span class='info-label'>Departman:</span> {ticket.Department?.Name ?? "Bilinmiyor"}
            </div>
            <div class='info-row'>
                <span class='info-label'>Oluşturan:</span> {ticket.CreatedBy?.FullName ?? "Bilinmiyor"}
            </div>
            <div class='info-row'>
                <span class='info-label'>Atanan:</span> {ticket.AssignedTo?.FullName ?? "Atanmamış"}
            </div>
            <div class='info-row'>
                <span class='info-label'>Çözülme Tarihi:</span> {ticket.ResolvedAt?.ToString("dd.MM.yyyy HH:mm") ?? DateTime.UtcNow.ToString("dd.MM.yyyy HH:mm")}
            </div>
            <div class='info-row'>
                <span class='info-label'>Oluşturulma Tarihi:</span> {ticket.CreatedAt.ToString("dd.MM.yyyy HH:mm")}
            </div>
            <hr style='margin: 20px 0; border: none; border-top: 1px solid #ddd;'>
            <div>
                <h3 style='color: #555;'>Açıklama:</h3>
                <p style='background-color: white; padding: 15px; border-radius: 3px;'>{GetShortDescription(ticket.Description)}</p>
            </div>
        </div>
        <div class='footer'>
            <p>Bu e-posta otomatik olarak Ticket Sistemi tarafından gönderilmiştir.</p>
            <p>Ticket detaylarını görüntülemek için sistemde giriş yapabilirsiniz.</p>
        </div>
    </div>
</body>
</html>";
            return body;
        }

        private object CreateGenericPayload(Ticket ticket, string? recipientEmail)
        {
            return new
            {
                ticketId = ticket.Id,
                title = ticket.Title,
                description = GetShortDescription(ticket.Description),
                status = ticket.Status.ToString(),
                category = ticket.Category ?? "Belirtilmemiş",
                priority = ticket.Priority.ToString(),
                department = ticket.Department?.Name ?? "Bilinmiyor",
                createdBy = ticket.CreatedBy?.FullName ?? "Bilinmiyor",
                assignedTo = ticket.AssignedTo?.FullName ?? "Atanmamış",
                resolvedAt = ticket.ResolvedAt?.ToString("yyyy-MM-dd HH:mm:ss UTC") ?? DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC"),
                createdAt = ticket.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss UTC"),
                recipientEmail = recipientEmail,
                notificationType = "ticket_resolved"
            };
        }

        private object CreateEmailPayload(Ticket ticket, string? recipientEmail)
        {
            return new
            {
                to = recipientEmail,
                subject = $"Ticket #{ticket.Id} Çözüldü: {ticket.Title}",
                body = $@"
                    <h2>Ticket Çözüldü</h2>
                    <p><strong>Ticket ID:</strong> {ticket.Id}</p>
                    <p><strong>Başlık:</strong> {ticket.Title}</p>
                    <p><strong>Durum:</strong> {GetStatusDisplayName(ticket.Status)}</p>
                    <p><strong>Kategori:</strong> {ticket.Category ?? "Belirtilmemiş"}</p>
                    <p><strong>Öncelik:</strong> {GetPriorityDisplayName(ticket.Priority)}</p>
                    <p><strong>Departman:</strong> {ticket.Department?.Name ?? "Bilinmiyor"}</p>
                    <p><strong>Oluşturan:</strong> {ticket.CreatedBy?.FullName ?? "Bilinmiyor"}</p>
                    <p><strong>Atanan:</strong> {ticket.AssignedTo?.FullName ?? "Atanmamış"}</p>
                    <p><strong>Çözülme Tarihi:</strong> {ticket.ResolvedAt?.ToString("dd.MM.yyyy HH:mm") ?? DateTime.UtcNow.ToString("dd.MM.yyyy HH:mm")}</p>
                    <hr>
                    <h3>Açıklama:</h3>
                    <p>{GetShortDescription(ticket.Description)}</p>
                ",
                isHtml = true
            };
        }

        private object CreateSlackPayload(Ticket ticket, string? recipientEmail)
        {
            return new
            {
                text = $"Ticket #{ticket.Id} Çözüldü",
                blocks = new object[]
                {
                    new
                    {
                        type = "header",
                        text = new
                        {
                            type = "plain_text",
                            text = $"✅ Ticket #{ticket.Id} Çözüldü"
                        }
                    },
                    new
                    {
                        type = "section",
                        fields = new object[]
                        {
                            new { type = "mrkdwn", text = $"*Başlık:*\n{ticket.Title}" },
                            new { type = "mrkdwn", text = $"*Durum:*\n{GetStatusDisplayName(ticket.Status)}" },
                            new { type = "mrkdwn", text = $"*Kategori:*\n{ticket.Category ?? "Belirtilmemiş"}" },
                            new { type = "mrkdwn", text = $"*Öncelik:*\n{GetPriorityDisplayName(ticket.Priority)}" },
                            new { type = "mrkdwn", text = $"*Departman:*\n{ticket.Department?.Name ?? "Bilinmiyor"}" },
                            new { type = "mrkdwn", text = $"*Oluşturan:*\n{ticket.CreatedBy?.FullName ?? "Bilinmiyor"}" },
                            new { type = "mrkdwn", text = $"*Atanan:*\n{ticket.AssignedTo?.FullName ?? "Atanmamış"}" },
                            new { type = "mrkdwn", text = $"*Çözülme Tarihi:*\n{ticket.ResolvedAt?.ToString("dd.MM.yyyy HH:mm") ?? DateTime.UtcNow.ToString("dd.MM.yyyy HH:mm")}" }
                        }
                    },
                    new
                    {
                        type = "section",
                        text = new
                        {
                            type = "mrkdwn",
                            text = $"*Açıklama:*\n{GetShortDescription(ticket.Description)}"
                        }
                    }
                }
            };
        }

        private string GetShortDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                return "Açıklama yok";
            
            return description.Length > 200 ? description.Substring(0, 200) + "..." : description;
        }

        private string GetStatusDisplayName(TicketStatus status)
        {
            return status switch
            {
                TicketStatus.Open => "Açık",
                TicketStatus.InProgress => "İşlemde",
                TicketStatus.Resolved => "Çözüldü",
                TicketStatus.Closed => "Kapatıldı",
                _ => status.ToString()
            };
        }

        private string GetPriorityDisplayName(Priority priority)
        {
            return priority switch
            {
                Priority.Low => "Düşük",
                Priority.Medium => "Orta",
                Priority.High => "Yüksek",
                _ => priority.ToString()
            };
        }

        private void LogNotificationDetails(Ticket ticket, string? recipientEmail)
        {
            _logger.LogInformation(
                @"TICKET RESOLVED NOTIFICATION
                Ticket ID: {TicketId}
                Başlık: {Title}
                Durum: {Status}
                Kategori: {Category}
                Öncelik: {Priority}
                Departman: {Department}
                Oluşturan: {CreatedBy}
                Atanan: {AssignedTo}
                Çözülme Tarihi: {ResolvedAt}
                Alıcı E-posta: {Email}
                Açıklama: {Description}",
                ticket.Id,
                ticket.Title,
                GetStatusDisplayName(ticket.Status),
                ticket.Category ?? "Belirtilmemiş",
                GetPriorityDisplayName(ticket.Priority),
                ticket.Department?.Name ?? "Bilinmiyor",
                ticket.CreatedBy?.FullName ?? "Bilinmiyor",
                ticket.AssignedTo?.FullName ?? "Atanmamış",
                ticket.ResolvedAt?.ToString("dd.MM.yyyy HH:mm") ?? DateTime.UtcNow.ToString("dd.MM.yyyy HH:mm"),
                recipientEmail ?? "N/A",
                GetShortDescription(ticket.Description));
        }
    }
}

