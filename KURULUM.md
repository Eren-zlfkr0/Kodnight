# Kurulum Kılavuzu - Başka Bir Bilgisayarda

Bu kılavuz, projeyi başka bir bilgisayarda çalıştırmak için gerekli adımları içerir.

## Gereksinimler

1. **.NET 9.0 SDK** - [İndir](https://dotnet.microsoft.com/download/dotnet/9.0)
2. **SQL Server LocalDB** - Visual Studio ile birlikte gelir veya ayrı indirilebilir
3. **Visual Studio 2022** veya **Visual Studio Code** (opsiyonel)

## Adım Adım Kurulum

### 1. Projeyi İndirin/Klonlayın

```bash
git clone <repository-url>
cd ticket011
```

veya proje dosyalarını başka bir bilgisayara kopyalayın.

### 2. NuGet Paketlerini Geri Yükleyin

```bash
cd ticket011
dotnet restore
```

### 3. SQL Server LocalDB Kontrolü

**LocalDB'nin kurulu olduğunu kontrol edin:**
```bash
sqllocaldb info MSSQLLocalDB
```

**Eğer LocalDB kurulu değilse:**
- Visual Studio Installer'ı açın
- "Modify" butonuna tıklayın
- "Individual components" sekmesine gidin
- "SQL Server Express LocalDB" seçeneğini işaretleyin
- "Modify" butonuna tıklayın

**veya**

- [SQL Server Express'i indirin](https://www.microsoft.com/sql-server/sql-server-downloads)

**LocalDB'yi başlatın:**
```bash
sqllocaldb start MSSQLLocalDB
```

### 4. Connection String Kontrolü

`appsettings.json` dosyasını kontrol edin:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=CampuSupport;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

**Eğer farklı bir SQL Server instance kullanıyorsanız**, connection string'i güncelleyin.

### 5. Uygulamayı Çalıştırın

```bash
dotnet run
```

**İlk çalıştırmada:**
- Veritabanı otomatik olarak oluşturulur
- Roller oluşturulur (Admin, Department, Support, Student)
- Departmanlar oluşturulur
- Test kullanıcıları oluşturulur

### 6. Hata Durumunda

**Veritabanı bağlantı hatası alıyorsanız:**

1. **LocalDB'nin çalıştığından emin olun:**
   ```bash
   sqllocaldb start MSSQLLocalDB
   ```

2. **Mevcut veritabanını silin ve yeniden oluşturun:**
   ```bash
   # SQL Server Management Studio veya sqlcmd ile:
   DROP DATABASE CampuSupport;
   ```
   Sonra uygulamayı yeniden başlatın.

3. **Connection string'i kontrol edin:**
   - `(localdb)\MSSQLLocalDB` yerine farklı bir instance kullanıyor olabilirsiniz
   - Instance adını kontrol edin:
     ```bash
     sqllocaldb info
     ```

4. **Log dosyalarını kontrol edin:**
   - Konsol çıktısında hata mesajları görünecektir
   - Hata mesajlarını not edin

**"Cannot open database" hatası:**
- Veritabanı dosyası kilitli olabilir
- Uygulamayı kapatın ve tekrar başlatın
- SQL Server Management Studio'da açık bağlantıları kontrol edin

**"Login failed" hatası:**
- Windows Authentication kullanıldığından emin olun
- Connection string'de `Trusted_Connection=True` olduğundan emin olun

### 7. Test Kullanıcıları ile Giriş

Uygulama başarıyla çalıştıktan sonra:

- **Admin:** `admin@campus.edu` / `Admin123!`
- **Department:** `dept@campus.edu` / `Dept123!`
- **Support:** `support1@campus.edu` / `Support123!`
- **Student:** `student@campus.edu` / `Student123!`

## Sorun Giderme

### Veritabanı oluşturulmuyor
- Konsol çıktısını kontrol edin
- `appsettings.json` dosyasını kontrol edin
- SQL Server LocalDB'nin çalıştığından emin olun

### Seed data yüklenmiyor
- Konsol çıktısında hata mesajları görünecektir
- Veritabanı bağlantısını kontrol edin
- Uygulamayı yeniden başlatın

### Migration hatası
- Bu proje migration kullanmıyor, `EnsureCreatedAsync()` kullanıyor
- Eğer migration kullanmak istiyorsanız:
  ```bash
  dotnet ef migrations add InitialCreate
  dotnet ef database update
  ```

## İletişim

Sorun yaşıyorsanız, konsol çıktısındaki hata mesajlarını not edin ve proje yöneticisi ile paylaşın.

