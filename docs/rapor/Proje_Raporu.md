# Proje Raporu — Otel Rezervasyon ve Yönetim Sistemi

> Bu dosya şartname 6.1 iskeletidir. PDF/DOCX’e dönüştürülüp ekran görüntüleri eklenecektir.

---

## 1. Kapak

| Alan | Değer |
|------|--------|
| Ders kodu / adı | BGY203 / YBS223 — Nesne Tabanlı Programlama |
| Proje adı | Otel Rezervasyon ve Yönetim Sistemi |
| Öğrenci | [AD SOYAD] |
| Okul numarası | [OKUL NO] |
| Teslim tarihi | 20.12.2026 |
| Öğretim elemanı | Dr. Öğr. Üyesi Tohid YOUSEFİ |

---

## 2. Amaç, kapsam ve kullanıcı senaryoları

**Amaç:** Otel süreçlerini (oda, müşteri, rezervasyon, check-in/out, ödeme, rapor) WinForms ile yönetmek; OOP ve SOLID’i kodda göstermek.

**Kapsam:** Bellek içi `List<T>`; çevrim içi ödeme / kanal yöneticisi / e-fatura yok.

**Örnek senaryolar:**
1. Yeni oda/müşteri kaydı → rezervasyon → check-in → ek ücret → ödeme → check-out  
2. Çakışan tarih veya kapasite aşımında işlemin reddi  
3. Aktif rezervasyonlu müşteri/oda silme engeli  
4. Dashboard ve üç rapor ile özet izleme  

---

## 3. Geliştirme ortamı ve teknolojiler

- C# / .NET 8 Windows / WinForms / Visual Studio 2022  
- Generic koleksiyonlar (`List<T>`), LINQ, xUnit, Git/GitHub  
- Kalıcı DB yok; `SeedData` ile açılış örnekleri  

---

## 4. Sistem mimarisi ve klasör yapısı

Katmanlar: **Forms (UI)** → **Services (iş kuralı)** → **Interfaces** ← **Data/HotelStore**  
Pricing stratejileri servise enjekte edilir (`IPricingStrategy`).  
Olay: `HotelStore` → `IDataChangeNotifier.DataChanged` → Dashboard.

Klasörler: `Forms/`, `Models/`, `Interfaces/`, `Services/`, `Pricing/`, `Data/`, `Helpers/`, `HotelManagementSystem.Tests/`.

---

## 5. Uygulama sınıflarının tasarımı

| Sınıf | Öne çıkan özellikler |
|--------|----------------------|
| `Person` (abstract) | Id, Ad, Soyad, Telefon, Email; `GetDisplayInfo()` |
| `Customer` | PassportOrIdentityNo; `GetDisplayInfo` override |
| `Room` / `RoomType` | Kapasite, ücret, durum |
| `Reservation` / `Stay` / `Payment` | Tarih, tutar, status; Stay.ExtraCharges ≥ 0 |
| `HotelStore` | `List<T>` + CRUD + DataChanged |
| Servisler | Room, Customer, Reservation, Stay, Payment, Dashboard, Report |

İlişkiler: Customer–Reservation–Room; Reservation–Stay; Reservation/Stay–Payment.

---

## 6. Sınıfların görevleri

- **Forms:** yalnızca UI ve MessageBox; interface çağrıları  
- **Services:** iş kuralları (çakışma, iptal, check-in/out, ödeme)  
- **HotelStore:** koleksiyon ve bildirim  
- **Pricing:** ücret hesabı (OCP)  
- **Helpers:** SeedData, ListQueryHelper, ActiveRecordRules  

---

## 7. OOP ilkelerinin uygulanması

| İlke | Örnek |
|------|--------|
| Kapsülleme | `Models/Room.cs`, `Payment.cs` — private alan + doğrulamalı property |
| Kalıtım | `Models/Person.cs` → `Models/Customer.cs` |
| Polimorfizm | `Person.GetDisplayInfo()`; `Customer` override; müşteri ComboBox/grid (`CustomerManagementControl`, `ReservationControl`) |
| Soyutlama | abstract `Person` + abstract metot |
| Interface | `IRoomService`, `IReservationService`, `ICustomerService`, `IPaymentService`, `IStayService`, `IPricingStrategy`, `IDataChangeNotifier` |

---

## 8. SOLID prensipleri

| Prensip | Örnek |
|---------|--------|
| **S** | Form ≠ Service ≠ Store |
| **O** | `IPricingStrategy` + `StandardPricingStrategy` / `WeekendPricingStrategy` |
| **L** | `Customer` her yerde `Person` yerine kullanılabilir (`GetDisplayInfo`) |
| **I** | Küçük arayüzler; `IStayService` rezervasyon arayüzünden ayrı |
| **D** | Formlar interface görür; Dashboard `IDataChangeNotifier` kullanır (somut `HotelStore` değil) |

---

## 9. Koleksiyon yönetimi

- `Data/HotelStore.cs`: RoomTypes, Rooms, Customers, Reservations, Stays, Payments  
- Add/Update/Remove/Find + `NotifyChanged`  
- Tutarlılık servislerde (ör. Create → Confirmed + Reserved; Cancel → Cancelled + Available)  

---

## 10. Filtreleme ve raporlama (en az 3 örnek)

1. **`Helpers/ListQueryHelper.cs`:** rezervasyon arama, durum filtresi, tarih/tutar sıralama  
2. **`Services/ReportService.cs`:** tarih aralığı; oda durumu `GroupBy`; tür geliri `GroupBy`  
3. **`Services/DashboardService.cs`:** altı metrik LINQ ile koleksiyondan  

---

## 11. Uygulama modülleri ve ekran görüntüleri

