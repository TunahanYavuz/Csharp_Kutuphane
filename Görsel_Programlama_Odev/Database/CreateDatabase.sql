-- =============================================
-- Kütüphane Yönetim Sistemi Veritabaný
-- =============================================

-- Veritabanýný oluþtur
CREATE DATABASE kutuphane_db;
GO

USE kutuphane_db;
GO

-- =============================================
-- TABLOLAR
-- =============================================

-- Kullanýcý Türleri (UserType deðerleri için referans)
-- 0 = Student (Öðrenci)
-- 1 = Staff (Personel)
-- 2 = Admin (Yönetici)

-- Users Tablosu
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PhoneNumber NVARCHAR(20) NULL,
    Password NVARCHAR(100) NOT NULL,
    UserTypeId INT NOT NULL DEFAULT 0,
    CreatedDate DATETIME DEFAULT GETDATE()
);
GO

-- Students Tablosu (Sadece öðrenciler için)
CREATE TABLE Students (
    StudentId NVARCHAR(20) PRIMARY KEY,
    UserId INT NOT NULL UNIQUE,
    Department NVARCHAR(100) NULL,
    EnrollmentDate DATE NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserID) ON DELETE CASCADE
);
GO

-- Authors Tablosu
CREATE TABLE Authors (
    AuthorID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Biography NVARCHAR(MAX) NULL
);
GO

-- Categories Tablosu
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(255) NULL
);
GO

-- Books Tablosu
CREATE TABLE Books (
    BookID INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    AuthorID INT NOT NULL,
    CategoryID INT NULL,
    PublicationYear INT NULL,
    TotalStock INT NOT NULL DEFAULT 1,
    AvailableStock INT NOT NULL DEFAULT 1,
    ShelfLocation NVARCHAR(50) NULL,
    Summary NVARCHAR(MAX) NULL,
    ISBN NVARCHAR(20) NULL,
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (AuthorID) REFERENCES Authors(AuthorID),
    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);
GO

-- BorrowRequests Tablosu
CREATE TABLE BorrowRequests (
    BorrowID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    BookID INT NOT NULL,
    RequestDate DATETIME NOT NULL DEFAULT GETDATE(),
    ApprovalDate DATETIME NULL,
    DeliveryDate DATETIME NULL,
    DueDate DATETIME NULL,
    ReturnDate DATETIME NULL,
    Status INT NOT NULL DEFAULT 0,
    -- Status: 0=Pending, 1=Approved, 2=Delivered, 3=Returned, 4=Overdue
    FOREIGN KEY (UserID) REFERENCES Users(UserID),
    FOREIGN KEY (BookID) REFERENCES Books(BookID)
);
GO

-- =============================================
-- INDEXLER
-- =============================================

CREATE INDEX IX_Books_Title ON Books(Title);
CREATE INDEX IX_Books_AuthorID ON Books(AuthorID);
CREATE INDEX IX_Books_CategoryID ON Books(CategoryID);
CREATE INDEX IX_BorrowRequests_UserID ON BorrowRequests(UserID);
CREATE INDEX IX_BorrowRequests_BookID ON BorrowRequests(BookID);
CREATE INDEX IX_BorrowRequests_Status ON BorrowRequests(Status);
CREATE INDEX IX_Users_Email ON Users(Email);
GO

-- =============================================
-- ÖRNEK VERÝLER
-- =============================================

-- Kategoriler
INSERT INTO Categories (CategoryName, Description) VALUES
(N'Roman', N'Kurgu romanlar'),
(N'Bilim Kurgu', N'Bilim kurgu eserleri'),
(N'Tarih', N'Tarih kitaplarý'),
(N'Bilim', N'Bilimsel kitaplar'),
(N'Felsefe', N'Felsefe kitaplarý'),
(N'Psikoloji', N'Psikoloji kitaplarý'),
(N'Edebiyat', N'Türk ve Dünya Edebiyatý'),
(N'Çocuk', N'Çocuk kitaplarý'),
(N'Þiir', N'Þiir kitaplarý'),
(N'Biyografi', N'Biyografi ve otobiyografiler');
GO

-- Yazarlar
INSERT INTO Authors (FirstName, LastName, Biography) VALUES
(N'Orhan', N'Pamuk', N'Nobel ödüllü Türk yazar'),
(N'Sabahattin', N'Ali', N'Türk edebiyatýnýn önemli yazarlarýndan'),
(N'Fyodor', N'Dostoyevski', N'Rus edebiyatýnýn büyük yazarý'),
(N'Franz', N'Kafka', N'Alman dilli Çek yazar'),
(N'Albert', N'Camus', N'Fransýz yazar ve filozof'),
(N'Elif', N'Þafak', N'Türk-Ýngiliz yazar'),
(N'Ahmet', N'Ümit', N'Türk polisiye yazarý'),
(N'Ýlber', N'Ortaylý', N'Türk tarihçi'),
(N'Stephen', N'Hawking', N'Ýngiliz fizikçi'),
(N'Yuval Noah', N'Harari', N'Ýsrailli tarihçi ve yazar');
GO

