# Otel Rezervasyon ve Yönetim Sistemi

C#, OOP ve SOLID ilkeleriyle geliştirilmiş; oda, müşteri, rezervasyon, giriş-çıkış, ücretlendirme ve raporlama süreçlerini kapsayan modüler Windows Forms uygulaması.

| | |
|---|---|
| **Öğrenci** | Cemile Akduman |
| **Okul numarası** | 25906019 |
| **Ders** | BGY203 / YBS223 — Nesne Tabanlı Programlama |
| **GitHub** | https://github.com/cemileakduman/25906019_CemileAkduman_HotelManagementSystem |

---

## Amaç

Otel işletmesinin temel rezervasyon ve konaklama akışını örnekleyen bir masaüstü uygulama geliştirmek. Odak yalnızca ekranlar değil; sınıf tasarımı, kapsülleme, kalıtım, polimorfizm, soyutlama, interface ve SOLID prensiplerinin kodda somut kullanılmasıdır.

---

## Temel özellikler ve uygulama modülleri

| Modül | İşlev |
|--------|--------|
| **Ana Sayfa (Dashboard)** | Toplam/müsait/dolu oda, doluluk oranı, müşteri, aktif rezervasyon, bugünkü giriş-çıkış; beklenen giriş ve aktif konaklama listeleri |
| **Oda Türü Yönetimi** | Standart/Deluxe/Suite vb. CRUD, arama ve sıralama |
| **Oda Yönetimi** | CRUD, durum/tür filtresi, arama; Rezerve/Dolu durumları yalnızca sistem tarafından atanır |
| **Müşteri Yönetimi** | CRUD, iletişim doğrulama, geçmiş görüntüleme, aktif kayıtta silme engeli |
| **Rezervasyon** | Müsait oda seçimi, ücret önizleme, oluşturma/iptal, filtre ve sıralama |
| **Giriş / Çıkış** | Onaylı rezervasyondan giriş; ek ücret; çıkış sonrası oda Müsait veya Bakımda |
| **Ödeme** | Kısmi/tam ödeme, kalan tutar, ödeme durumu |
| **Raporlama** | Tarih aralığı rezervasyonları; oda doluluk özeti; türe göre gelir (`GroupBy`) |

---

## Teknolojiler ve geliştirme ortamı

- **Dil:** C#
- **Çatı:** .NET 8 (Windows)
- **UI:** Windows Forms (WinForms)
- **IDE:** Visual Studio 2022 (veya `dotnet` CLI)
- **Veri:** Bellek içi `List<T>` (`HotelStore`); kalıcı veritabanı yok
- **Sürüm kontrolü:** Git / GitHub
- **Test:** xUnit (`HotelManagementSystem.Tests`)

---

## Başlangıç verisi ve ayarlar (SeedData)

Uygulama ilk açıldığında `Helpers/SeedData.cs` örnek kayıt yükler:

- **3 oda türü:** Standart, Deluxe, Suite  
- **6 oda:** 101, 102, 201, 202, 301 (Müsait/Rezerve); **302 Bakımda**  
- **4 müşteri:** Ayşe Yılmaz, Mehmet Demir, Zeynep Kara, Ali Çelik  
- **2 onaylı rezervasyon:** gelecek tarihli; ilgili odalar Rezerve  

Kayıtlar yalnızca bellek içindedir; uygulama kapanınca silinir. Ek yapılandırma dosyası gerekmez.

---

## Visual Studio ile açma ve çalıştırma

1. Depoyu klonlayın veya ZIP’i açın.  
2. Visual Studio 2022’de kökteki `HotelManagementSystem.sln` dosyasını açın.  
3. Başlangıç projesi: **HotelManagementSystem**.  
4. **F5** veya *Debug → Start Debugging* ile çalıştırın.  

CLI ile:

```powershell
cd HotelManagementSystem
dotnet run
```

Release derleme:

```powershell
dotnet build HotelManagementSystem.sln -c Release
```

---

## Proje klasör / dosya yapısı

