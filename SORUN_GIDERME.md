# Veritabanı Sorun Giderme Rehberi

Başka bir bilgisayarda projeyi clone'ladıktan sonra veritabanı hataları alıyorsanız, bu rehberi takip edin.

## Yaygın Hatalar ve Çözümleri

### 1. "Cannot open database" veya "Database does not exist" Hatası

**Neden:**
- Veritabanı henüz oluşturulmamış
- SQL Server LocalDB çalışmıyor
- Connection string yanlış

**Çözüm:**

1. **SQL Server LocalDB'nin çalıştığından emin olun:**
   ```powershell
   sqllocaldb info MSSQLLocalDB
   sqllocaldb start MSSQLLocalDB
   ```

2. **Uygulamayı çalıştırın:**
   ```bash
   dotnet run
   ```
   İlk çalıştırmada veritabanı otomatik oluşturulur.

3. **Eğer hala hata alıyorsanız, veritabanını manuel oluşturun:**
   ```sql
   -- SQL Server Management Studio veya sqlcmd ile:
   CREATE DATABASE CampuSupport;
   ```

### 2. "A network-related or instance-specific error occurred" Hatası

**Neden:**
- SQL Server LocalDB kurulu değil
- LocalDB instance çalışmıyor
- Connection string'deki instance adı yanlış

**Çözüm:**

1. **LocalDB'nin kurulu olduğunu kontrol edin:**
   ```powershell
   sqllocaldb info
   ```
   Eğer boş liste dönerse, LocalDB kurulu değildir.

2. **LocalDB'yi kurun:**
   - Visual Studio Installer'ı açın
   - "Modify" → "Individual components"
   - "SQL Server Express LocalDB" seçin
   - "Modify" butonuna tıklayın

3. **LocalDB instance'ını başlatın:**
   ```powershell
   sqllocaldb start MSSQLLocalDB
   ```

4. **Instance adını kontrol edin:**
   ```powershell
   sqllocaldb info
   ```
   Eğer farklı bir instance adı görüyorsanız, `appsettings.json`'daki connection string'i güncelleyin.

### 3. "Login failed for user" Hatası

**Neden:**
- Windows Authentication sorunu
- Kullanıcı izinleri yetersiz

**Çözüm:**

1. **Connection string'i kontrol edin:**
   ```json
   "Trusted_Connection=True"  // Windows Authentication kullanılıyor
   ```

2. **SQL Server'da Windows Authentication'ın aktif olduğundan emin olun**

3. **Alternatif olarak SQL Authentication kullanın:**
   ```json
   "Server=(localdb)\\MSSQLLocalDB;Database=CampuSupport;User Id=sa;Password=YourPassword;"
   ```

### 4. "The database 'CampuSupport' already exists" Hatası

**Neden:**
- Veritabanı zaten var ama yapısı uyumsuz
- Eski bir veritabanı kalmış

**Çözüm:**

1. **Veritabanını silin:**
   ```sql
   DROP DATABASE CampuSupport;
   ```

2. **Uygulamayı yeniden başlatın** (otomatik oluşturulacak)

### 5. Seed Data Hataları

**Neden:**
- Roller oluşturulamıyor
- Kullanıcılar oluşturulamıyor
- Departmanlar oluşturulamıyor

**Çözüm:**

1. **Konsol çıktısını kontrol edin** - hata mesajları görünecek

2. **Veritabanını temizleyip yeniden oluşturun:**
   ```sql
   DROP DATABASE CampuSupport;
   ```
   Sonra uygulamayı yeniden başlatın.

3. **Manuel olarak seed data ekleyin** (gerekirse)

### 6. "MultipleActiveResultSets" Hatası

**Neden:**
- Connection string'de MultipleActiveResultSets eksik

**Çözüm:**

`appsettings.json` dosyasında connection string'in şu şekilde olduğundan emin olun:
```json
"Server=(localdb)\\MSSQLLocalDB;Database=CampuSupport;Trusted_Connection=True;MultipleActiveResultSets=true"
```

## Adım Adım Sorun Giderme

### Adım 1: SQL Server LocalDB Kontrolü

```powershell
# LocalDB instance'larını listele
sqllocaldb info

# MSSQLLocalDB'yi başlat
sqllocaldb start MSSQLLocalDB

# Durumunu kontrol et
sqllocaldb info MSSQLLocalDB
```

### Adım 2: Connection String Kontrolü

`appsettings.json` dosyasını açın ve connection string'i kontrol edin:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=CampuSupport;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

**Önemli:** Backslash'ler (`\\`) çift olmalıdır!

### Adım 3: Veritabanını Temizleme (Gerekirse)

```sql
-- SQL Server Management Studio veya sqlcmd ile:
USE master;
GO
ALTER DATABASE CampuSupport SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO
DROP DATABASE CampuSupport;
GO
```

### Adım 4: Uygulamayı Çalıştırma

```bash
cd ticket011
dotnet restore
dotnet run
```

Konsol çıktısını dikkatlice okuyun. Hata mesajları görünecektir.

### Adım 5: Log Dosyalarını Kontrol Etme

Konsol çıktısında şu mesajları arayın:
- ✅ "Veritabanı başarıyla oluşturuldu"
- ✅ "Rol oluşturuldu: ..."
- ✅ "Departmanlar başarıyla oluşturuldu"
- ❌ "Veritabanı oluşturulurken hata oluştu: ..."

## Alternatif Çözüm: Migration Kullanma

Eğer `EnsureCreatedAsync()` sorun çıkarıyorsa, Migration kullanabilirsiniz:

```bash
# Migration oluştur
dotnet ef migrations add InitialCreate

# Veritabanını oluştur
dotnet ef database update
```

**Not:** Bu durumda `SeedData.cs`'deki `EnsureCreatedAsync()` satırını kaldırmanız gerekebilir.

## Hata Mesajlarını Paylaşma

Eğer hala sorun yaşıyorsanız, lütfen şu bilgileri paylaşın:

1. **Tam hata mesajı** (konsol çıktısından)
2. **SQL Server LocalDB versiyonu:**
   ```powershell
   sqllocaldb info MSSQLLocalDB
   ```
3. **.NET versiyonu:**
   ```bash
   dotnet --version
   ```
4. **İşletim sistemi:** Windows 10/11, versiyon

## Hızlı Çözüm (Tüm Veritabanını Sıfırlama)

Eğer hiçbir şey işe yaramıyorsa:

```powershell
# 1. LocalDB'yi durdur
sqllocaldb stop MSSQLLocalDB

# 2. Instance'ı sil (dikkatli olun!)
sqllocaldb delete MSSQLLocalDB

# 3. Yeni instance oluştur
sqllocaldb create MSSQLLocalDB

# 4. Başlat
sqllocaldb start MSSQLLocalDB

# 5. Uygulamayı çalıştır
cd ticket011
dotnet run
```

Bu işlem tüm LocalDB veritabanlarını silecektir, dikkatli olun!

