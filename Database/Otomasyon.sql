USE master;
GO

IF DB_ID(N'otomasyon') IS NULL
BEGIN
    CREATE DATABASE otomasyon COLLATE Turkish_CI_AS;
END
GO

USE otomasyon;
GO

CREATE TABLE Kategoriler
(
    KategoriID   INT IDENTITY(1,1) PRIMARY KEY,
    KategoriAdi  NVARCHAR(60) NOT NULL UNIQUE,
    Aciklama     NVARCHAR(200) NULL
);
GO

CREATE TABLE Markalar
(
    MarkaID   INT IDENTITY(1,1) PRIMARY KEY,
    MarkaAdi  NVARCHAR(60) NOT NULL UNIQUE,
    Ulke      NVARCHAR(40) NULL
);
GO

CREATE TABLE Sehirler
(
    SehirID    INT IDENTITY(1,1) PRIMARY KEY,
    PlakaKodu  CHAR(2) NOT NULL UNIQUE,
    SehirAdi   NVARCHAR(40) NOT NULL UNIQUE
);
GO

CREATE TABLE Urunler
(
    UrunID       INT IDENTITY(1,1) PRIMARY KEY,
    KategoriID   INT NOT NULL,
    MarkaID      INT NOT NULL,
    UrunAdi      NVARCHAR(100) NOT NULL,
    Barkod       VARCHAR(20) NOT NULL UNIQUE,
    AlisFiyati   DECIMAL(10,2) NOT NULL DEFAULT 0,
    SatisFiyati  DECIMAL(10,2) NOT NULL DEFAULT 0,
    StokAdedi    INT NOT NULL DEFAULT 100,
    KritikStok   INT NOT NULL DEFAULT 10,
    CONSTRAINT FK_Urun_Kategori FOREIGN KEY (KategoriID) REFERENCES Kategoriler(KategoriID),
    CONSTRAINT FK_Urun_Marka FOREIGN KEY (MarkaID) REFERENCES Markalar(MarkaID),
    CONSTRAINT CK_Urun_Fiyat CHECK (AlisFiyati >= 0 AND SatisFiyati >= AlisFiyati),
    CONSTRAINT CK_Urun_Stok CHECK (StokAdedi >= 0),
    CONSTRAINT CK_Urun_Kritik CHECK (KritikStok >= 0)
);
GO

CREATE TABLE Musteriler
(
    MusteriID    INT IDENTITY(1,1) PRIMARY KEY,
    Ad           NVARCHAR(40) NOT NULL,
    Soyad        NVARCHAR(40) NOT NULL,
    Telefon      VARCHAR(15) NOT NULL UNIQUE,
    EPosta       NVARCHAR(100) NULL,
    CinsiyetID   INT NOT NULL,
    SehirID      INT NOT NULL,
    KayitTarihi  DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    CONSTRAINT CK_Musteri_Cinsiyet CHECK (CinsiyetID IN (1, 2)),
    CONSTRAINT FK_Musteri_Sehir FOREIGN KEY (SehirID) REFERENCES Sehirler(SehirID)
);
GO

CREATE TABLE Calisanlar
(
    CalisanID         INT IDENTITY(1,1) PRIMARY KEY,
    AdSoyad           NVARCHAR(80) NOT NULL,
    Gorev             NVARCHAR(40) NOT NULL,
    Maas              DECIMAL(10,2) NOT NULL CHECK (Maas >= 0),
    IseBaslamaTarihi  DATE NOT NULL
);
GO

CREATE TABLE Satislar
(
    SatisID       INT IDENTITY(1,1) PRIMARY KEY,
    MusteriID     INT NOT NULL,
    CalisanID     INT NOT NULL,
    SatisTarihi   DATETIME NOT NULL DEFAULT GETDATE(),
    OdemeTuru     NVARCHAR(20) NOT NULL CHECK (OdemeTuru IN (N'Nakit', N'Kredi Kartı', N'Havale')),
    ToplamTutar   DECIMAL(12,2) NOT NULL DEFAULT 0,
    CONSTRAINT FK_Satis_Musteri FOREIGN KEY (MusteriID) REFERENCES Musteriler(MusteriID),
    CONSTRAINT FK_Satis_Calisan FOREIGN KEY (CalisanID) REFERENCES Calisanlar(CalisanID),
    CONSTRAINT CK_Satis_Tutar CHECK (ToplamTutar >= 0)
);
GO

CREATE TABLE SatisDetaylari
(
    SatisDetayID  INT IDENTITY(1,1) PRIMARY KEY,
    SatisID       INT NOT NULL,
    UrunID        INT NOT NULL,
    Adet          INT NOT NULL CHECK (Adet > 0),
    BirimFiyat    DECIMAL(10,2) NOT NULL CHECK (BirimFiyat >= 0),
    CONSTRAINT FK_Detay_Satis FOREIGN KEY (SatisID) REFERENCES Satislar(SatisID),
    CONSTRAINT FK_Detay_Urun FOREIGN KEY (UrunID) REFERENCES Urunler(UrunID)
);
GO

