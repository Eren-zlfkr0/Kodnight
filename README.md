# CampuSupport - AI Destekli Kampüs Destek & Ticket Yönetim Sistemi

CampuSupport, kampüs içi destek birimlerine ticket açma ve yönetim sistemi sağlayan, AI destekli bir ASP.NET Core MVC uygulamasıdır.

## 🚀 Bölüm 2 Özellikleri (AI & API Entegrasyonu)

### AI Destekli Özellikler
- **Otomatik Kategori ve Öncelik Önerisi**: Ticket açılırken AI, açıklamayı analiz ederek kategori ve öncelik önerir
- **AI Özet**: Support personeli için ticket açıklamalarının otomatik özeti
- **AI Cevap Taslağı**: Support personeli için profesyonel cevap taslakları

### Harici API Entegrasyonu
- **Bildirim Sistemi**: Ticket çözüldüğünde e-posta/Slack webhook üzerinden bildirim gönderimi
- **Yapılandırılabilir API**: Email, Slack veya diğer webhook servisleri için esnek yapı

### Geliştirme ve DevOps
- **Git Branch Yapısı**: main, dev ve feature branch'leri
- **CI/CD Pipeline**: GitHub Actions ile otomatik build ve test
- **API Dokümantasyonu**: Swagger/OpenAPI ile tam dokümantasyon
- **Test Kapsamı**: Unit ve integration testler
- **Logging**: Kapsamlı logging sistemi (ticket, AI, bildirim işlemleri)

## Özellikler

### Kullanıcı Yönetimi
- Kullanıcı kayıt ve giriş sistemi (E-posta + Şifre veya Öğrenci Numarası + Şifre)
- Rol tabanlı yetkilendirme (Student, Support, Department, Admin)
- ASP.NET Core Identity kullanımı

### Ticket Yönetimi
- Öğrenci/Akademisyen/İdari personel ticket açabilir
- Ticket durumları: Open, In Progress, Resolved, Closed
- Öncelik seviyeleri: Low, Medium, High
- Departman bazlı ticket atama
- Ticket filtreleme ve sıralama

### Roller ve Yetkiler

#### Öğrenci/Akademisyen/İdari (Student)
- Kendi ticket'larını açabilir
- Kendi ticket'larını görüntüleyebilir
- Ticket'larına gelen yanıtları görebilir

#### Destek Personeli (Support)
- Departmana bağlı olmalıdır
- Kendine atanan ticket'ları yönetebilir
- Ticket durumunu değiştirebilir
- Ticket'lara yorum ekleyebilir
- Departmanındaki açık ticket'ları görebilir

#### Departman Yöneticisi (Department)
- Departmana gelen tüm ticket'ları görebilir
- Ticket'ları destek personeline atayabilir
- Departmana bağlı destek personellerini görebilir
- Haftalık iş analiz raporlarını alabilir

#### Yönetici (Admin)
- Tüm ticket'ları görebilir
- Tüm işlemleri yapabilir
- Kategoriler ve kullanıcı rolleri yönetimi

### Raporlama
- Destek personeli için haftalık iş analiz raporları:
  - Toplam ticket sayısı
  - Tamamlanan ticket sayısı
  - Açık ticket sayısı
  - Ortalama tepki süresi
  - Ortalama çözüm süresi
  - En kısa/uzun çözüm süreleri

## Teknik Detaylar

### Teknolojiler
- **.NET 9.0** - Framework
- **ASP.NET Core MVC** - Web Framework
- **Entity Framework Core** - ORM
- **ASP.NET Core Identity** - Authentication & Authorization
- **SQL Server LocalDB** - Veritabanı
- **Bootstrap 5** - UI Framework
- **OpenAI API** - AI servisleri (kategori/öncelik önerisi, özet, cevap taslağı)
- **Swagger/OpenAPI** - API dokümantasyonu
- **DotNetEnv** - .env dosyası desteği
- **xUnit & Moq** - Test framework'leri

### Veritabanı
- **SQL Server LocalDB** kullanılmaktadır
- Connection String: `Server=(localdb)\MSSQLLocalDB;Database=CampuSupport;Trusted_Connection=True;MultipleActiveResultSets=true`

