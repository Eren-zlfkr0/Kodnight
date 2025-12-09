# Gmail Yapılandırma Kontrol Listesi

## ✅ Doğru Yapılandırılmış Alanlar

- ✅ `Type: "gmail"` - Doğru
- ✅ `SmtpHost: "smtp.gmail.com"` - Doğru
- ✅ `SmtpPort: 587` - Doğru
- ✅ `SmtpFromName: "Ticket Sistemi"` - Doğru

## ⚠️ Doldurulması Gereken Alanlar

### 1. SmtpUsername (Gerekli)
```json
"SmtpUsername": "your-email@gmail.com"
```
**Örnek:** `"yourname@gmail.com`

### 2. SmtpPassword (Gerekli - App Password)
```json
"SmtpPassword": "xxxx xxxx xxxx xxxx"
```
**Önemli:** 
- Normal Gmail şifreniz DEĞİL!
- Gmail App Password olmalı (16 haneli)
- Boşluklar olabilir veya olmayabilir

### 3. SmtpFromEmail (Opsiyonel ama önerilen)
```json
"SmtpFromEmail": "your-email@gmail.com"
```
**Not:** Boş bırakılırsa SmtpUsername kullanılır.

## 📝 Tam Örnek Yapılandırma

```json
{
  "Notification": {
    "Type": "gmail",
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "SmtpUsername": "your-email@gmail.com",
    "SmtpPassword": "abcd efgh ijkl mnop",
    "SmtpFromEmail": "your-email@gmail.com",
    "SmtpFromName": "Ticket Sistemi"
  }
}
```

## 🔐 Gmail App Password Nasıl Alınır?

1. [Google Hesabım](https://myaccount.google.com/) → Güvenlik
2. **2 Adımlı Doğrulama** aktif olmalı
3. **Uygulama şifreleri** → Yeni oluştur
4. 16 haneli şifreyi kopyalayın

Detaylı rehber: `GMAIL_SETUP.md`

## ✅ Test Etme

1. Tüm alanları doldurun
2. Uygulamayı çalıştırın: `dotnet run`
3. Bir ticket'ı "Resolved" yapın
4. E-posta gönderilip gönderilmediğini kontrol edin

## 🆘 Hata Durumunda

- **"Invalid username or password"** → App Password kullandığınızdan emin olun
- **"The SMTP server requires a secure connection"** → Port 587 olduğundan emin olun
- Log dosyalarını kontrol edin