CREATE NONCLUSTERED INDEX IX_Urunler_KategoriID ON Urunler(KategoriID);
GO
CREATE NONCLUSTERED INDEX IX_Urunler_MarkaID ON Urunler(MarkaID);
GO
CREATE NONCLUSTERED INDEX IX_Musteriler_SehirID ON Musteriler(SehirID);
GO
CREATE NONCLUSTERED INDEX IX_Satislar_MusteriID ON Satislar(MusteriID);
GO
CREATE NONCLUSTERED INDEX IX_Satislar_CalisanID ON Satislar(CalisanID);
GO
CREATE NONCLUSTERED INDEX IX_Satislar_SatisTarihi ON Satislar(SatisTarihi);
GO
CREATE NONCLUSTERED INDEX IX_SatisDetaylari_SatisID ON SatisDetaylari(SatisID);
GO
CREATE NONCLUSTERED INDEX IX_SatisDetaylari_UrunID ON SatisDetaylari(UrunID);
GO

CREATE TRIGGER TR_SatisDetay_StokTutar
ON SatisDetaylari
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE u
    SET u.StokAdedi = u.StokAdedi + x.Adet
    FROM Urunler u
    INNER JOIN (SELECT UrunID, SUM(Adet) AS Adet FROM deleted GROUP BY UrunID) x
        ON x.UrunID = u.UrunID;

    IF EXISTS (
        SELECT 1
        FROM (SELECT UrunID, SUM(Adet) AS Adet FROM inserted GROUP BY UrunID) x
        INNER JOIN Urunler u ON u.UrunID = x.UrunID
        WHERE x.Adet > u.StokAdedi
    )
    BEGIN
        RAISERROR(N'Yetersiz stok! İşlem geri alındı.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    UPDATE u
    SET u.StokAdedi = u.StokAdedi - x.Adet
    FROM Urunler u
    INNER JOIN (SELECT UrunID, SUM(Adet) AS Adet FROM inserted GROUP BY UrunID) x
        ON x.UrunID = u.UrunID;

    UPDATE s
    SET s.ToplamTutar = ISNULL((
        SELECT SUM(d.Adet * d.BirimFiyat)
        FROM SatisDetaylari d
        WHERE d.SatisID = s.SatisID
    ), 0)
    FROM Satislar s
    WHERE s.SatisID IN (SELECT SatisID FROM inserted)
       OR s.SatisID IN (SELECT SatisID FROM deleted);
END
GO

CREATE TRIGGER TR_Urun_Sil_Detay
ON Urunler
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM SatisDetaylari
    WHERE UrunID IN (SELECT UrunID FROM deleted);

    DELETE FROM Urunler
    WHERE UrunID IN (SELECT UrunID FROM deleted);
END
GO

CREATE VIEW vw_UrunListesi
AS
SELECT u.UrunID, u.Barkod, u.UrunAdi, k.KategoriAdi, m.MarkaAdi,
       u.AlisFiyati, u.SatisFiyati, u.StokAdedi, u.KritikStok,
       CASE WHEN u.StokAdedi <= u.KritikStok THEN N'Kritik' ELSE N'Yeterli' END AS StokDurumu
FROM Urunler u
INNER JOIN Kategoriler k ON k.KategoriID = u.KategoriID
INNER JOIN Markalar m ON m.MarkaID = u.MarkaID;
GO

CREATE VIEW vw_SatisRaporu
AS
SELECT s.SatisID, s.SatisTarihi,
       m.Ad + N' ' + m.Soyad AS Musteri,
       c.AdSoyad AS Calisan,
       s.OdemeTuru, s.ToplamTutar
FROM Satislar s
INNER JOIN Musteriler m ON m.MusteriID = s.MusteriID
INNER JOIN Calisanlar c ON c.CalisanID = s.CalisanID;
GO

CREATE VIEW vw_SatisDetayRaporu
AS
SELECT d.SatisDetayID, d.SatisID, u.UrunAdi, k.KategoriAdi, m.MarkaAdi,
       d.Adet, d.BirimFiyat, CAST(d.Adet * d.BirimFiyat AS DECIMAL(12,2)) AS Tutar
FROM SatisDetaylari d
INNER JOIN Urunler u ON u.UrunID = d.UrunID
INNER JOIN Kategoriler k ON k.KategoriID = u.KategoriID
INNER JOIN Markalar m ON m.MarkaID = u.MarkaID;
GO

CREATE VIEW vw_EnPahaliUrunler
AS
SELECT TOP 10 u.UrunID, u.UrunAdi, k.KategoriAdi, m.MarkaAdi, u.SatisFiyati
FROM Urunler u
INNER JOIN Kategoriler k ON k.KategoriID = u.KategoriID
INNER JOIN Markalar m ON m.MarkaID = u.MarkaID
ORDER BY u.SatisFiyati DESC;
GO

CREATE VIEW vw_EnCokAlisverisYapanMusteriler
AS
SELECT TOP 10 m.MusteriID, m.Ad + N' ' + m.Soyad AS Musteri, sh.SehirAdi,
       COUNT(s.SatisID) AS SatisSayisi, SUM(s.ToplamTutar) AS ToplamTutar
FROM Musteriler m
INNER JOIN Sehirler sh ON sh.SehirID = m.SehirID
INNER JOIN Satislar s ON s.MusteriID = m.MusteriID
GROUP BY m.MusteriID, m.Ad, m.Soyad, sh.SehirAdi
ORDER BY SUM(s.ToplamTutar) DESC;
GO

CREATE VIEW vw_KategoriSatisOzet
AS
SELECT k.KategoriAdi,
       SUM(d.Adet) AS SatilanAdet,
       CAST(SUM(d.Adet * d.BirimFiyat) AS DECIMAL(12,2)) AS ToplamTutar
FROM SatisDetaylari d
INNER JOIN Urunler u ON u.UrunID = d.UrunID
INNER JOIN Kategoriler k ON k.KategoriID = u.KategoriID
GROUP BY k.KategoriAdi;
GO

CREATE VIEW vw_KritikStok
AS
SELECT u.UrunID, u.UrunAdi, k.KategoriAdi, m.MarkaAdi, u.StokAdedi, u.KritikStok
FROM Urunler u
INNER JOIN Kategoriler k ON k.KategoriID = u.KategoriID
INNER JOIN Markalar m ON m.MarkaID = u.MarkaID
WHERE u.StokAdedi <= u.KritikStok;
GO

CREATE VIEW vw_AylikSatisOzet
AS
SELECT YEAR(s.SatisTarihi) AS Yil,
       MONTH(s.SatisTarihi) AS Ay,
       COUNT(s.SatisID) AS SatisSayisi,
       SUM(s.ToplamTutar) AS ToplamTutar
FROM Satislar s
GROUP BY YEAR(s.SatisTarihi), MONTH(s.SatisTarihi);
GO

CREATE VIEW vw_EnCokSatanUrunler
AS
SELECT TOP 10 u.UrunID, u.UrunAdi, k.KategoriAdi,
       SUM(d.Adet) AS SatilanAdet,
       CAST(SUM(d.Adet * d.BirimFiyat) AS DECIMAL(12,2)) AS ToplamTutar
FROM SatisDetaylari d
INNER JOIN Urunler u ON u.UrunID = d.UrunID
INNER JOIN Kategoriler k ON k.KategoriID = u.KategoriID
GROUP BY u.UrunID, u.UrunAdi, k.KategoriAdi
ORDER BY SUM(d.Adet) DESC;
GO

INSERT INTO Kategoriler (KategoriAdi, Aciklama) VALUES
(N'Cilt Bakımı', N'Yüz temizleme ve nemlendirme ürünleri'),
(N'Makyaj', N'Ruj, maskara, fondöten ve göz makyajı'),
(N'Saç Bakımı', N'Şampuan, saç kremi ve şekillendiriciler'),
(N'Parfüm', N'Kadın ve erkek parfümleri'),
(N'Kişisel Bakım', N'Duş jeli, deodorant, sabun'),
(N'Anne & Bebek', N'Bebek bakım ürünleri'),
(N'Güneş Ürünleri', N'Güneş kremi ve bronzlaştırıcılar'),
(N'Ağız ve Diş Bakımı', N'Diş macunu ve ağız bakım suları');
GO

INSERT INTO Markalar (MarkaAdi, Ulke) VALUES
(N'Flormar', N'Türkiye'),
(N'Golden Rose', N'Türkiye'),
(N'Note', N'Türkiye'),
(N'Nivea', N'Almanya'),
(N'Garnier', N'Fransa'),
(N'L''Oréal Paris', N'Fransa'),
(N'Elidor', N'Türkiye'),
(N'Duru', N'Türkiye'),
(N'Bioderma', N'Fransa'),
(N'Colgate', N'ABD');
GO

INSERT INTO Sehirler (PlakaKodu, SehirAdi) VALUES
('01', N'Adana'), ('02', N'Adıyaman'), ('03', N'Afyonkarahisar'), ('04', N'Ağrı'),
('05', N'Amasya'), ('06', N'Ankara'), ('07', N'Antalya'), ('08', N'Artvin'),
('09', N'Aydın'), ('10', N'Balıkesir'), ('11', N'Bilecik'), ('12', N'Bingöl'),
('13', N'Bitlis'), ('14', N'Bolu'), ('15', N'Burdur'), ('16', N'Bursa'),
('17', N'Çanakkale'), ('18', N'Çankırı'), ('19', N'Çorum'), ('20', N'Denizli'),
('21', N'Diyarbakır'), ('22', N'Edirne'), ('23', N'Elazığ'), ('24', N'Erzincan'),
('25', N'Erzurum'), ('26', N'Eskişehir'), ('27', N'Gaziantep'), ('28', N'Giresun'),
('29', N'Gümüşhane'), ('30', N'Hakkari'), ('31', N'Hatay'), ('32', N'Isparta'),
('33', N'Mersin'), ('34', N'İstanbul'), ('35', N'İzmir'), ('36', N'Kars'),
('37', N'Kastamonu'), ('38', N'Kayseri'), ('39', N'Kırklareli'), ('40', N'Kırşehir'),
('41', N'Kocaeli'), ('42', N'Konya'), ('43', N'Kütahya'), ('44', N'Malatya'),
('45', N'Manisa'), ('46', N'Kahramanmaraş'), ('47', N'Mardin'), ('48', N'Muğla'),
('49', N'Muş'), ('50', N'Nevşehir'), ('51', N'Niğde'), ('52', N'Ordu'),
('53', N'Rize'), ('54', N'Sakarya'), ('55', N'Samsun'), ('56', N'Siirt'),
('57', N'Sinop'), ('58', N'Sivas'), ('59', N'Tekirdağ'), ('60', N'Tokat'),
('61', N'Trabzon'), ('62', N'Tunceli'), ('63', N'Şanlıurfa'), ('64', N'Uşak'),
('65', N'Van'), ('66', N'Yozgat'), ('67', N'Zonguldak'), ('68', N'Aksaray'),
('69', N'Bayburt'), ('70', N'Karaman'), ('71', N'Kırıkkale'), ('72', N'Batman'),
('73', N'Şırnak'), ('74', N'Bartın'), ('75', N'Ardahan'), ('76', N'Iğdır'),
('77', N'Yalova'), ('78', N'Karabük'), ('79', N'Kilis'), ('80', N'Osmaniye'),
('81', N'Düzce');
GO

INSERT INTO Urunler (KategoriID, MarkaID, UrunAdi, Barkod, AlisFiyati, SatisFiyati, StokAdedi, KritikStok) VALUES
(1, 9, N'Bioderma Sensibio H2O 250 ml', '8691234500001', 230.00, 349.90, 40, 10),
(1, 4, N'Nivea Creme 150 ml', '8691234500002', 120.00, 184.90, 75, 15),
(1, 5, N'Garnier Micellar Temizleme Suyu 400 ml', '8691234500003', 145.00, 219.90, 30, 10),
(2, 1, N'Flormar Mat Ruj', '8691234500004', 65.00, 109.90, 120, 20),
(2, 2, N'Golden Rose Volume Maskara', '8691234500005', 95.00, 159.00, 60, 15),
(2, 3, N'Note Göz Kalemi', '8691234500006', 25.00, 49.90, 150, 25),
(3, 6, N'L''Oréal Elseve Şampuan 370 ml', '8691234500007', 70.00, 109.90, 90, 15),
(3, 7, N'Elidor Saç Kremi 340 ml', '8691234500008', 75.00, 119.90, 65, 15),
(3, 8, N'Duru Saç Spreyi 400 ml', '8691234500009', 40.00, 69.90, 80, 15),
(4, 6, N'L''Oréal L''Interdit EDT 50 ml', '8691234500010', 650.00, 1099.00, 8, 5),
(5, 4, N'Nivea Roll-On 50 ml', '8691234500011', 40.00, 64.90, 110, 20),
(5, 4, N'Nivea Duş Jeli 250 ml', '8691234500012', 45.00, 74.90, 95, 20),
(5, 8, N'Duru Sabun 4 x 90 g', '8691234500013', 30.00, 54.90, 130, 25),
(6, 4, N'Nivea Baby Şampuan 200 ml', '8691234500014', 85.00, 139.90, 50, 10),
(7, 4, N'Nivea Sun Koruyucu Krem SPF 50', '8691234500015', 180.00, 289.90, 35, 10),
(7, 5, N'Garnier Ambre Bronzlaştırıcı Süt', '8691234500016', 100.00, 169.90, 22, 8),
(8, 10, N'Colgate Optic White Diş Macunu 75 ml', '8691234500017', 35.00, 59.90, 140, 25),
(8, 10, N'Colgate Plax Ağız Bakım Suyu 500 ml', '8691234500018', 80.00, 129.90, 5, 10),
(1, 9, N'Bioderma Atoderm Nemlendirici Krem 200 ml', '8691234500019', 190.00, 289.90, 28, 8),
(1, 4, N'Nivea Yüz Temizleme Jeli 150 ml', '8691234500020', 85.00, 134.90, 55, 12),
(2, 1, N'Flormar Fondöten 30 ml', '8691234500021', 110.00, 179.90, 45, 10),
(2, 2, N'Golden Rose Likit Eyeliner', '8691234500022', 55.00, 94.90, 70, 15),
(2, 3, N'Note Mat Ruj', '8691234500023', 58.00, 99.90, 4, 12),
(3, 6, N'L''Oréal Elseve Saç Maskesi 300 ml', '8691234500024', 120.00, 189.90, 36, 10),
(4, 6, N'L''Oréal L''Interdit EDP 90 ml', '8691234500025', 820.00, 1349.00, 6, 4),
(5, 4, N'Nivea Deodorant Sprey 150 ml', '8691234500026', 48.00, 79.90, 100, 20),
(5, 8, N'Duru Duş Jeli 450 ml', '8691234500027', 52.00, 84.90, 85, 18),
(6, 4, N'Nivea Baby Pişik Kremi 100 ml', '8691234500028', 62.00, 99.90, 40, 10),
(7, 4, N'Nivea Sun Yüz Güneş Kremi SPF 30', '8691234500029', 150.00, 239.90, 24, 8),
(8, 10, N'Colgate Total 12 Diş Macunu 75 ml', '8691234500030', 42.00, 69.90, 115, 20);
GO

INSERT INTO Musteriler (Ad, Soyad, Telefon, EPosta, CinsiyetID, SehirID, KayitTarihi) VALUES
(N'Ayşe', N'Yılmaz', '05321112233', N'ayse.yilmaz@mail.com', 1, 34, '2025-03-12'),
(N'Mehmet', N'Demir', '05324445566', N'mehmet.demir@mail.com', 2, 6, '2025-04-05'),
(N'Zeynep', N'Kaya', '05357778899', N'zeynep.kaya@mail.com', 1, 35, '2025-05-21'),
(N'Elif', N'Şahin', '05412223344', N'elif.sahin@mail.com', 1, 16, '2025-06-14'),
(N'Burak', N'Çelik', '05445556677', N'burak.celik@mail.com', 2, 34, '2025-07-02'),
(N'Merve', N'Aydın', '05556667788', N'merve.aydin@mail.com', 1, 6, '2025-08-19'),
(N'Can', N'Öztürk', '05568889900', N'can.ozturk@mail.com', 2, 35, '2025-09-08'),
(N'Selin', N'Arslan', '05329990011', N'selin.arslan@mail.com', 1, 34, '2025-10-27'),
(N'Hakan', N'Yıldız', '05361112200', N'hakan.yildiz@mail.com', 2, 16, '2026-01-15'),
(N'Deniz', N'Koç', '05373334455', N'deniz.koc@mail.com', 1, 34, '2026-02-03');
GO

INSERT INTO Calisanlar (AdSoyad, Gorev, Maas, IseBaslamaTarihi) VALUES
(N'Ayşe Korkmaz', N'Mağaza Müdürü', 40000.00, '2019-02-11'),
(N'Emre Tunç', N'Kasiyer', 22000.00, '2021-06-01'),
(N'Hatice Çetin', N'Mağaza Müdürü', 38000.00, '2018-09-03'),
(N'Okan Bulut', N'Kasiyer', 21500.00, '2022-03-14'),
(N'Fatma Güneş', N'Mağaza Müdürü', 37000.00, '2020-01-20'),
(N'Serkan Aksoy', N'Kasiyer', 21000.00, '2023-05-09'),
(N'Derya Polat', N'Mağaza Müdürü', 36000.00, '2017-11-27'),
(N'Mert Koçak', N'Kasiyer', 20500.00, '2024-02-19');
GO

INSERT INTO Satislar (MusteriID, CalisanID, SatisTarihi, OdemeTuru) VALUES
(1, 2, '2026-12-05 10:15:00', N'Kredi Kartı'),
(2, 2, '2026-12-07 13:40:00', N'Nakit'),
(3, 4, '2026-12-09 15:20:00', N'Kredi Kartı'),
(4, 4, '2026-12-11 11:05:00', N'Nakit'),
(5, 6, '2026-12-12 16:45:00', N'Kredi Kartı'),
(6, 6, '2026-12-14 12:30:00', N'Havale'),
(7, 8, '2026-12-15 17:10:00', N'Nakit'),
(1, 2, '2026-12-17 14:00:00', N'Kredi Kartı'),
(8, 8, '2026-12-18 10:50:00', N'Nakit'),
(9, 4, '2026-11-22 11:30:00', N'Kredi Kartı'),
(2, 6, '2026-11-25 15:15:00', N'Nakit'),
(10, 2, '2026-12-20 18:05:00', N'Kredi Kartı');
GO

INSERT INTO SatisDetaylari (SatisID, UrunID, Adet, BirimFiyat) VALUES
(1, 4, 1, 109.90),
(1, 6, 2, 49.90),
(2, 1, 1, 349.90),
(2, 15, 1, 289.90),
(3, 10, 1, 1099.00),
(4, 7, 2, 109.90),
(4, 8, 1, 119.90),
(5, 5, 1, 159.00),
(5, 12, 2, 74.90),
(5, 13, 1, 54.90),
(6, 14, 1, 139.90),
(6, 3, 1, 219.90),
(7, 11, 3, 64.90),
(7, 17, 2, 59.90),
(8, 2, 2, 184.90),
(8, 16, 1, 169.90),
(8, 18, 1, 129.90),
(9, 4, 2, 109.90),
(9, 5, 1, 159.00),
(10, 3, 1, 219.90),
(10, 6, 1, 49.90),
(11, 1, 1, 349.90),
(11, 8, 2, 119.90),
(12, 10, 1, 1099.00),
(12, 15, 2, 289.90),
(12, 18, 2, 129.90);
GO

CREATE PROCEDURE sp_Kategori_Listele
AS
BEGIN
    SELECT k.KategoriID, k.KategoriAdi, k.Aciklama, COUNT(u.UrunID) AS UrunSayisi
    FROM Kategoriler k
    LEFT JOIN Urunler u ON u.KategoriID = k.KategoriID
    GROUP BY k.KategoriID, k.KategoriAdi, k.Aciklama
    ORDER BY k.KategoriID;
END
GO

CREATE PROCEDURE sp_Kategori_Ekle
    @KategoriAdi NVARCHAR(60),
    @Aciklama NVARCHAR(200)
AS
BEGIN
    INSERT INTO Kategoriler (KategoriAdi, Aciklama)
    VALUES (@KategoriAdi, @Aciklama);
END
GO

CREATE PROCEDURE sp_Kategori_Guncelle
    @KategoriID INT,
    @KategoriAdi NVARCHAR(60),
    @Aciklama NVARCHAR(200)
AS
BEGIN
    UPDATE Kategoriler
    SET KategoriAdi = @KategoriAdi,
        Aciklama = @Aciklama
    WHERE KategoriID = @KategoriID;
END
GO

CREATE PROCEDURE sp_Kategori_Sil
    @KategoriID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        DELETE FROM SatisDetaylari
        WHERE UrunID IN (SELECT UrunID FROM Urunler WHERE KategoriID = @KategoriID);
        DELETE FROM Urunler WHERE KategoriID = @KategoriID;
        DELETE FROM Kategoriler WHERE KategoriID = @KategoriID;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE sp_Marka_Listele
AS
BEGIN
    SELECT MarkaID, MarkaAdi, Ulke
    FROM Markalar
    ORDER BY MarkaID;
END
GO

CREATE PROCEDURE sp_Marka_Ekle
    @MarkaAdi NVARCHAR(60),
    @Ulke NVARCHAR(40)
AS
BEGIN
    INSERT INTO Markalar (MarkaAdi, Ulke)
    VALUES (@MarkaAdi, @Ulke);
END
GO

CREATE PROCEDURE sp_Marka_Guncelle
    @MarkaID INT,
    @MarkaAdi NVARCHAR(60),
    @Ulke NVARCHAR(40)
AS
BEGIN
    UPDATE Markalar
    SET MarkaAdi = @MarkaAdi,
        Ulke = @Ulke
    WHERE MarkaID = @MarkaID;
END
GO

CREATE PROCEDURE sp_Marka_Sil
    @MarkaID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        DELETE FROM SatisDetaylari
        WHERE UrunID IN (SELECT UrunID FROM Urunler WHERE MarkaID = @MarkaID);
        DELETE FROM Urunler WHERE MarkaID = @MarkaID;
        DELETE FROM Markalar WHERE MarkaID = @MarkaID;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE sp_Sehir_Listele
AS
BEGIN
    SELECT SehirID, PlakaKodu, SehirAdi, SehirAdi AS SehirGosterim
    FROM Sehirler
    ORDER BY PlakaKodu;
END
GO

CREATE PROCEDURE sp_Sehir_Ekle
    @PlakaKodu CHAR(2),
    @SehirAdi NVARCHAR(40)
AS
BEGIN
    INSERT INTO Sehirler (PlakaKodu, SehirAdi)
    VALUES (@PlakaKodu, @SehirAdi);
END
GO

CREATE PROCEDURE sp_Sehir_Guncelle
    @SehirID INT,
    @PlakaKodu CHAR(2),
    @SehirAdi NVARCHAR(40)
AS
BEGIN
    UPDATE Sehirler
    SET PlakaKodu = @PlakaKodu,
        SehirAdi = @SehirAdi
    WHERE SehirID = @SehirID;
END
GO

CREATE PROCEDURE sp_Sehir_Sil
    @SehirID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        DELETE FROM SatisDetaylari
        WHERE SatisID IN (
            SELECT s.SatisID
            FROM Satislar s
            INNER JOIN Musteriler m ON m.MusteriID = s.MusteriID
            WHERE m.SehirID = @SehirID
        );
        DELETE FROM Satislar
        WHERE MusteriID IN (SELECT MusteriID FROM Musteriler WHERE SehirID = @SehirID);
        DELETE FROM Musteriler WHERE SehirID = @SehirID;
        DELETE FROM Sehirler WHERE SehirID = @SehirID;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE sp_Urun_Listele
    @KategoriID INT = NULL
AS
BEGIN
    SELECT u.UrunID, u.UrunAdi, u.Barkod, u.KategoriID, k.KategoriAdi,
           u.MarkaID, m.MarkaAdi
    FROM Urunler u
    INNER JOIN Kategoriler k ON k.KategoriID = u.KategoriID
    INNER JOIN Markalar m ON m.MarkaID = u.MarkaID
    WHERE @KategoriID IS NULL OR u.KategoriID = @KategoriID
    ORDER BY u.UrunID;
END
GO

CREATE PROCEDURE sp_Urun_Ekle
    @KategoriID INT,
    @MarkaID INT,
    @UrunAdi NVARCHAR(100),
    @Barkod VARCHAR(20)
AS
BEGIN
    INSERT INTO Urunler (KategoriID, MarkaID, UrunAdi, Barkod, AlisFiyati, SatisFiyati)
    VALUES (@KategoriID, @MarkaID, @UrunAdi, @Barkod, 0, 0);
END
GO

CREATE PROCEDURE sp_Urun_Guncelle
    @UrunID INT,
    @KategoriID INT,
    @MarkaID INT,
    @UrunAdi NVARCHAR(100),
    @Barkod VARCHAR(20)
AS
BEGIN
    UPDATE Urunler
    SET KategoriID = @KategoriID,
        MarkaID = @MarkaID,
        UrunAdi = @UrunAdi,
        Barkod = @Barkod
    WHERE UrunID = @UrunID;
END
GO

CREATE PROCEDURE sp_Urun_Sil
    @UrunID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        DELETE FROM SatisDetaylari WHERE UrunID = @UrunID;
        DELETE FROM Urunler WHERE UrunID = @UrunID;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE sp_Fiyat_Listele
AS
BEGIN
    SELECT * FROM vw_UrunListesi
    WHERE SatisFiyati > 0
    ORDER BY UrunID;
END
GO

CREATE PROCEDURE sp_Fiyat_Ekle
    @UrunID INT,
    @AlisFiyati DECIMAL(10,2),
    @SatisFiyati DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Urunler
    SET AlisFiyati = @AlisFiyati,
        SatisFiyati = @SatisFiyati
    WHERE UrunID = @UrunID
      AND AlisFiyati = 0
      AND SatisFiyati = 0;
    IF @@ROWCOUNT = 0
        THROW 50001, N'Bu ürün için fiyat kaydı zaten var.', 1;
END
GO

CREATE PROCEDURE sp_Fiyat_Guncelle
    @UrunID INT,
    @AlisFiyati DECIMAL(10,2),
    @SatisFiyati DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Urunler
    SET AlisFiyati = @AlisFiyati,
        SatisFiyati = @SatisFiyati
    WHERE UrunID = @UrunID
      AND SatisFiyati > 0;
    IF @@ROWCOUNT = 0
        THROW 50002, N'Fiyat kaydı bulunamadı.', 1;
END
GO

CREATE PROCEDURE sp_Fiyat_Sil
    @UrunID INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Urunler
    SET AlisFiyati = 0,
        SatisFiyati = 0
    WHERE UrunID = @UrunID
      AND SatisFiyati > 0;
    IF @@ROWCOUNT = 0
        THROW 50003, N'Fiyat kaydı bulunamadı.', 1;
END
GO

CREATE PROCEDURE sp_Musteri_Listele
AS
BEGIN
    SELECT m.MusteriID, m.Ad, m.Soyad, m.Telefon, m.EPosta,
           m.CinsiyetID,
           CASE WHEN m.CinsiyetID = 1 THEN N'Kadın' ELSE N'Erkek' END AS Cinsiyet,
           m.SehirID, s.SehirAdi AS Sehir,
           CONVERT(VARCHAR(10), m.KayitTarihi, 104) AS KayitTarihi
    FROM Musteriler m
    INNER JOIN Sehirler s ON s.SehirID = m.SehirID
    ORDER BY m.MusteriID;
END
GO

CREATE PROCEDURE sp_Musteri_Ekle
    @Ad NVARCHAR(40),
    @Soyad NVARCHAR(40),
    @Telefon VARCHAR(15),
    @EPosta NVARCHAR(100),
    @CinsiyetID INT,
    @SehirID INT
AS
BEGIN
    INSERT INTO Musteriler (Ad, Soyad, Telefon, EPosta, CinsiyetID, SehirID)
    VALUES (@Ad, @Soyad, @Telefon, @EPosta, @CinsiyetID, @SehirID);
END
GO

CREATE PROCEDURE sp_Musteri_Guncelle
    @MusteriID INT,
    @Ad NVARCHAR(40),
    @Soyad NVARCHAR(40),
    @Telefon VARCHAR(15),
    @EPosta NVARCHAR(100),
    @CinsiyetID INT,
    @SehirID INT
AS
BEGIN
    UPDATE Musteriler
    SET Ad = @Ad,
        Soyad = @Soyad,
        Telefon = @Telefon,
        EPosta = @EPosta,
        CinsiyetID = @CinsiyetID,
        SehirID = @SehirID
    WHERE MusteriID = @MusteriID;
END
GO

CREATE PROCEDURE sp_Musteri_Sil
    @MusteriID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        DELETE FROM SatisDetaylari
        WHERE SatisID IN (SELECT SatisID FROM Satislar WHERE MusteriID = @MusteriID);
        DELETE FROM Satislar WHERE MusteriID = @MusteriID;
        DELETE FROM Musteriler WHERE MusteriID = @MusteriID;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE sp_Calisan_Listele
AS
BEGIN
    SELECT CalisanID, AdSoyad, Gorev, Maas, IseBaslamaTarihi
    FROM Calisanlar
    ORDER BY CalisanID;
END
GO

CREATE PROCEDURE sp_Calisan_Ekle
    @AdSoyad NVARCHAR(80),
    @Gorev NVARCHAR(40),
    @Maas DECIMAL(10,2),
    @IseBaslamaTarihi DATE
AS
BEGIN
    INSERT INTO Calisanlar (AdSoyad, Gorev, Maas, IseBaslamaTarihi)
    VALUES (@AdSoyad, @Gorev, @Maas, @IseBaslamaTarihi);
END
GO

CREATE PROCEDURE sp_Calisan_Guncelle
    @CalisanID INT,
    @AdSoyad NVARCHAR(80),
    @Gorev NVARCHAR(40),
    @Maas DECIMAL(10,2),
    @IseBaslamaTarihi DATE
AS
BEGIN
    UPDATE Calisanlar
    SET AdSoyad = @AdSoyad,
        Gorev = @Gorev,
        Maas = @Maas,
        IseBaslamaTarihi = @IseBaslamaTarihi
    WHERE CalisanID = @CalisanID;
END
GO

CREATE PROCEDURE sp_Calisan_Sil
    @CalisanID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        DELETE FROM SatisDetaylari
        WHERE SatisID IN (SELECT SatisID FROM Satislar WHERE CalisanID = @CalisanID);
        DELETE FROM Satislar WHERE CalisanID = @CalisanID;
        DELETE FROM Calisanlar WHERE CalisanID = @CalisanID;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE sp_Satis_Listele
AS
BEGIN
    SELECT s.SatisID,
           m.Ad + N' ' + m.Soyad AS Musteri,
           c.AdSoyad AS Calisan,
           s.OdemeTuru,
           s.ToplamTutar,
           CONVERT(CHAR(10), s.SatisTarihi, 104) + ' ' + CONVERT(CHAR(5), s.SatisTarihi, 108) AS SatisTarihi,
           s.MusteriID, s.CalisanID
    FROM Satislar s
    INNER JOIN Musteriler m ON m.MusteriID = s.MusteriID
    INNER JOIN Calisanlar c ON c.CalisanID = s.CalisanID
    ORDER BY s.SatisID;
END
GO

CREATE PROCEDURE sp_Satis_Ekle
    @MusteriID INT,
    @CalisanID INT,
    @OdemeTuru NVARCHAR(20)
AS
BEGIN
    INSERT INTO Satislar (MusteriID, CalisanID, OdemeTuru)
    VALUES (@MusteriID, @CalisanID, @OdemeTuru);

    SELECT SCOPE_IDENTITY() AS SatisID;
END
GO

CREATE PROCEDURE sp_Satis_Guncelle
    @SatisID INT,
    @MusteriID INT,
    @CalisanID INT,
    @OdemeTuru NVARCHAR(20)
AS
BEGIN
    UPDATE Satislar
    SET MusteriID = @MusteriID,
        CalisanID = @CalisanID,
        OdemeTuru = @OdemeTuru
    WHERE SatisID = @SatisID;
END
GO

CREATE PROCEDURE sp_Satis_Sil
    @SatisID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        DELETE FROM SatisDetaylari WHERE SatisID = @SatisID;
        DELETE FROM Satislar WHERE SatisID = @SatisID;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE sp_SatisDetay_Listele
    @SatisID INT = NULL
AS
BEGIN
    SELECT d.SatisDetayID, d.SatisID, u.UrunAdi, d.Adet, d.BirimFiyat,
           d.Adet * d.BirimFiyat AS Tutar
    FROM SatisDetaylari d
    INNER JOIN Urunler u ON u.UrunID = d.UrunID
    WHERE @SatisID IS NULL OR d.SatisID = @SatisID
    ORDER BY d.SatisDetayID;
END
GO

CREATE PROCEDURE sp_SatisDetay_Ekle
    @SatisID INT,
    @UrunID INT,
    @Adet INT,
    @BirimFiyat DECIMAL(10,2)
AS
BEGIN
    INSERT INTO SatisDetaylari (SatisID, UrunID, Adet, BirimFiyat)
    VALUES (@SatisID, @UrunID, @Adet, @BirimFiyat);
END
GO

CREATE PROCEDURE sp_SatisDetay_Guncelle
    @SatisDetayID INT,
    @Adet INT,
    @BirimFiyat DECIMAL(10,2)
AS
BEGIN
    UPDATE SatisDetaylari
    SET Adet = @Adet,
        BirimFiyat = @BirimFiyat
    WHERE SatisDetayID = @SatisDetayID;
END
GO

CREATE PROCEDURE sp_SatisDetay_Sil
    @SatisDetayID INT
AS
BEGIN
    DELETE FROM SatisDetaylari WHERE SatisDetayID = @SatisDetayID;
END
GO

CREATE PROCEDURE sp_Rapor_UrunListesi
AS
BEGIN
    SELECT * FROM vw_UrunListesi ORDER BY UrunID;
END
GO

CREATE PROCEDURE sp_Rapor_SatisRaporu
AS
BEGIN
    SELECT * FROM vw_SatisRaporu ORDER BY SatisID DESC;
END
GO

CREATE PROCEDURE sp_Rapor_SatisDetayRaporu
    @SatisID INT = NULL
AS
BEGIN
    SELECT * FROM vw_SatisDetayRaporu
    WHERE @SatisID IS NULL OR SatisID = @SatisID
    ORDER BY SatisDetayID;
END
GO

CREATE PROCEDURE sp_Rapor_EnPahaliUrunler
AS
BEGIN
    SELECT * FROM vw_EnPahaliUrunler;
END
GO

CREATE PROCEDURE sp_Rapor_EnCokAlisverisYapanMusteriler
AS
BEGIN
    SELECT * FROM vw_EnCokAlisverisYapanMusteriler;
END
GO

CREATE PROCEDURE sp_Rapor_KategoriSatisOzet
AS
BEGIN
    SELECT * FROM vw_KategoriSatisOzet ORDER BY ToplamTutar DESC;
END
GO

CREATE PROCEDURE sp_Rapor_KritikStok
AS
BEGIN
    SELECT * FROM vw_KritikStok ORDER BY StokAdedi;
END
GO

CREATE PROCEDURE sp_Rapor_AylikSatisOzet
AS
BEGIN
    SELECT * FROM vw_AylikSatisOzet ORDER BY Yil, Ay;
END
GO

CREATE PROCEDURE sp_Rapor_EnCokSatanUrunler
AS
BEGIN
    SELECT * FROM vw_EnCokSatanUrunler;
END
GO

