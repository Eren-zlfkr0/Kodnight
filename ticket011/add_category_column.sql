-- Category sütununu Tickets tablosuna ekle
USE CampuSupport;
GO

-- Category sütunu yoksa ekle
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

