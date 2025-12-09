# Gmail App Password Nasıl Alınır? (Adım Adım)

## 📋 Ön Gereksinimler

**ÖNEMLİ:** Gmail App Password almak için **2 Adımlı Doğrulama** aktif olmalı!

---

## 🔐 ADIM 1: 2 Adımlı Doğrulamayı Aktifleştirin

### Eğer zaten aktifse, ADIM 2'ye geçin.

1. **Google Hesabım sayfasına gidin:**
   - https://myaccount.google.com/
   - Gmail hesabınızla giriş yapın

2. **Sol menüden "Güvenlik" seçin:**
   - Veya direkt: https://myaccount.google.com/security

3. **"2 Adımlı Doğrulama" bölümünü bulun:**
   - Sayfayı aşağı kaydırın
   - "Google'a giriş yapma" bölümünde

4. **"2 Adımlı Doğrulama" üzerine tıklayın**

5. **"Başlat" butonuna tıklayın**

6. **Telefon numaranızı girin:**
   - SMS veya telefon araması ile doğrulama yapın
   - Gelen kodu girin

7. **"Aç" butonuna tıklayın**

✅ **2 Adımlı Doğrulama artık aktif!**

---

## 🔑 ADIM 2: App Password (Uygulama Şifresi) Oluşturun

1. **Güvenlik sayfasına dönün:**
   - https://myaccount.google.com/security
   - Veya "Geri" butonuna tıklayın

2. **"2 Adımlı Doğrulama" bölümüne gidin:**
   - "2 Adımlı Doğrulama" üzerine tıklayın

3. **Sayfanın en altına kaydırın:**
   - "Uygulama şifreleri" bölümünü bulun
   - **"Uygulama şifreleri"** linkine tıklayın

4. **Yeni App Password oluşturun:**
   - **"Uygulama seçin"** dropdown'ından → **"E-posta"** seçin
   - **"Cihaz seçin"** dropdown'ından → **"Diğer (Özel ad)"** seçin
   - Özel ad girin: **"Ticket Sistemi"** (veya istediğiniz bir isim)
   - **"Oluştur"** butonuna tıklayın

5. **16 haneli şifreyi kopyalayın:**
   - Sarı kutuda 16 haneli şifre görünecek
   - Format: `xxxx xxxx xxxx xxxx` (boşluklu) veya `xxxxxxxxxxxxxxxx` (boşluksuz)
   - **HEMEN KOPYALAYIN!** (Sadece bir kez gösterilir!)

---

## 📝 ADIM 3: Şifreyi appsettings.json'a Ekleyin

1. **appsettings.json dosyasını açın**

2. **SmtpPassword alanını bulun:**
   ```json
   "SmtpPassword": ""
   ```

3. **16 haneli şifreyi yapıştırın:**
   ```json
   "SmtpPassword": "abcd efgh ijkl mnop"
   ```
   
   **VEYA** boşluksuz:
   ```json
   "SmtpPassword": "abcdefghijklmnop"
   ```
   
   **Her ikisi de çalışır!**

4. **SmtpUsername alanını da doldurun:**
   ```json
   "SmtpUsername": "your-email@gmail.com"
   ```

5. **SmtpFromEmail alanını doldurun (opsiyonel):**
   ```json
   "SmtpFromEmail": "your-email@gmail.com"
   ```

---

## ✅ ADIM 4: Test Edin

1. **Uygulamayı çalıştırın:**
   ```bash
   dotnet run
   ```

2. **Bir ticket oluşturun ve "Resolved" yapın**

3. **E-posta gönderilip gönderilmediğini kontrol edin**

---

## 🆘 Sorun Giderme

### "Uygulama şifreleri" linki görünmüyor

**Çözüm:**
- 2 Adımlı Doğrulama'nın aktif olduğundan emin olun
- Sayfayı yenileyin (F5)
- Farklı bir tarayıcı deneyin

### "Invalid username or password" hatası

**Çözüm:**
- App Password kullandığınızdan emin olun (normal şifre değil!)
- Şifrenin doğru kopyalandığından emin olun
- Boşlukları kaldırıp tekrar deneyin

### Şifreyi kaybettim

**Çözüm:**
- Yeni bir App Password oluşturun
- Eski şifreyi appsettings.json'dan silin
- Yeni şifreyi ekleyin

---

## 📸 Görsel Rehber (Yakında)

Adımları görsel olarak görmek için:
- Google'da "Gmail App Password" araması yapın
- Google'ın resmi dokümantasyonuna bakın

---

## 💡 İpuçları

1. **App Password'ü güvenli tutun**
   - Asla paylaşmayın
   - GitHub'a commit etmeyin
   - .env dosyası kullanırsanız daha güvenli olur

2. **Her uygulama için farklı şifre oluşturun**
   - "Ticket Sistemi" için bir tane
   - Başka bir uygulama için başka bir tane

3. **Şifreyi not alın**
   - Güvenli bir yerde saklayın
   - Şifreyi kaybederseniz yenisini oluşturmanız gerekir

---

## 🔗 Hızlı Linkler

- **Google Hesabım:** https://myaccount.google.com/
- **Güvenlik Sayfası:** https://myaccount.google.com/security
- **Uygulama Şifreleri:** https://myaccount.google.com/apppasswords

---

## ✅ Kontrol Listesi

- [ ] 2 Adımlı Doğrulama aktif
- [ ] App Password oluşturuldu
- [ ] 16 haneli şifre kopyalandı
- [ ] appsettings.json'a eklendi
- [ ] SmtpUsername dolduruldu
- [ ] Test edildi

---

**Hazırsınız!** Artık Gmail üzerinden e-posta gönderebilirsiniz! 🎉