### Veritabanı Tabloları
- **Users** (ApplicationUser) - Kullanıcılar
- **Tickets** - Ticket'lar
- **Comments** - Yorumlar
- **Departments** - Departmanlar
- **AspNetRoles** - Roller (Identity)
- **AspNetUserRoles** - Kullanıcı-Rol ilişkileri (Identity)

## Kurulum

### Gereksinimler
- .NET 9.0 SDK
- SQL Server LocalDB (genellikle Visual Studio ile birlikte gelir)
- Visual Studio 2022 veya Visual Studio Code

### Adımlar

1. **Projeyi klonlayın veya indirin**
   ```bash
   git clone <repository-url>
   cd ticket011
   ```

2. **.env dosyası oluşturun** (opsiyonel)
   
   Proje kök dizininde `.env` dosyası oluşturun:
   ```env
   AI_API_KEY=your-openai-api-key
   AI_API_URL=https://api.openai.com/v1/chat/completions
   AI_MODEL=gpt-3.5-turbo
   NOTIFICATION_API_KEY=your-notification-api-key
   NOTIFICATION_API_URL=https://your-webhook-url.com/api/notify
   ```
   
   Veya `appsettings.json` dosyasında yapılandırabilirsiniz.

3. **NuGet paketlerini geri yükleyin**
   ```bash
   dotnet restore
   ```

3. **Veritabanını kontrol edin**
   
   **ÖNEMLİ:** Bu proje `EnsureCreatedAsync()` kullanıyor, bu yüzden migration'a gerek yoktur. 
   Veritabanı uygulama ilk çalıştırıldığında otomatik olarak oluşturulur.
   
   Ancak manuel olarak oluşturmak isterseniz:
   ```bash
   dotnet ef database update
   ```
   
   Not: Eğer Entity Framework Core Tools yüklü değilse:
   ```bash
   dotnet tool install --global dotnet-ef
   ```

4. **SQL Server LocalDB Kontrolü**
   
   SQL Server LocalDB'nin kurulu olduğundan emin olun. Kontrol etmek için:
   ```bash
   sqllocaldb info MSSQLLocalDB
   ```
   
   Eğer LocalDB kurulu değilse:
   - Visual Studio Installer'dan "SQL Server Express LocalDB" bileşenini yükleyin
   - Veya SQL Server Express'i indirip yükleyin

5. **Uygulamayı çalıştırın**
   ```bash
   dotnet run
   ```

   Veya Visual Studio'da F5 tuşuna basın.

6. **Hata Durumunda**
   
   Eğer veritabanı hataları alıyorsanız, detaylı sorun giderme için **SORUN_GIDERME.md** dosyasına bakın.
   
   **Hızlı Çözümler:**
   - Konsol çıktısını kontrol edin (hata mesajları loglanır)
   - `appsettings.json` dosyasındaki connection string'i kontrol edin
   - SQL Server LocalDB'nin çalıştığından emin olun:
     ```powershell
     sqllocaldb start MSSQLLocalDB
     ```
   - Veritabanı adı: **CampuSupport**
   - Connection string: `Server=(localdb)\MSSQLLocalDB;Database=CampuSupport;...`

7. **Tarayıcıda açın**
   - Uygulama genellikle `https://localhost:5001` veya `http://localhost:5000` adresinde çalışır.

## Test Kullanıcıları

Uygulama ilk çalıştırıldığında otomatik olarak aşağıdaki test kullanıcıları oluşturulur:

### Admin
- **E-posta:** admin@campus.edu
- **Şifre:** Admin123!
- **Rol:** Admin

### Departman Yöneticisi
- **E-posta:** dept@campus.edu
- **Şifre:** Dept123!
- **Rol:** Department
- **Departman:** Bilgi İşlem

### Destek Personeli
- **E-posta:** support1@campus.edu
- **Şifre:** Support123!
- **Rol:** Support
- **Departman:** Bilgi İşlem

- **E-posta:** support2@campus.edu
- **Şifre:** Support123!
- **Rol:** Support
- **Departman:** Bilgi İşlem

### Öğrenci
- **E-posta:** student@campus.edu
- **Şifre:** Student123!
- **Rol:** Student
- **Öğrenci Numarası:** 2024001

