# 🚀 Hızlı Başlangıç - API Key Kurulumu

## ⚡ En Hızlı Yol (Test İçin)

### 1. Webhook.site ile Test (2 Dakika)

1. **Webhook.site'a gidin:** https://webhook.site
2. **Benzersiz URL'inizi kopyalayın** (otomatik oluşturulur)
3. **appsettings.json** dosyasını açın
4. Şu şekilde güncelleyin:

```json
{
  "Notification": {
    "ApiUrl": "https://webhook.site/your-unique-id-here",
    "Type": "generic"
  }
}
```

5. **Uygulamayı çalıştırın** ve bir ticket'ı "Resolved" yapın
6. **Webhook.site'da bildirimi görüntüleyin!** ✅

---

## 📧 E-posta Göndermek İçin (Gmail)

### Gmail SMTP (Önerilen - Ücretsiz)

1. **Gmail App Password oluşturun:**
   - [Google Hesabım](https://myaccount.google.com/) → Güvenlik
   - 2 Adımlı Doğrulama'yı aktifleştirin
   - Uygulama şifreleri → Yeni oluştur
   - 16 haneli şifreyi kopyalayın

2. **appsettings.json** güncelleyin:

```json
{
  "Notification": {
    "Type": "gmail",
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "SmtpUsername": "your-email@gmail.com",
    "SmtpPassword": "your-16-digit-app-password",
    "SmtpFromEmail": "your-email@gmail.com",
    "SmtpFromName": "Ticket Sistemi"
  }
}
```

**Detaylı kurulum:** `GMAIL_SETUP.md` dosyasına bakın.

### Alternatif: SendGrid (Ücretsiz - Ayda 100 e-posta)

1. **Hesap oluşturun:** https://sendgrid.com
2. **API Key oluşturun:**
   - Dashboard → Settings → API Keys
   - Create API Key → Full Access
   - Key'i kopyalayın
3. **appsettings.json** güncelleyin:

```json
{
  "Notification": {
    "ApiKey": "SG.your-key-here",
    "ApiUrl": "https://api.sendgrid.com/v3/mail/send",
    "Type": "email",
    "AuthType": "Bearer"
  }
}
```

---

## 💬 Slack Bildirimi İçin

1. **Slack workspace'inize gidin**
2. **Webhook oluşturun:**
   - https://api.slack.com/apps
   - Create New App → From scratch
   - Incoming Webhooks → Activate
   - Add New Webhook → Kanal seçin
   - Webhook URL'i kopyalayın
3. **appsettings.json** güncelleyin:

```json
{
  "Notification": {
    "ApiUrl": "https://hooks.slack.com/services/YOUR/WEBHOOK/URL",
    "Type": "slack"
  }
}
```

---

## 🔐 .env Dosyası Kullanımı (Önerilen)

1. **ticket011** klasöründe `.env` dosyası oluşturun
2. **env.example** dosyasını referans alın
3. **Gmail SMTP ayarlarınızı ekleyin:**

```env
NOTIFICATION_TYPE=gmail
NOTIFICATION_SMTP_USERNAME=your-email@gmail.com
NOTIFICATION_SMTP_PASSWORD=your-16-digit-app-password
NOTIFICATION_SMTP_FROM_EMAIL=your-email@gmail.com
NOTIFICATION_SMTP_FROM_NAME=Ticket Sistemi
```

4. **Uygulama otomatik olarak .env dosyasını okur!** ✅

**Not:** Gmail App Password nasıl alınır? → `GMAIL_SETUP.md` dosyasına bakın.

---

## 📝 appsettings.json Kullanımı

**appsettings.json** dosyasını düzenleyin:

```json
{
  "Notification": {
    "ApiKey": "your-api-key",
    "ApiUrl": "https://your-api-endpoint.com",
    "Type": "generic",
    "AuthType": "Bearer"
  }
}
```

---

## ✅ Test Etme

### Yöntem 1: Webhook.site
- En kolay test yöntemi
- Gerçek zamanlı bildirim görüntüleme
- Ücretsiz

### Yöntem 2: Log Kontrolü
- API URL boş bırakılırsa log'a yazılır
- Konsol çıktısını kontrol edin

---

## 🆘 Sorun mu Yaşıyorsunuz?

1. **API key doğru mu?** - Boşluk veya yeni satır olmamalı
2. **URL doğru mu?** - https:// ile başlamalı
3. **Log'ları kontrol edin** - Hata mesajları orada
4. **Detaylı rehber:** `API_KEYS_GUIDE.md` dosyasına bakın

---

## 📚 Daha Fazla Bilgi

- **Detaylı API Key Rehberi:** `API_KEYS_GUIDE.md`
- **Bildirim Kurulumu:** `NOTIFICATION_SETUP.md`
- **Sorun Giderme:** Log dosyalarını kontrol edin

---

## 💡 Öneriler

- **E-posta için:** Gmail SMTP (en kolay ve ücretsiz)
- **Test için:** Webhook.site kullanın
- **Production için:** Gmail SMTP veya SendGrid
- **Takım bildirimleri için:** Slack webhook
- **API key'leri asla GitHub'a commit etmeyin!**