-- Kitaplar
INSERT INTO Books (Title, AuthorID, CategoryID, PublicationYear, TotalStock, AvailableStock, ShelfLocation, Summary, ISBN) VALUES
(N'Kar', 1, 1, 2002, 5, 5, N'A-101', N'Kars þehrinde geçen politik bir roman', N'978-9750802942'),
(N'Kürk Mantolu Madonna', 2, 7, 1943, 3, 3, N'A-102', N'Sabahattin Ali''nin ölümsüz eseri', N'978-9750719387'),
(N'Suç ve Ceza', 3, 1, 1866, 4, 4, N'B-201', N'Dostoyevski''nin baþyapýtý', N'978-9750726422'),
(N'Dönüþüm', 4, 1, 1915, 6, 6, N'B-202', N'Kafka''nýn ünlü novellasý', N'978-9750734656'),
(N'Yabancý', 5, 1, 1942, 4, 4, N'B-203', N'Camus''nün absürd felsefesini yansýtan roman', N'978-9750719684'),
(N'Baba ve Piç', 6, 1, 2006, 3, 3, N'C-101', N'Ýstanbul''da geçen çok katmanlý bir hikaye', N'978-9750823497'),
(N'Beyoðlu Rapsodisi', 7, 1, 2003, 5, 5, N'C-102', N'Ahmet Ümit''in polisiye romaný', N'978-9752106543'),
(N'Osmanlý''yý Yeniden Keþfetmek', 8, 3, 2006, 2, 2, N'D-101', N'Osmanlý tarihi üzerine inceleme', N'978-9752892345'),
(N'Zamanýn Kýsa Tarihi', 9, 4, 1988, 3, 3, N'D-201', N'Evren ve zaman üzerine popüler bilim kitabý', N'978-9750406782'),
(N'Sapiens', 10, 3, 2011, 4, 4, N'D-202', N'Ýnsan türünün tarihi', N'978-9752123456'),
(N'Homo Deus', 10, 3, 2015, 3, 3, N'D-203', N'Ýnsanlýðýn geleceði üzerine', N'978-9752123789'),
(N'Ýstanbul: Hatýralar ve Þehir', 1, 7, 2003, 2, 2, N'A-103', N'Orhan Pamuk''un Ýstanbul anýlarý', N'978-9750802959'),
(N'Aþk', 6, 1, 2009, 4, 4, N'C-103', N'Elif Þafak''ýn aþk romaný', N'978-9750823503'),
(N'Yeraltýndan Notlar', 3, 1, 1864, 3, 3, N'B-204', N'Dostoyevski''nin psikolojik eseri', N'978-9750726439'),
(N'Dava', 4, 1, 1925, 2, 2, N'B-205', N'Kafka''nýn bürokratik absürdlük romaný', N'978-9750734663');
GO

-- =============================================
-- KULLANICILAR (Test için)
-- =============================================

-- Admin kullanýcý (þifre: admin123)
INSERT INTO Users (FirstName, LastName, Email, PhoneNumber, Password, UserTypeId) VALUES
(N'Admin', N'Yönetici', N'admin@kutuphane.com', N'05001112233', N'admin123', 2);

-- Personel kullanýcý (þifre: staff123)
INSERT INTO Users (FirstName, LastName, Email, PhoneNumber, Password, UserTypeId) VALUES
(N'Mehmet', N'Personel', N'personel@kutuphane.com', N'05002223344', N'staff123', 1);

-- Öðrenci kullanýcýlar (þifre: student123)
INSERT INTO Users (FirstName, LastName, Email, PhoneNumber, Password, UserTypeId) VALUES
(N'Ahmet', N'Yýlmaz', N'ahmet@ogrenci.edu.tr', N'05003334455', N'student123', 0);

INSERT INTO Users (FirstName, LastName, Email, PhoneNumber, Password, UserTypeId) VALUES
(N'Ayþe', N'Demir', N'ayse@ogrenci.edu.tr', N'05004445566', N'student123', 0);

INSERT INTO Users (FirstName, LastName, Email, PhoneNumber, Password, UserTypeId) VALUES
(N'Fatma', N'Kaya', N'fatma@ogrenci.edu.tr', N'05005556677', N'student123', 0);
GO

