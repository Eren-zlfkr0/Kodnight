# Harici Bildirim API Kurulumu

Ticket "Resolved" (Çözüldü) durumuna geçtiğinde harici bir API üzerinden bildirim gönderilir.

## Desteklenen Bildirim Türleri

1. **Generic** (Varsayılan) - Genel webhook formatı
2. **Slack** - Slack webhook formatı
3. **Email** - E-posta API formatı

## Yapılandırma

### appsettings.json

```json
{
  "Notification": {
    "ApiKey": "your-api-key-here",
    "ApiUrl": "https://your-api-endpoint.com/api/notify",
    "Type": "generic",
    "AuthType": "Bearer"
  }
}
```

### .env Dosyası (Alternatif)

```env
NOTIFICATION_API_KEY=your-api-key-here
NOTIFICATION_API_URL=https://your-api-endpoint.com/api/notify
NOTIFICATION_TYPE=generic
NOTIFICATION_AUTH_TYPE=Bearer
```

## Bildirim İçeriği

Bildirim payload'ında şu bilgiler bulunur:

- **ticketId**: Ticket ID
- **title**: Başlık
- **description**: Kısa açıklama (ilk 200 karakter)
- **status**: Son durum (Resolved)
- **category**: Kategori (örn: İnternet, Yazılım, Donanım)
- **priority**: Öncelik (Low, Medium, High)
- **department**: Departman adı
- **createdBy**: Oluşturan kullanıcı adı
- **assignedTo**: Atanan kullanıcı adı
- **resolvedAt**: Çözülme tarihi
- **createdAt**: Oluşturulma tarihi
- **recipientEmail**: Alıcı e-posta adresi

## Bildirim Formatları

### 1. Generic Format (Varsayılan)

```json
{
  "ticketId": 123,
  "title": "İnternet bağlantı sorunu",
  "description": "Kampüste WiFi bağlantısı çalışmıyor...",
  "status": "Resolved",
  "category": "İnternet",
  "priority": "High",
  "department": "Bilgi İşlem",
  "createdBy": "Ahmet Yılmaz",
  "assignedTo": "Mehmet Demir",
  "resolvedAt": "2024-01-15 14:30:00 UTC",
  "createdAt": "2024-01-15 10:00:00 UTC",
  "recipientEmail": "student@campus.edu",
  "notificationType": "ticket_resolved"
}
```

### 2. Slack Format

Slack webhook için `Type: "slack"` ayarlayın:

```json
{
  "text": "Ticket #123 Çözüldü",
  "blocks": [
    {
      "type": "header",
      "text": {
        "type": "plain_text",
        "text": "✅ Ticket #123 Çözüldü"
      }
    },
    {
      "type": "section",
      "fields": [
        { "type": "mrkdwn", "text": "*Başlık:*\nİnternet bağlantı sorunu" },
        { "type": "mrkdwn", "text": "*Durum:*\nÇözüldü" },
        { "type": "mrkdwn", "text": "*Kategori:*\nİnternet" },
        { "type": "mrkdwn", "text": "*Öncelik:*\nYüksek" }
      ]
    }
  ]
}
```

**Slack Webhook URL Örneği:**
```
https://hooks.slack.com/services/YOUR/WEBHOOK/URL
```

### 3. Email Format

E-posta API için `Type: "email"` ayarlayın:

```json
{
  "to": "student@campus.edu",
  "subject": "Ticket #123 Çözüldü: İnternet bağlantı sorunu",
  "body": "<h2>Ticket Çözüldü</h2><p><strong>Ticket ID:</strong> 123</p>...",
  "isHtml": true
}
```

## Kimlik Doğrulama

### Bearer Token (Varsayılan)

```json
{
  "Notification": {
    "ApiKey": "your-bearer-token",
    "AuthType": "Bearer"
  }
}
```

Header: `Authorization: Bearer your-bearer-token`

### Basic Authentication

```json
{
  "Notification": {
    "ApiKey": "username:password",
    "AuthType": "Basic"
  }
}
```

Header: `Authorization: Basic base64(username:password)`

## Test Etme

### 1. Webhook.site ile Test

1. [webhook.site](https://webhook.site) adresine gidin
2. Benzersiz URL'inizi kopyalayın
3. `appsettings.json`'da `Notification:ApiUrl` olarak ayarlayın
4. Bir ticket'ı "Resolved" yapın
5. webhook.site'da bildirimi görüntüleyin

### 2. Log ile Test

API URL'i boş bırakırsanız, bildirim sadece log'a yazılır:

```json
{
  "Notification": {
    "ApiUrl": ""
  }
}
```

## Örnek Servisler

### SendGrid (E-posta)

```json
{
  "Notification": {
    "ApiKey": "SG.your-sendgrid-api-key",
    "ApiUrl": "https://api.sendgrid.com/v3/mail/send",
    "Type": "email",
    "AuthType": "Bearer"
  }
}
```

### Slack Webhook

```json
{
  "Notification": {
    "ApiKey": "",
    "ApiUrl": "https://hooks.slack.com/services/YOUR/WEBHOOK/URL",
    "Type": "slack"
  }
}
```

### Twilio (SMS)

```json
{
  "Notification": {
    "ApiKey": "your-twilio-auth-token",
    "ApiUrl": "https://api.twilio.com/2010-04-01/Accounts/YOUR_ACCOUNT_SID/Messages.json",
    "Type": "generic",
    "AuthType": "Basic"
  }
}
```

## Hata Yönetimi

- Bildirim gönderilemezse, hata log'a yazılır ancak ticket işlemi başarısız olmaz
- API yanıt vermezse, 30 saniye timeout sonrası hata loglanır
- API URL yapılandırılmamışsa, bildirim sadece log'a yazılır

## Log Örnekleri

Başarılı bildirim:
```
[Information] Ticket resolved notification sent successfully for Ticket ID: 123
```

Hata durumu:
```
[Error] Failed to send notification for Ticket ID: 123. Status: 401, Error: Unauthorized
```

## Sorun Giderme

1. **Bildirim gönderilmiyor**
   - API URL'in doğru olduğundan emin olun
   - API Key'in geçerli olduğundan emin olun
   - Log dosyalarını kontrol edin

2. **401 Unauthorized**
   - API Key'i kontrol edin
   - AuthType'ın doğru olduğundan emin olun (Bearer/Basic)

3. **Timeout hatası**
   - API servisinin erişilebilir olduğundan emin olun
   - Firewall ayarlarını kontrol edin

