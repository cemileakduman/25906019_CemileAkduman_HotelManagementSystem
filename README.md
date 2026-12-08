# Otel Rezervasyon ve Yönetim Sistemi

**Hotel Reservation and Management System**

C#, OOP ve SOLID ilkeleriyle geliştirilmiş; oda, müşteri, rezervasyon, giriş-çıkış, ücretlendirme ve raporlama süreçlerini kapsayan modüler Windows Forms uygulaması.

**Geliştirici:** [AD SOYAD] · Okul No: [OKUL NO]  
**Ders:** BGY203 / YBS223 — Nesne Tabanlı Programlama  
**GitHub:** https://github.com/cemileakduman/25906019_CemileAkduman_HotelManagementSystem

---

## Amaç

Otel işletmesinin temel rezervasyon ve konaklama akışını örnekleyen bir masaüstü uygulama geliştirmek. Odak yalnızca ekranlar değil; sınıf tasarımı, kapsülleme, kalıtım, polimorfizm, soyutlama, interface ve SOLID prensiplerinin kodda somut kullanılmasıdır.

---

## Temel özellikler ve modüller

| Modül | İşlev |
|--------|--------|
| **Dashboard** | Toplam/müsait/dolu oda, müşteri, aktif rezervasyon, bugünkü giriş-çıkış (koleksiyondan canlı) |
| **Oda Türü Yönetimi** | Standart/Deluxe/Suite vb. CRUD, arama/sıralama |
| **Oda Yönetimi** | CRUD, durum/tür filtre, arama; Reserved/Occupied yalnızca sistem |
| **Müşteri Yönetimi** | CRUD, doğrulama, geçmiş, aktif kayıtta silme engeli |
| **Rezervasyon** | Müsait oda, ücret önizleme, oluşturma/iptal, filtre/sıralama |
| **Check-in / Check-out** | Confirmed→Occupied; ek ücret; Available/Maintenance |
| **Ödeme** | Kısmi/tam ödeme, kalan tutar, PaymentStatus |
| **Raporlama** | Tarih aralığı rezervasyonları; doluluk; türe göre gelir (`GroupBy`) |

---

## Teknolojiler ve ortam

- **Dil:** C#
- **Çatı:** .NET 8 (Windows)
- **UI:** Windows Forms (WinForms)
- **IDE:** Visual Studio 2022 (veya `dotnet` CLI)
- **Veri:** Bellek içi `List<T>` (`HotelStore`); kalıcı veritabanı yok
- **Sürüm kontrolü:** Git / GitHub
- **Test:** xUnit (`HotelManagementSystem.Tests`)

---

## Başlangıç verisi (SeedData)

Uygulama açıldığında `Helpers/SeedData.cs` örnek kayıt yükler:

- **3 oda türü:** Standart, Deluxe, Suite
- **6 oda:** 101, 102, 201, 202, 301 (Available/Reserved); **302 Maintenance**
- **4 müşteri:** Ayşe Yılmaz, Mehmet Demir, Zeynep Kara, Ali Çelik
- **2 Confirmed rezervasyon:** gelecek tarihli; ilgili odalar Reserved

Kayıtlar yalnızca bellek içindedir; uygulama kapanınca silinir. Dosya/DB kalıcılığı yoktur.

---

## Visual Studio ile açma ve çalıştırma

1. Depoyu klonlayın veya ZIP’i açın.
2. Visual Studio 2022’de `HotelManagementSystem.sln` dosyasını açın.
3. Başlangıç projesi: **HotelManagementSystem**.
4. **F5** veya *Debug → Start Debugging* ile çalıştırın.
5. Alternatif CLI:

```powershell
cd HotelManagementSystem
dotnet run
```

---

## Proje klasör / dosya yapısı

```
25906019_CemileAkduman_HotelManagementSystem/
├── HotelManagementSystem.sln
├── HotelManagementSystem/           # WinForms uygulaması
│   ├── Forms/                       # UI (yalnızca sunum)
│   ├── Models/                      # Domain + enum’lar
│   ├── Interfaces/                  # İnce servis sözleşmeleri
│   ├── Services/                    # İş kuralları
│   ├── Pricing/                     # IPricingStrategy uygulamaları
│   ├── Data/                        # HotelStore (List<T>, DataChanged)
│   ├── Helpers/                     # SeedData, ListQueryHelper, ActiveRecordRules
│   └── Program.cs                   # DI-lite bileşim
├── HotelManagementSystem.Tests/     # xUnit iş kuralı testleri
├── docs/
│   ├── screenshots/                 # Ekran görüntüleri + ekran-listesi.md
│   ├── rapor/                       # Proje_Raporu.md, ekran-aciklamalari.md
│   ├── TestSenaryolari.md
│   └── TESLIM.md                    # ZIP / ALMS kontrol listesi
└── README.md
```

---

## Test çalıştırma

```powershell
dotnet test HotelManagementSystem.sln
```

Senaryo tablosu: [docs/TestSenaryolari.md](docs/TestSenaryolari.md)  
Son çalıştırma özeti: **17 başarılı / 0 başarısız**.

---

## Ekran görüntüleri

Güncel arayüz (Türkçe etiketler, modern ana sayfa). Liste: [docs/screenshots/ekran-listesi.md](docs/screenshots/ekran-listesi.md).

Yenilemek için:

```powershell
dotnet build HotelManagementSystem\HotelManagementSystem.csproj -c Debug
.\HotelManagementSystem\bin\Debug\net8.0-windows\HotelManagementSystem.exe --capture-screenshots docs\screenshots
```

### Ana sayfa / navigasyon
![Ana sayfa / navigasyon](docs/screenshots/01_ana_sayfa.png)

### Oda yönetimi
![Oda yönetimi](docs/screenshots/02_oda_yonetimi.png)

### Oda türü yönetimi
![Oda türü yönetimi](docs/screenshots/03_oda_turu.png)

### Müşteri yönetimi
![Müşteri yönetimi](docs/screenshots/04_musteri.png)

### Müşteri geçmişi
![Müşteri geçmişi](docs/screenshots/05_musteri_gecmisi.png)

### Silme engeli
![Silme engeli](docs/screenshots/06_silme_engeli.png)

### Rezervasyon
![Rezervasyon](docs/screenshots/07_rezervasyon.png)

### Check-in / Check-out
![Check-in / Check-out](docs/screenshots/08_checkin_checkout.png)

### Ödeme
![Ödeme](docs/screenshots/09_odeme.png)

### İptal engeli
![İptal engeli](docs/screenshots/10_iptal_engeli.png)

### Dashboard
![Dashboard](docs/screenshots/11_dashboard.png)

### Rapor — tarih aralığı rezervasyonları
![Rapor tarih aralığı](docs/screenshots/12_rapor_tarih_araligi.png)

### Rapor — oda doluluk
![Rapor doluluk](docs/screenshots/13_rapor_doluluk.png)

### Rapor — tür ve gelir
![Rapor tür gelir](docs/screenshots/14_rapor_tur_gelir.png)

---

## Geliştirici bilgisi

- **Ad Soyad:** [AD SOYAD]
- **Okul numarası:** [OKUL NO]
- **Repository:** https://github.com/cemileakduman/25906019_CemileAkduman_HotelManagementSystem

---

## Ek kaynaklar

Yok.