-- Öðrenci numaralarý (Students tablosu)
INSERT INTO Students (StudentId, UserId, Department, EnrollmentDate) VALUES
(N'2021001', 3, N'Bilgisayar Mühendisliði', '2021-09-01');

INSERT INTO Students (StudentId, UserId, Department, EnrollmentDate) VALUES
(N'2021002', 4, N'Elektrik-Elektronik Mühendisliði', '2021-09-01');

INSERT INTO Students (StudentId, UserId, Department, EnrollmentDate) VALUES
(N'2022001', 5, N'Yazýlým Mühendisliði', '2022-09-01');
GO

-- =============================================
-- ÖRNEK ÖDÜNÇ TALEPLERÝ
-- =============================================

-- Beklemede olan talep
INSERT INTO BorrowRequests (UserID, BookID, RequestDate, Status) VALUES
(3, 1, DATEADD(day, -2, GETDATE()), 0);

-- Onaylanmýþ talep
INSERT INTO BorrowRequests (UserID, BookID, RequestDate, ApprovalDate, Status) VALUES
(3, 2, DATEADD(day, -5, GETDATE()), DATEADD(day, -4, GETDATE()), 1);

-- Teslim edilmiþ (aktif ödünç)
INSERT INTO BorrowRequests (UserID, BookID, RequestDate, ApprovalDate, DeliveryDate, DueDate, Status) VALUES
(4, 3, DATEADD(day, -10, GETDATE()), DATEADD(day, -9, GETDATE()), DATEADD(day, -8, GETDATE()), DATEADD(day, 6, GETDATE()), 2);

-- Ýade edilmiþ
INSERT INTO BorrowRequests (UserID, BookID, RequestDate, ApprovalDate, DeliveryDate, DueDate, ReturnDate, Status) VALUES
(4, 5, DATEADD(day, -30, GETDATE()), DATEADD(day, -29, GETDATE()), DATEADD(day, -28, GETDATE()), DATEADD(day, -14, GETDATE()), DATEADD(day, -15, GETDATE()), 3);

-- Gecikmiþ
INSERT INTO BorrowRequests (UserID, BookID, RequestDate, ApprovalDate, DeliveryDate, DueDate, Status) VALUES
(5, 6, DATEADD(day, -25, GETDATE()), DATEADD(day, -24, GETDATE()), DATEADD(day, -23, GETDATE()), DATEADD(day, -9, GETDATE()), 2);
GO

-- Stok güncelleme (ödünç verilen kitaplar için)
UPDATE Books SET AvailableStock = AvailableStock - 1 WHERE BookID IN (1, 2, 3, 6);
GO

-- =============================================
-- SQL SERVER LOGÝN OLUÞTURMA
-- =============================================

-- SQL Server Authentication modunda login oluþtur
-- (Mixed Mode Authentication aktif olmalý)

USE master;
GO

-- Login oluþtur
IF NOT EXISTS (SELECT * FROM sys.server_principals WHERE name = 'kutuphane')
BEGIN
    CREATE LOGIN kutuphane WITH PASSWORD = 'kutuphane123';
END
GO

-- Veritabanýna kullanýcý ekle
USE kutuphane_db;
GO

IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'kutuphane')
BEGIN
    CREATE USER kutuphane FOR LOGIN kutuphane;
END
GO

-- Yetkileri ver
ALTER ROLE db_owner ADD MEMBER kutuphane;
GO

-- =============================================
-- KONTROL SORGULARI
-- =============================================

PRINT '=== Veritabaný Baþarýyla Oluþturuldu ===';
PRINT '';

SELECT 'Kategoriler' AS Tablo, COUNT(*) AS Kayit FROM Categories
UNION ALL
SELECT 'Yazarlar', COUNT(*) FROM Authors
UNION ALL
SELECT 'Kitaplar', COUNT(*) FROM Books
UNION ALL
SELECT 'Kullanýcýlar', COUNT(*) FROM Users
UNION ALL
SELECT 'Öðrenciler', COUNT(*) FROM Students
UNION ALL
SELECT 'Ödünç Talepleri', COUNT(*) FROM BorrowRequests;

PRINT '';
PRINT '=== Test Kullanýcýlarý ===';
PRINT 'Admin: admin@kutuphane.com / admin123';
PRINT 'Personel: personel@kutuphane.com / staff123';
PRINT 'Öðrenci 1: ahmet@ogrenci.edu.tr / student123';
PRINT 'Öðrenci 2: ayse@ogrenci.edu.tr / student123';
PRINT 'Öðrenci 3: fatma@ogrenci.edu.tr / student123';
GO