```
25906019_CemileAkduman_HotelManagementSystem/
├── HotelManagementSystem.sln
├── HotelManagementSystem/           # WinForms uygulaması
│   ├── Forms/                       # UI (yalnızca sunum)
│   ├── Models/                      # Domain + enum’lar
│   ├── Interfaces/                  # Servis sözleşmeleri
│   ├── Services/                    # İş kuralları
│   ├── Pricing/                     # IPricingStrategy uygulamaları
│   ├── Data/                        # HotelStore (List<T>, DataChanged)
│   ├── Helpers/                     # SeedData, ListQueryHelper, UiLabels…
│   └── Program.cs                   # Bileşim (DI-lite)
├── HotelManagementSystem.Tests/     # xUnit iş kuralı testleri
├── docs/
│   ├── screenshots/                 # Ekran görüntüleri (01–14)
│   ├── rapor/                       # Proje_Raporu.md / Proje_Raporu.docx
│   ├── TestSenaryolari.md
│   └── TESLIM.md
└── README.md
```

**Kısa açıklama:** `Forms` kullanıcı arayüzü; `Services` iş kuralları; `Models` varlıklar; `Data` bellek içi koleksiyonlar; `docs` rapor ve görseller.

---

## Test çalıştırma

```powershell
dotnet test HotelManagementSystem.sln
```

Senaryo tablosu: [docs/TestSenaryolari.md](docs/TestSenaryolari.md)  
Son çalıştırma özeti: **17 başarılı / 0 başarısız**.

---

## Ekran görüntüleri

### Ana sayfa / navigasyon
![Ana sayfa / navigasyon](docs/screenshots/01_ana_sayfa.png)

Sekmelerle modüller arası gezinme. Ana sayfada metrik kartları ve günlük özet listeleri.

### Oda yönetimi
![Oda yönetimi](docs/screenshots/02_oda_yonetimi.png)

Oda listesi, arama, durum/tür filtresi ve sıralama. Durumlar Türkçe (Müsait, Dolu, Bakımda vb.).

### Oda türü yönetimi
![Oda türü yönetimi](docs/screenshots/03_oda_turu.png)

Oda türü ekleme, güncelleme, silme ile arama/sıralama ekranı (Standart, Deluxe, Suite).

### Müşteri yönetimi
![Müşteri yönetimi](docs/screenshots/04_musteri.png)

Müşteri CRUD; listede özet görünüm (`GetDisplayInfo`); seçili müşteri formu dolu.

### Müşteri geçmişi
![Müşteri geçmişi](docs/screenshots/05_musteri_gecmisi.png)

Seçili müşterinin rezervasyon ve konaklama geçmişi alt grid’de gösterilir.

### Silme engeli
![Silme engeli](docs/screenshots/06_silme_engeli.png)

Aktif rezervasyonlu müşteri silinmeye çalışılınca “Silme engeli” uyarısı.

### Rezervasyon
![Rezervasyon](docs/screenshots/07_rezervasyon.png)

Müşteri seçimi, tarih/konuk, müsait oda, ücret önizleme ve rezervasyon listesi.

### Giriş / Çıkış
![Giriş / Çıkış](docs/screenshots/08_checkin_checkout.png)

Onaylı rezervasyonlardan giriş; aktif konaklamada ek ücret ve çıkış (oda Müsait/Bakımda).

### Ödeme
![Ödeme](docs/screenshots/09_odeme.png)

Ödeme hedefi, tutar/yöntem/tarih; toplam, ödenen, kalan ve durum özeti.

### İptal engeli
![İptal engeli](docs/screenshots/10_iptal_engeli.png)

Giriş yapılmış rezervasyon iptal edilmeye çalışılınca “İptal engeli” uyarısı.

### Dashboard
![Dashboard](docs/screenshots/11_dashboard.png)

Canlı metrikler: oda sayıları, doluluk, müşteri, aktif rezervasyon, bugünkü giriş-çıkış.

### Rapor — tarih aralığı rezervasyonları
![Rapor tarih aralığı](docs/screenshots/12_rapor_tarih_araligi.png)

Seçilen tarih aralığındaki rezervasyon listesi; durumlar Türkçe.

### Rapor — oda doluluk
![Rapor doluluk](docs/screenshots/13_rapor_doluluk.png)

Oda durumuna göre adet ve yüzde oran özeti.

### Rapor — tür ve gelir
![Rapor tür gelir](docs/screenshots/14_rapor_tur_gelir.png)

Oda türüne göre oda/rezervasyon sayısı ve toplam gelir.

---

## Geliştirici bilgisi

- **Ad Soyad:** Cemile Akduman  
- **Okul numarası:** 25906019  
- **Repository:** https://github.com/cemileakduman/25906019_CemileAkduman_HotelManagementSystem
