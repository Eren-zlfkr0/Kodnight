# Gmail Yapılandırması Nasıl Kullanılır?

## 🎯 Otomatik Kullanım

Gmail yapılandırması **otomatik olarak** kullanılır. Herhangi bir ek işlem yapmanıza gerek yok!

---

## 📧 E-posta Ne Zaman Gönderilir?

Bir ticket **"Resolved" (Çözüldü)** durumuna geçtiğinde otomatik olarak e-posta gönderilir.

---

## 🔄 E-posta Gönderme Senaryoları

### Senaryo 1: Ticket Detay Sayfasından

1. **Ticket detay sayfasına gidin:**
   - Ticket listesinden bir ticket'a tıklayın
   - Veya `/Tickets/Details/{id}` URL'ine gidin

2. **"Çözüldü" butonuna tıklayın:**
   - Sağ tarafta "Durum Değiştir" kartında
   - Yeşil **"✅ Çözüldü"** butonuna tıklayın

3. **Otomatik olarak:**
   - Ticket durumu "Resolved" olur
   - E-posta gönderilir (ticket'ı oluşturan kullanıcıya)

### Senaryo 2: Ticket Düzenleme Sayfasından

1. **Ticket düzenleme sayfasına gidin:**
   - Ticket detay sayfasında **"Detaylı Düzenle"** butonuna tıklayın
   - Veya `/Tickets/Edit/{id}` URL'ine gidin

2. **Durum dropdown'ından "Resolved" seçin:**
   - "Durum" alanından **"Çözüldü"** seçin
   - **"Kaydet"** butonuna tıklayın

3. **Otomatik olarak:**
   - Ticket durumu "Resolved" olur
   - E-posta gönderilir

---

## 👥 Kimler E-posta Gönderebilir?

### ✅ E-posta Gönderebilen Roller:

- **Support (Destek Personeli):** Kendine atanan ticket'ları çözebilir
- **Admin (Yönetici):** Tüm ticket'ları çözebilir

### ❌ E-posta Gönderemeyen Roller:

- **Student (Öğrenci):** Sadece kendi ticket'larını görebilir, çözemez
- **Department (Departman):** Ticket'ları çözemez, sadece atama yapabilir

---

## 📨 E-posta Kime Gönderilir?

E-posta **ticket'ı oluşturan kullanıcıya** gönderilir.

**Örnek:**
- Öğrenci (Ahmet) bir ticket oluşturur
- Support personeli (Mehmet) ticket'ı çözer
- **Ahmet'e e-posta gönderilir** ✅

---

## 📋 E-posta İçeriği

Gönderilen e-posta şu bilgileri içerir:

- ✅ **Ticket ID:** #123
- ✅ **Başlık:** Ticket başlığı
- ✅ **Durum:** Çözüldü
- ✅ **Kategori:** İnternet, Yazılım, vb.
- ✅ **Öncelik:** Düşük, Orta, Yüksek
- ✅ **Departman:** Bilgi İşlem, vb.
- ✅ **Oluşturan:** Kullanıcı adı
- ✅ **Atanan:** Support personeli adı
- ✅ **Çözülme Tarihi:** Tarih ve saat
- ✅ **Açıklama:** Ticket açıklaması (kısa)

---

## 🧪 Test Etme

### Adım 1: Uygulamayı Çalıştırın

```bash
cd ticket011
dotnet run
```

### Adım 2: Test Senaryosu

1. **Öğrenci olarak giriş yapın:**
   - Email: `student@campus.edu`
   - Şifre: `Student123!`

2. **Yeni ticket oluşturun:**
   - "Yeni Ticket Aç" butonuna tıklayın
   - Başlık ve açıklama girin
   - Departman seçin
   - "Ticket Aç" butonuna tıklayın

3. **Support olarak giriş yapın:**
   - Email: `support1@campus.edu`
   - Şifre: `Support123!`

4. **Ticket'ı çözün:**
   - Ticket listesinden ticket'ı açın
   - "✅ Çözüldü" butonuna tıklayın

5. **E-posta kontrolü:**
   - `student@campus.edu` adresine e-posta gönderilmiş olmalı
   - Gelen kutusunu kontrol edin
   - Spam klasörünü de kontrol edin

---

## 🔍 E-posta Gönderilip Gönderilmediğini Kontrol Etme

### Yöntem 1: Log Kontrolü

Uygulama çalışırken konsol çıktısını kontrol edin:

**Başarılı:**
```
[Information] Ticket resolved notification email sent successfully via SMTP for Ticket ID: 123 to student@campus.edu
```

**Hata:**
```
[Error] SMTP error sending email for Ticket ID: 123. Status: InvalidCredentials
```

### Yöntem 2: E-posta Kutusunu Kontrol Etme

- Gelen kutusunu kontrol edin
- Spam klasörünü kontrol edin
- E-posta 1-2 dakika içinde gelir

---

## ⚙️ Yapılandırma Kontrolü

E-posta gönderilmiyorsa, `appsettings.json` dosyasını kontrol edin:

```json
{
  "Notification": {
    "Type": "gmail",
    "SmtpUsername": "erenzulfikar0635@gmail.com",
    "SmtpPassword": "thlr pfih vicu iyyt",
    "SmtpFromEmail": "erenzulfikar0635@gmail.com"
  }
}
```

---

## 🆘 Sorun Giderme

### E-posta Gönderilmiyor

1. **Log'ları kontrol edin** - Hata mesajı var mı?
2. **App Password doğru mu?** - Boşluklar dahil tam olarak yazıldı mı?
3. **2 Adımlı Doğrulama aktif mi?** - Gmail hesabınızda kontrol edin
4. **Gmail limiti aşıldı mı?** - Günde 500 e-posta limiti var

### "Invalid username or password" Hatası

- App Password kullandığınızdan emin olun (normal şifre değil!)
- Şifrenin doğru kopyalandığından emin olun
- Boşlukları kaldırıp tekrar deneyin

### E-posta Spam Klasöründe

- Gmail spam olarak işaretlemiş olabilir
- Gönderen adresini güvenilir olarak işaretleyin

---

## 💡 İpuçları

1. **İlk test:** Kendi e-posta adresinize test gönderin
2. **Log takibi:** Konsol çıktısını izleyin
3. **Gmail limiti:** Günde 500 e-posta gönderebilirsiniz
4. **Production:** Çok fazla e-posta gönderirseniz spam riski var

---

## 📚 İlgili Dosyalar

- **Yapılandırma:** `appsettings.json`
- **Kurulum Rehberi:** `GMAIL_SETUP.md`
- **App Password Rehberi:** `GMAIL_APP_PASSWORD_ADIM_ADIM.md`

---

## ✅ Özet

- ✅ Gmail yapılandırması **otomatik** kullanılır
- ✅ Ticket "Resolved" olduğunda **otomatik** e-posta gönderilir
- ✅ Herhangi bir ek kod yazmanıza gerek yok
- ✅ Sadece ticket'ı çözmeniz yeterli!

**Hazırsınız!** Artık ticket'lar çözüldüğünde otomatik e-posta gönderilecek! 🎉