## Kullanım

### Ticket Açma (AI Destekli)
1. Giriş yapın (veya kayıt olun)
2. "Yeni Ticket Aç" butonuna tıklayın
3. **Sadece açıklama yazın** - AI otomatik olarak kategori ve öncelik önerecektir
4. AI önerilerini inceleyin ve kabul edin veya manuel değiştirin
5. "Ticket Aç" butonuna tıklayın

**Not**: Başlık opsiyoneldir - AI otomatik oluşturabilir.

### Ticket Yönetimi
- **Öğrenci:** Sadece kendi ticket'larını görebilir ve durumlarını takip edebilir
- **Support:** Kendine atanan ticket'ları yönetebilir, durum değiştirebilir ve yorum ekleyebilir
- **Department:** Departmana gelen ticket'ları destek personeline atayabilir
- **Admin:** Tüm ticket'ları yönetebilir

### Rapor Görüntüleme
1. Department veya Admin rolü ile giriş yapın
2. "Destek Personelleri" menüsüne gidin
3. İstediğiniz destek personelinin "Haftalık Rapor" butonuna tıklayın

## Proje Yapısı

```
ticket011/
├── Controllers/          # MVC Controllers
│   ├── AccountController.cs
│   ├── TicketsController.cs
│   ├── DepartmentsController.cs
│   └── CommentsController.cs
├── Models/              # Veritabanı modelleri
│   ├── ApplicationUser.cs
│   ├── Ticket.cs
│   ├── Comment.cs
│   └── Department.cs
├── Services/            # Servis katmanı
│   ├── IAIService.cs
│   ├── OpenAIService.cs
│   ├── INotificationService.cs
│   └── EmailNotificationService.cs
├── Data/                # DbContext ve Seed Data
│   ├── ApplicationDbContext.cs
│   └── SeedData.cs
├── Views/               # Razor Views
│   ├── Account/
│   ├── Tickets/
│   ├── Departments/
│   └── Shared/
├── wwwroot/             # Statik dosyalar
├── .github/workflows/    # CI/CD Pipeline
│   └── ci.yml
├── ticket011.Tests/      # Test projesi
│   ├── Services/
│   └── Controllers/
├── .env                 # Ortam değişkenleri (gitignore'da)
├── appsettings.json     # Yapılandırma
└── Program.cs           # Uygulama yapılandırması
```

## Git Branch Yapısı

- **main**: Stabil, production-ready kod
- **dev**: Geliştirme branch'i
- **feature/***: Yeni özellikler için branch'ler
  - Örnek: `feature/ai-suggestion`, `feature/notification-api`

### Pull Request İş Akışı
1. Feature branch oluştur: `git checkout -b feature/yeni-ozellik`
2. Değişiklikleri yap ve commit et
3. GitHub'da Pull Request oluştur
4. CI pipeline başarılı olmalı
5. Code review sonrası merge

## API Dokümantasyonu

Swagger UI'ya erişmek için:
- Development modunda: `https://localhost:5001/swagger`
- Tüm endpoint'ler dokümante edilmiştir

## Testler

Testleri çalıştırmak için:
```bash
cd ticket011.Tests
dotnet test
```

Test kapsamı:
- AI servis testleri (mock)
- Ticket oluşturma testleri
- Controller testleri

## Geliştirme Notları

- Veritabanı ilk çalıştırmada otomatik olarak oluşturulur (EnsureCreatedAsync)
- Seed data otomatik olarak yüklenir (roller, departmanlar, test kullanıcıları)
- Şifre gereksinimleri: En az 6 karakter, bir rakam, bir küçük harf
- E-posta doğrulaması kapalıdır (geliştirme için)
- AI API key yapılandırılmazsa fallback mekanizması devreye girer
- Bildirim API yapılandırılmazsa loglama yapılır (geliştirme için)

## Logging

Sistem aşağıdaki işlemleri loglar:
- Ticket oluşturma/güncelleme
- AI servis çağrıları (başarılı/başarısız)
- Bildirim gönderme denemeleri

Loglar konsola ve debug output'a yazılır.

## Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

## İletişim

Sorularınız için lütfen proje yöneticisi ile iletişime geçin.