Her görsel altına kısa açıklama (şartname 6.1 §11). Dosya adları `docs/screenshots/ekran-listesi.md` ile aynıdır. Görseller henüz yoksa yer tutucu bırakılmıştır.

### 01_ana_sayfa.png — Ana sayfa / navigasyon
![01](../screenshots/01_ana_sayfa.png)  
*Açıklama:* TabControl ile modüller arası gezinme.

### 02_oda_yonetimi.png — Oda yönetimi
![02](../screenshots/02_oda_yonetimi.png)  
*Açıklama:* CRUD, arama/filtre; 302 Bakımda.

### 03_oda_turu.png — Oda türü
![03](../screenshots/03_oda_turu.png)  
*Açıklama:* Tür CRUD ve sıralama.

### 04_musteri.png — Müşteri
![04](../screenshots/04_musteri.png)  
*Açıklama:* CRUD ve `GetDisplayInfo`.

### 05_musteri_gecmisi.png — Müşteri geçmişi
![05](../screenshots/05_musteri_gecmisi.png)  
*Açıklama:* Seçili müşteri rezervasyon/konaklama geçmişi.

### 06_silme_engeli.png — Silme engeli
![06](../screenshots/06_silme_engeli.png)  
*Açıklama:* Aktif kayıtta MessageBox uyarısı.

### 07_rezervasyon.png — Rezervasyon
![07](../screenshots/07_rezervasyon.png)  
*Açıklama:* Müsait oda ve ücret önizleme.

### 08_checkin_checkout.png — Check-in/out
![08](../screenshots/08_checkin_checkout.png)  
*Açıklama:* Check-in, ek ücret, check-out özeti.

### 09_odeme.png — Ödeme
![09](../screenshots/09_odeme.png)  
*Açıklama:* Kısmi/tam ödeme ve kalan tutar.

### 10_iptal_engeli.png — İptal engeli
![10](../screenshots/10_iptal_engeli.png)  
*Açıklama:* CheckedIn iptalinin reddi.

### 11_dashboard.png — Dashboard
![11](../screenshots/11_dashboard.png)  
*Açıklama:* Altı canlı metrik.

### 12_rapor_tarih_araligi.png — Rapor 1
![12](../screenshots/12_rapor_tarih_araligi.png)  
*Açıklama:* Tarih aralığı rezervasyonları.

### 13_rapor_doluluk.png — Rapor 2
![13](../screenshots/13_rapor_doluluk.png)  
*Açıklama:* Duruma göre doluluk `GroupBy`.

### 14_rapor_tur_gelir.png — Rapor 3
![14](../screenshots/14_rapor_tur_gelir.png)  
*Açıklama:* Türe göre gelir `GroupBy`.

---

## 12. Test senaryoları

Kaynak: [docs/TestSenaryolari.md](../TestSenaryolari.md) — `dotnet test`: **17 Pass / 0 Fail**.

| Kod | Senaryo | Ön koşul / girdi | Beklenen | Gerçekleşen |
|-----|---------|------------------|----------|-------------|
| TS-01 | Geçersiz tarih | çıkış ≤ giriş | Red | Pass |
| TS-02a | Çakışma | aynı oda, kesişen tarihler | Red | Pass |
| TS-02b | Cancelled hariç | iptal sonrası aynı tarihler | Yeni Confirmed | Pass |
| TS-03 | Kapasite | konuk > kapasite | Red | Pass |
| TS-04a | Geçerli (Standard) | 2 gece × 1000 | Confirmed + Reserved | Pass |
| TS-04b | Weekend | Cuma gecesi × 1.20 | Doğru tutar | Pass |
| TS-05a | Check-in | Confirmed | Stay Active, Occupied | Pass |
| TS-05b | Check-out | Active Stay | Completed, Available | Pass |
| TS-05c | Check-out Maintenance | Maintenance seçimi | Oda Maintenance | Pass |
| TS-06a | Kısmi ödeme | 800 / 2000 | Partial, kalan 1200 | Pass |
| TS-06b | Tam ödeme | 2000 / 2000 | Paid, kalan 0 | Pass |
| TS-06c | Negatif tutar | Amount &lt; 0 | Red | Pass |
| EK-01 | Silme engeli | Aktif rezervasyon | Oda/müşteri silinemez | Pass |

---

## 13. Karşılaşılan sorunlar ve çözümleri

1. **TFM uyumsuzluğu:** Test projesi ilk `net8.0` iken ana proje `net8.0-windows` olduğu için referans eklenemedi. Çözüm: test TFM’ini `net8.0-windows` yapmak. Class library’ye taşıma gerekmedi.  
2. **DataChanged ve DIP:** Dashboard’a somut `HotelStore` vermek üst katmanı veri sınıfına bağlardı. Çözüm: `IDataChangeNotifier`; `HotelStore` uygular, Dashboard yalnızca arayüze abone olur.  
3. **WinExe + test referansı:** Adım 5.5’te WinForms `Program.cs` içeren exe’e referans endişesi vardı; doğru TFM ile xUnit projesi DLL’e bağlanıp 17 test geçti, `Main` çalıştırılmadı.

---

## 14. Sonuç ve kısa öz değerlendirme

Proje şartnamedeki modülleri, OOP/SOLID beklentilerini, koleksiyon tabanlı iş kurallarını ve UI’sız testleri karşılayacak şekilde tamamlandı. Bellek içi tasarım bilinçli bir sınırdır. Geliştirme süreci anlamlı commit’lerle GitHub’da izlenebilir olmalıdır.

---

## 15. GitHub repository bağlantısı

https://github.com/cemileakduman/25906019_CemileAkduman_HotelManagementSystem
