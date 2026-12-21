# Gratis Otomasyonu

Gratis güzellik ve kişisel bakım mağazası için **MS SQL Server** ve **C# Windows Forms** ile hazırlanmış mağaza otomasyonu. Ürün, kategori, marka, şehir, çalışan, müşteri ve satış yönetiminin tamamı uygulama üzerinden yapılır; bütün veritabanı işlemleri **stored procedure** çağrılarıyla yürütülür.

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4)
![C%23](https://img.shields.io/badge/C%23-WinForms-239120)
![SQL%20Server](https://img.shields.io/badge/SQL%20Server-otomasyon-CC2927)

---

## Ekran Görüntüleri

| Giriş Ekranı | Müşteri İşlemleri |
|---|---|
| ![Giriş](docs/ekranlar/01-giris-ekrani.png) | ![Müşteri İşlemleri](docs/ekranlar/02-musteri-islemleri.png) |

| Kategoriler | Ürünler |
|---|---|
| ![Kategoriler](docs/ekranlar/04-kategoriler.png) | ![Ürünler](docs/ekranlar/05-urunler.png) |

| Markalar | Çalışanlar |
|---|---|
| ![Markalar](docs/ekranlar/06-markalar.png) | ![Çalışanlar](docs/ekranlar/03-calisanlar.png) |

| Satışlar | Fiyatlar |
|---|---|
| ![Satışlar](docs/ekranlar/07-satislar.png) | ![Fiyatlar](docs/ekranlar/08-fiyatlar.png) |

---

## Kullanılan Teknolojiler

| Katman | Teknoloji |
|---|---|
| Veritabanı | MS SQL Server (SSMS) |
| Veri erişimi | ADO.NET (`System.Data.SqlClient`) |
| Arayüz | C# Windows Forms (.NET 9, `net9.0-windows`) |
| IDE | Visual Studio 2022 / `dotnet` CLI |
| Sürüm kontrol | Git & GitHub |

---

## Özellikler

- **8 tablo**, tamamı birincil anahtarlı ve yabancı anahtarlarla birbirine bağlı (3NF, izole tablo yok).
- **32 CRUD stored procedure** (8 tablo × Listele / Ekle / Güncelle / Sil) ve fiyat işlemleri için **4 fiyat stored procedure**.
- **9 rapor stored procedure** ve bu raporların dayandığı **9 view**.
- Veritabanı şeması, `Database/Otomasyon.sql` scripti ile `otomasyon` veritabanına kurulur.
- **2 trigger**:
  - Satış detayı eklendiğinde, güncellendiğinde veya silindiğinde ürün stoğu otomatik düşülür/iade edilir, yetersiz stokta işlem geri alınır ve satışın toplam tutarı yeniden hesaplanır.
  - Ürün silindiğinde ilişkili satış detayları temizlenir, stok ve satış toplam tutarları güncellenir ve ürün kaldırılır.
- **8 nonclustered index** ile sık kullanılan sorgular desteklenir.
- **81 il**, plaka koduna göre sıralı olarak `Sehirler` tablosunda tutulur.
- Arayüzde **inline SQL yoktur**; tüm okuma/yazma işlemleri `CommandType.StoredProcedure` ve parametrelerle yapılır.
- Satış işlemleri transaction içinde gerçekleştirilir; hata durumunda geri alınır.
- Kritik stok seviyesindeki ürünler Fiyatlar tablosunda vurgulanır.
- Para birimleri `N2`, tarihler `dd.MM.yyyy` biçiminde gösterilir.
- Tüm formlar **Designer** üzerinden tasarlanmıştır; butonlar çalışma anında kodla üretilmez.
- Ekranlar ayrı pencere olarak açılmaz; üst menüden seçilen ekran ana pencerenin içinde açılır.

---

## Uygulama Akışı

```text
Form1 (Giriş)
   └─ SİSTEME GİRİŞ >  ──►  AnaForm (Üst Menü + Gömülü Ekran Alanı; Kategoriler ile açılır)
                                ├─ KATEGORİLER           ──►  KategoriForm
                                ├─ ÜRÜNLER               ──►  UrunForm
                                ├─ MARKALAR              ──►  MarkaForm
                                ├─ ÇALIŞANLAR            ──►  CalisanForm
                                ├─ MÜŞTERİLER            ──►  MusteriForm
                                ├─ SATIŞLAR              ──►  SatisForm
                                └─ FİYATLAR              ──►  FiyatForm (Fiyatlar)
```

- `SİSTEME GİRİŞ >` butonu veritabanı bağlantısını kontrol eder ve doğrudan Kategoriler ekranı açık olarak ana pencereyi açar.
- Müşteri ekranı (`MusteriForm`) üst menüdeki **MÜŞTERİLER** ile açılır; ekran açıldığında tablo boş gelir, kayıtlı müşteriler **LİSTELE** butonuyla listelenir.
- Üst menüden seçilen ekranlar ayrı pencere açmaz; ana pencerenin içindeki alanda görüntülenir. Üst menüdeki butonların arasında kesik ayırıcı çizgiler bulunur; ekranlar arasında üst menüden doğrudan geçilir.
- Şehirler için ayrı bir ekran yoktur; 81 il plaka sırasıyla `Sehirler` tablosunda tutulur ve müşteri formundaki açılır listeden seçilir. Cinsiyet bilgisi `Musteriler` tablosunda `CinsiyetID` olarak (1 Kadın, 2 Erkek) tutulur ve müşteri formundaki açılır listeden seçilir.
- Ayrı bir ana sayfa ekranı yoktur; uygulama doğrudan Kategoriler ekranı ile açılır. Ürünler ve diğer işlem ekranlarına üstteki yatay menüden geçilir.

---

## Proje Yapısı

```text
bet/
├── Database/
│   └── Otomasyon.sql                 # Tablo, FK, CHECK, index, view, trigger, SP ve örnek veriler
├── docs/
│   └── ekranlar/                    # README'de kullanılan ekran görüntüleri
├── otomasyonzv/
│   ├── Program.cs                   # Uygulama giriş noktası
│   ├── App.config                   # otomasyon bağlantı cümlesi
│   ├── Form1.cs                     # Giriş ekranı
│   ├── MusteriForm.cs               # Müşteri kayıt / listeleme ekranı
│   ├── AnaForm.cs                   # Üst menü ve gömülü ekran yönetimi
│   ├── otomasyonzv.csproj
│   └── Formlar/
│       ├── UrunForm.cs
│       ├── KategoriForm.cs
│       ├── MarkaForm.cs
│       ├── CalisanForm.cs
│       ├── SatisForm.cs
│       └── FiyatForm.cs             # Fiyatlar ekranı
├── otomasyonzv.slnx                 # Visual Studio çözüm dosyası
├── README.md
└── .gitignore
```

---

## Veritabanı Şeması

Veritabanı adı: **otomasyon**.

| Tablo | Birincil Anahtar | Yabancı Anahtar | Açıklama |
|---|---|---|---|
| `Kategoriler` | `KategoriID` | — | Ürün kategorileri (kategori adı benzersiz) |
| `Markalar` | `MarkaID` | — | Ürün markaları (marka adı benzersiz) |
| `Sehirler` | `SehirID` | — | 81 il, plaka kodu ve il adı benzersiz |
| `Urunler` | `UrunID` | `KategoriID → Kategoriler`, `MarkaID → Markalar` | Ürünler; alış/satış fiyatı, stok, kritik stok |
| `Musteriler` | `MusteriID` | `SehirID → Sehirler` | Müşteriler; telefon benzersiz, CinsiyetID 1/2 |
| `Calisanlar` | `CalisanID` | — | Mağaza çalışanları; görev ve maaş |
| `Satislar` | `SatisID` | `MusteriID → Musteriler`, `CalisanID → Calisanlar` | Satış fişleri; ödeme türü ve toplam tutar |
| `SatisDetaylari` | `SatisDetayID` | `SatisID → Satislar`, `UrunID → Urunler` | Satış kalemleri; adet ve birim fiyat |

Toplam **7 yabancı anahtar** ilişkisi vardır:

```mermaid
erDiagram
    Kategoriler ||--o{ Urunler : icerir
    Markalar    ||--o{ Urunler : uretir
    Sehirler    ||--o{ Musteriler : kayitli
    Musteriler  ||--o{ Satislar : yapar
    Calisanlar  ||--o{ Satislar : satar
    Satislar    ||--o{ SatisDetaylari : icerir
    Urunler     ||--o{ SatisDetaylari : satilir
```

ER diyagramının görsel hali:

![ER Diyagramı](docs/er-diagram.png)

Şema üzerinde ayrıca şu **CHECK** kısıtları bulunur:

- `Urunler`: alış fiyatı ve satış fiyatı negatif olamaz, satış fiyatı alış fiyatından küçük olamaz, stok ve kritik stok negatif olamaz.
- `Musteriler`: `CinsiyetID` yalnızca `1` (Kadın) veya `2` (Erkek) olabilir; `SehirID` `Sehirler` tablosuna yabancı anahtarla bağlıdır.
- `Calisanlar`: maaş negatif olamaz.
- `Satislar`: ödeme türü `Nakit`, `Kredi Kartı` veya `Havale` olabilir, toplam tutar negatif olamaz.
- `SatisDetaylari`: adet sıfırdan büyük, birim fiyat negatif olamaz.

SSMS'te **Database Diagrams** üzerinden de aynı ilişkiler görüntülenebilir.

---

## Stored Procedure'ler

### CRUD Procedure'leri (32 adet)

Her tablo için `sp_<Tablo>_Listele`, `sp_<Tablo>_Ekle`, `sp_<Tablo>_Guncelle` ve `sp_<Tablo>_Sil` olmak üzere 4'er procedure vardır:

| Tablo | Listele | Ekle | Güncelle | Sil |
|---|---|---|---|---|
| Kategoriler | `sp_Kategori_Listele` | `sp_Kategori_Ekle` | `sp_Kategori_Guncelle` | `sp_Kategori_Sil` |
| Markalar | `sp_Marka_Listele` | `sp_Marka_Ekle` | `sp_Marka_Guncelle` | `sp_Marka_Sil` |
| Şehirler | `sp_Sehir_Listele` | `sp_Sehir_Ekle` | `sp_Sehir_Guncelle` | `sp_Sehir_Sil` |
| Ürünler | `sp_Urun_Listele` | `sp_Urun_Ekle` | `sp_Urun_Guncelle` | `sp_Urun_Sil` |
| Müşteriler | `sp_Musteri_Listele` | `sp_Musteri_Ekle` | `sp_Musteri_Guncelle` | `sp_Musteri_Sil` |
| Çalışanlar | `sp_Calisan_Listele` | `sp_Calisan_Ekle` | `sp_Calisan_Guncelle` | `sp_Calisan_Sil` |
| Satışlar | `sp_Satis_Listele` | `sp_Satis_Ekle` | `sp_Satis_Guncelle` | `sp_Satis_Sil` |
| Satış Detayları | `sp_SatisDetay_Listele` | `sp_SatisDetay_Ekle` | `sp_SatisDetay_Guncelle` | `sp_SatisDetay_Sil` |

- `sp_Urun_Listele` isteğe bağlı `@KategoriID` parametresi alır; ürünler istenirse kategoriye göre filtrelenebilir. Ürün ekleme/güncelleme işlemleri fiyat ve stok parametresi almaz; yeni ürünler `0` fiyat, `100` stok ve `10` kritik stok varsayılanlarıyla kaydedilir.
- `sp_Kategori_Listele` her kategoriye ait ürün sayısını (`UrunSayisi`) döndürür.
- `sp_Sehir_Listele` plaka koduna göre sıralı şehir listesi verir; formlarda yalnızca şehir adı (`SehirAdi`) gösterilir.
- Silme procedure'leri transaction içinde çalışır ve ilişkili kayıtları da siler; `sp_Satis_Sil` önce detayları siler, stok ve toplam tutar trigger ile güncellenir.

### Fiyat Procedure'leri (4 adet)

| Procedure | Görevi |
|---|---|
| `sp_Fiyat_Listele` | Fiyatı tanımlı ürünleri kategori, marka, alış/satış fiyatı ve stok durumuyla listeler |
| `sp_Fiyat_Ekle` | Fiyatı henüz girilmemiş bir ürünün alış ve satış fiyatını kaydeder |
| `sp_Fiyat_Guncelle` | Mevcut fiyat kaydının alış ve satış fiyatını günceller |
| `sp_Fiyat_Sil` | Ürünün fiyat kaydını siler (alış ve satış fiyatını `0` yapar); ürünün kendisini silmez |

### Rapor Procedure'leri (9 adet)

| Procedure | Döndürdüğü bilgi |
|---|---|
| `sp_Rapor_UrunListesi` | Ürünler, kategori/marka adları ve stok durumu |
| `sp_Rapor_SatisRaporu` | Satışlar; müşteri ve çalışan bilgisiyle |
| `sp_Rapor_SatisDetayRaporu` | Satış kalemleri; ürün, adet ve satır tutarı |
| `sp_Rapor_EnPahaliUrunler` | Satış fiyatı en yüksek ürünler |
| `sp_Rapor_EnCokAlisverisYapanMusteriler` | Müşteri bazlı alışveriş sayısı ve toplam harcama |
| `sp_Rapor_KategoriSatisOzet` | Kategori bazlı satılan adet ve tutar |
| `sp_Rapor_KritikStok` | Stok adedi kritik seviyeye düşen ürünler |
| `sp_Rapor_AylikSatisOzet` | Yıl/ay bazlı satış adedi ve tutarı |
| `sp_Rapor_EnCokSatanUrunler` | En çok satan ürünler |

Uygulamadaki **Fiyatlar** ekranı `vw_UrunListesi` tabanlı `sp_Fiyat_Listele`, `sp_Fiyat_Ekle`, `sp_Fiyat_Guncelle` ve `sp_Fiyat_Sil` procedure'lerini kullanır. Rapor view ve procedure'leri veritabanında hazır durumdadır.

---

## View'lar

| View | Açıklama |
|---|---|
| `vw_UrunListesi` | Ürünler, kategori/marka adları ve stok durumu |
| `vw_SatisRaporu` | Satışlar; müşteri ve çalışan bilgisiyle |
| `vw_SatisDetayRaporu` | Satış kalemleri; ürün, kategori, marka ve satır tutarı |
| `vw_EnPahaliUrunler` | Satış fiyatı en yüksek ürünler |
| `vw_EnCokAlisverisYapanMusteriler` | Müşteri bazlı alışveriş özeti |
| `vw_KategoriSatisOzet` | Kategori bazlı satış özeti |
| `vw_KritikStok` | Kritik stok seviyesindeki ürünler |
| `vw_AylikSatisOzet` | Yıl/ay bazlı satış özeti |
| `vw_EnCokSatanUrunler` | En çok satan ürünler |

---

## Trigger'lar

| Trigger | Tablo / Olay | Görevi |
|---|---|---|
| `TR_SatisDetay_StokTutar` | `SatisDetaylari` — `AFTER INSERT, UPDATE, DELETE` | Silinen/güncellenen detayların adedini stoğa geri ekler, yeni adetleri stoktan düşer. Stok yetersizse `RAISERROR` ile işlemi geri alır. Ardından etkilenen satışların `ToplamTutar` alanını yeniden hesaplar. |
| `TR_Urun_Sil_Detay` | `Urunler` — `INSTEAD OF DELETE` | Ürün silinmek istendiğinde ilişkili `SatisDetaylari` kayıtlarını siler (stok ve toplam tutar trigger'ı devreye girer) ve ardından ürünü kaldırır. |

---

## Index'ler

| Index | Tablo / Kolon |
|---|---|
| `IX_Urunler_KategoriID` | `Urunler(KategoriID)` |
| `IX_Urunler_MarkaID` | `Urunler(MarkaID)` |
| `IX_Musteriler_SehirID` | `Musteriler(SehirID)` |
| `IX_Satislar_MusteriID` | `Satislar(MusteriID)` |
| `IX_Satislar_CalisanID` | `Satislar(CalisanID)` |
| `IX_Satislar_SatisTarihi` | `Satislar(SatisTarihi)` |
| `IX_SatisDetaylari_SatisID` | `SatisDetaylari(SatisID)` |
| `IX_SatisDetaylari_UrunID` | `SatisDetaylari(UrunID)` |

Bunlara ek olarak benzersiz alanlar (`Barkod`, `Telefon`, `KategoriAdi`, `MarkaAdi`, `PlakaKodu`, `SehirAdi`) için `UNIQUE` kısıtlarının oluşturduğu index'ler de vardır.

---

## Kurulum

### Gereksinimler

- Windows 10/11
- MS SQL Server (Express veya Developer) + SSMS
- .NET 9 SDK ve Visual Studio 2022
- NuGet paketleri: `System.Data.SqlClient` 4.9.0, `System.Configuration.ConfigurationManager` 11.0.1 (proje ile birlikte geri yüklenir)

### 1. Veritabanını oluşturma

Uygulamayı çalıştırmadan önce `Database/Otomasyon.sql` scripti ile `otomasyon` veritabanını oluşturun. Script; tabloları, kısıtları, index'leri, view'ları, trigger'ları, stored procedure'leri ve örnek verileri tek seferde yükler.

- **SSMS ile:** `Database/Otomasyon.sql` dosyasını açın ve **F5** ile çalıştırın.
- **Komut satırıyla:**

```powershell
sqlcmd -S . -E -C -f 65001 -b -i Database\Otomasyon.sql
```

Script `otomasyon` veritabanı yoksa oluşturur ve proje tablolarını bu veritabanına ekler.

### 2. Bağlantı ayarı

Bağlantı cümlesi `otomasyonzv/App.config` dosyasındadır ve varsayılan olarak yerel SQL Server örneğine Windows kimlik doğrulamasıyla bağlanır:

```xml
<add name="Otomasyon"
     connectionString="Server=.;Database=otomasyon;Integrated Security=True;TrustServerCertificate=True;"
     providerName="System.Data.SqlClient" />
```

Farklı bir sunucu veya SQL kullanıcısı kullanıyorsanız bu satırı kendi ortamınıza göre değiştirin.

### 3. Uygulamayı çalıştırma

- **Visual Studio:** `otomasyonzv.slnx` dosyasını açın (açılmazsa `otomasyonzv/otomasyonzv.csproj` dosyasını açın) ve **F5**.
- **Komut satırı:**

```powershell
dotnet restore otomasyonzv\otomasyonzv.csproj
dotnet run --project otomasyonzv\otomasyonzv.csproj
```

---

## Kullanım

- **Giriş ekranı:** **SİSTEME GİRİŞ >** butonu veritabanı bağlantısını kontrol eder ve doğrudan Kategoriler ekranı açık olarak ana pencereye geçer.
- **Tablolar:** Proje şemasında 8 tablo bulunur: Kategoriler, Markalar, Şehirler, Ürünler, Müşteriler, Çalışanlar, Satışlar ve Satış Detayları.
- **Müşteri ekranı:** Üst menüdeki **MÜŞTERİLER** ile açılır; ekran açıldığında tablo boş gelir ve kayıtlı müşteriler **LİSTELE** butonuyla listelenir. Ad, soyad, telefon, e-posta, cinsiyet ve şehir bilgileriyle **EKLE**; listeden kayıt seçip **GÜNCELLEME BAŞLAT** ile formu doldurup **GÜNCELLE**; listeden seçilen kaydı **SİL** butonuyla silme ve **LİSTELE** (listeyi yenile) kullanılabilir.
- **İşlem ekranları:** Ürün, kategori, marka, çalışan, satış ve fiyat ekranlarında **EKLE**, **LİSTELE**, **GÜNCELLEME BAŞLAT**, **GÜNCELLE** ve **SİL** butonları aynı akışla çalışır; ekran açıldığında tablo boş gelir, kayıtlar **LİSTELE** butonuyla getirilir. Silme işleminden önce onay istenir ve başarılı işlemden sonra form temizlenir.
- **Üst menü:** Yatay menüde Kategoriler, Ürünler, Markalar, Çalışanlar, Müşteriler, Satışlar, Fiyatlar ve Çıkış butonları yer alır; butonlar arasında kesik çizgili ayırıcılar vardır. Uygulama açılışta Kategoriler ekranı ile başlar; seçilen ekran aynı pencerede açılır.
- **Ürünler:** Kategori ve marka açılır listelerden seçilir; ürün adı ve barkod girilir. Alış fiyatı, satış fiyatı, stok, kritik stok ve durum alanları formda yer almaz; yeni ürünler `0` fiyat, `100` stok ve `10` kritik stok varsayılanlarıyla kaydedilir. Fiyatlar **Fiyatlar** ekranından girilir.
- **Satışlar:** Müşteri, çalışan ve ödeme türü seçilerek satış eklenir; seçili satış güncellenebilir veya silinebilir. Satış silindiğinde detayları da silinir, stok ve toplam tutarlar trigger ile güncellenir.
- **Çalışanlar:** İşe başlama tarihi alanı boş gelir ve `gg.aa.yyyy` biçiminde elle girilir; ad soyad, görev ve maaş bilgileriyle birlikte kaydedilir.
- **Fiyatlar:** Ürün açılır listesinden ürün seçilip alış ve satış fiyatı girilerek **EKLE** ile yeni fiyat kaydı oluşturulur; **GÜNCELLEME BAŞLAT** seçili kaydın bilgilerini forma doldurur, **GÜNCELLE** fiyatı günceller, **SİL** fiyat kaydını kaldırır, **LİSTELE** tabloyu yeniler. Tabloda ürün, kategori, marka, alış/satış fiyatı ve stok durumu görünür.

---

## Örnek Veriler

| Tablo | Kayıt Sayısı |
|---|---|
| Kategoriler | 8 |
| Markalar | 10 |
| Şehirler | 81 |
| Çalışanlar | 8 |
| Müşteriler | 10 |
| Ürünler | 30 |
| Satışlar | 12 |
| Satış Detayları | 26 |

Şehirler 01 Adana'dan 81 Düzce'ye kadar plaka sırasıyla yüklenmiştir.

---

## Commit Planı

Proje GitHub'a üç commit halinde yüklenmek üzere hazırlanmıştır:

| Sıra | Tarih | Commit Mesajı | Kapsam |
|---|---|---|---|
| 1. commit | 20.12.2026 15:30 | `feat: veritabanı şeması, stored procedure, trigger ve view'lar eklendi` | `Database/Otomasyon.sql`, `.gitignore`, `otomasyonzv.slnx` |
| 2. commit | 21.12.2026 22:57 | `feat: WinForms arayüzü ve CRUD ekranları eklendi` | `otomasyonzv/` (tüm C# kaynakları) |
| 3. commit | 21.12.2026 23:48 | `docs: README ve proje dokümantasyonu eklendi` | `README.md`, `docs/` |

### GitHub Deposu

Depo adresi: `https://github.com/Zelisvural/otomasyonzv`

Üç commit ayrı ayrı yüklenecek şekilde hazırlanmıştır:

- **1. commit:** veritabanı scripti, `.gitignore` ve çözüm dosyası
- **2. commit:** WinForms arayüzü ve tüm C# kaynakları
- **3. commit:** README ve ekran görüntüleri

> Üç commit, GitHub'a yükleme sırasında planlanan tarih ve saatlerle oluşturulacaktır; `git log --date=iso --pretty="%h %ad %s"` ile kontrol edilebilir.

---

## Notlar

- `System.Data.SqlClient` paketi .NET 9'da eski kabul edildiği için derleme sırasında `CS0618` uyarısı verir; bu uyarı `otomasyonzv.csproj` içinde `<NoWarn>CS0618</NoWarn>` ile susturulmuştur.
- Veritabanı kurulumu `Database/Otomasyon.sql` scripti ile yapılır; uygulama doğrudan hazır veritabanına bağlanır.
- Uygulama kullanıcı adı/şifre ile giriş istemez; giriş ekranı yalnızca bağlantıyı kontrol eder.
