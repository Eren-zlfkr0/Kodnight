# Category Sütunu Ekleme - Hızlı Çözüm

## Sorun
`Invalid column name 'Category'` hatası alıyorsunuz.

## Otomatik Çözüm (Önerilen)
Uygulamayı çalıştırdığınızda `SeedData.cs` otomatik olarak Category sütununu kontrol edip yoksa ekleyecektir.

```bash
dotnet run
```

## Manuel SQL Çözümü
Eğer otomatik çözüm çalışmazsa, SQL Server Management Studio veya sqlcmd ile şu komutu çalıştırın:

```sql
USE CampuSupport;
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Tickets]') AND name = 'Category')
BEGIN
    ALTER TABLE Tickets ADD Category NVARCHAR(50) NULL;
    PRINT 'Category sütunu başarıyla eklendi.';
END
ELSE
BEGIN
    PRINT 'Category sütunu zaten mevcut.';
END
GO
```

## PowerShell ile SQL Komutu Çalıştırma
```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -d CampuSupport -Q "IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Tickets]') AND name = 'Category') BEGIN ALTER TABLE Tickets ADD Category NVARCHAR(50) NULL; END"
```

## Kontrol
Sütunun eklendiğini kontrol etmek için:
```sql
SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Tickets' AND COLUMN_NAME = 'Category';
```

