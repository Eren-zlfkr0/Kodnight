# Gmail SMTP Kurulumu

Gmail üzerinden e-posta göndermek için adım adım kurulum rehberi.

## 📋 Gereksinimler

1. Gmail hesabı
2. Gmail App Password (Uygulama Şifresi)

## 🔐 Gmail App Password Oluşturma

### Adım 1: 2 Adımlı Doğrulamayı Aktifleştirin

1. [Google Hesabım](https://myaccount.google.com/) sayfasına gidin
2. Sol menüden **Güvenlik** seçin
3. **2 Adımlı Doğrulama** bölümüne gidin
4. Eğer aktif değilse, **Başlat** butonuna tıklayın
5. Telefon numaranızı doğrulayın

### Adım 2: App Password Oluşturun

1. **Güvenlik** sayfasında **2 Adımlı Doğrulama** bölümüne gidin
2. Sayfanın altında **Uygulama şifreleri** linkine tıklayın
3. **Uygulama seçin** dropdown'ından **E-posta** seçin
4. **Cihaz seçin** dropdown'ından **Diğer (Özel ad)** seçin
5. Özel ad girin (örn: "Ticket Sistemi")
6. **Oluştur** butonuna tıklayın
7. **16 haneli şifreyi kopyalayın** (sadece bir kez gösterilir!)

**Önemli:** Bu şifreyi güvenli bir yerde saklayın. Normal Gmail şifrenizi kullanmayın!

---

## ⚙️ Yapılandırma

### Yöntem 1: appsettings.json

`ticket011/appsettings.json` dosyasını açın ve şu şekilde güncelleyin:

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

### Yöntem 2: .env Dosyası (Önerilen)

Proje kök dizininde `.env` dosyası oluşturun:

```env
NOTIFICATION_TYPE=gmail
NOTIFICATION_SMTP_HOST=smtp.gmail.com
NOTIFICATION_SMTP_PORT=587
NOTIFICATION_SMTP_USERNAME=your-email@gmail.com
NOTIFICATION_SMTP_PASSWORD=your-16-digit-app-password
NOTIFICATION_SMTP_FROM_EMAIL=your-email@gmail.com
NOTIFICATION_SMTP_FROM_NAME=Ticket Sistemi
```

**Önemli:** `.env` dosyası zaten `.gitignore`'da, güvenli!

---

## ✅ Test Etme

1. Yapılandırmayı tamamlayın
2. Uygulamayı çalıştırın:
   ```bash
   dotnet run
   ```
3. Bir ticket oluşturun
4. Ticket'ı "Resolved" (Çözüldü) durumuna getirin
5. Ticket'ı oluşturan kullanıcının e-posta adresine bildirim gönderilecek

---

## 🔍 Sorun Giderme

### "Invalid username or password" Hatası

**Çözüm:**
- App Password kullandığınızdan emin olun (normal şifre değil!)
- App Password'ün doğru kopyalandığından emin olun (boşluk olmamalı)
- 2 Adımlı Doğrulama'nın aktif olduğundan emin olun

### "The SMTP server requires a secure connection" Hatası

**Çözüm:**
- Port 587 kullandığınızdan emin olun
- SSL'in aktif olduğundan emin olun (kodda otomatik)

### E-posta Gelen Kutusunda Görünmüyor

**Kontrol Edin:**
- Spam klasörünü kontrol edin
- Gmail filtrelerini kontrol edin
- Log dosyalarını kontrol edin (hata var mı?)

### "Less secure app access" Hatası

**Not:** Google artık "Less secure apps" özelliğini kaldırdı. Mutlaka **App Password** kullanmalısınız!

---

## 📧 E-posta Formatı

Gönderilen e-posta şu bilgileri içerir:

- ✅ Ticket ID
- ✅ Başlık
- ✅ Durum (Çözüldü)
- ✅ Kategori
- ✅ Öncelik
- ✅ Departman
- ✅ Oluşturan
- ✅ Atanan
- ✅ Çözülme Tarihi
- ✅ Açıklama

E-posta HTML formatında, güzel bir tasarımla gönderilir.

---

## 🔒 Güvenlik Önerileri

1. **App Password'ü asla paylaşmayın**
2. **.env dosyasını GitHub'a commit etmeyin** (zaten .gitignore'da)
3. **Production'da appsettings.json'ı şifreleyin**
4. **App Password'ü düzenli olarak yenileyin**
5. **Sadece gerekli izinleri verin**

---

## 📝 Örnek Yapılandırma

### Development Ortamı

```env
NOTIFICATION_TYPE=gmail
NOTIFICATION_SMTP_USERNAME=dev@example.com
NOTIFICATION_SMTP_PASSWORD=xxxx xxxx xxxx xxxx
```

### Production Ortamı

```env
NOTIFICATION_TYPE=gmail
NOTIFICATION_SMTP_USERNAME=support@yourcompany.com
NOTIFICATION_SMTP_PASSWORD=xxxx xxxx xxxx xxxx
NOTIFICATION_SMTP_FROM_NAME=Your Company Support
```

---

## 🆘 Yardım

Sorun yaşıyorsanız:

1. **Log dosyalarını kontrol edin** - Hata mesajları orada
2. **Gmail hesap ayarlarını kontrol edin** - 2 Adımlı Doğrulama aktif mi?
3. **App Password'ü yeniden oluşturun** - Eski şifre çalışmıyorsa
4. **Firewall ayarlarını kontrol edin** - Port 587 açık mı?

---

## 💡 İpuçları

- **Günlük limit:** Gmail günde 500 e-posta gönderme limiti vardır
- **Spam riski:** Çok fazla e-posta gönderirseniz spam olarak işaretlenebilir
- **Alternatif:** Production için SendGrid veya Mailgun gibi servisler daha iyi olabilir
- **Test:** Önce kendi e-posta adresinize test gönderin

---

## 📚 Ek Kaynaklar

- [Google App Passwords](https://support.google.com/accounts/answer/185833)
- [Gmail SMTP Settings](https://support.google.com/mail/answer/7126229)
- [2-Step Verification](https://support.google.com/accounts/answer/185839)

