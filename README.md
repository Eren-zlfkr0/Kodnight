# CampuSupport - Kampüs Destek & Ticket Yönetim Sistemi

CampuSupport, kampüs içi destek birimlerine ticket açma ve yönetim sistemi sağlayan bir ASP.NET Core MVC uygulamasıdır.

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

2. **NuGet paketlerini geri yükleyin**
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

### Ticket Açma
1. Giriş yapın (veya kayıt olun)
2. "Yeni Ticket Aç" butonuna tıklayın
3. Başlık, açıklama, departman ve öncelik bilgilerini girin
4. "Ticket Aç" butonuna tıklayın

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
├── Data/                # DbContext ve Seed Data
│   ├── ApplicationDbContext.cs
│   └── SeedData.cs
├── Views/               # Razor Views
│   ├── Account/
│   ├── Tickets/
│   ├── Departments/
│   └── Shared/
├── wwwroot/             # Statik dosyalar
└── Program.cs           # Uygulama yapılandırması
```

## Geliştirme Notları

- Veritabanı ilk çalıştırmada otomatik olarak oluşturulur (EnsureCreatedAsync)
- Seed data otomatik olarak yüklenir (roller, departmanlar, test kullanıcıları)
- Şifre gereksinimleri: En az 6 karakter, bir rakam, bir küçük harf
- E-posta doğrulaması kapalıdır (geliştirme için)

## Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

## İletişim

Sorularınız için lütfen proje yöneticisi ile iletişime geçin.

