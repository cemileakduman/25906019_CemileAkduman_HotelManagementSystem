# Test Senaryoları

Şartname **6.1 madde 12**. Testler UI’sız xUnit projesi (`HotelManagementSystem.Tests`) ile çalıştırılır. Her senaryo taze `HotelStore` kullanır (`SeedData` yok).

**Özet (`dotnet test`):** Başarılı **17** · Başarısız **0** · Atlanan **0**

| Kod | Senaryo | Ön koşul / girdi | Beklenen sonuç | Gerçekleşen sonuç |
|-----|---------|------------------|----------------|-------------------|
| TS-01 | Geçersiz tarih | Çıkış = giriş veya çıkış &lt; giriş | Rezervasyon reddedilir; kayıt eklenmez | **Pass** (`TS01_InvalidDates_equal_*`, `TS01_InvalidDates_before_*`) |
| TS-02a | Çakışan rezervasyon | Aynı oda, kesişen tarihler, ilk rezervasyon Confirmed | İkinci rezervasyon reddedilir | **Pass** (`TS02_OverlappingReservation_Rejected`) |
| TS-02b | Cancelled çakışma yaratmaz | İlk rezervasyon iptal (Cancelled), aynı tarihler yeniden | Yeni rezervasyon Confirmed; oda Reserved | **Pass** (`TS02_CancelledReservation_DoesNotBlockOverlap`) |
| TS-03 | Kapasite aşımı | Konuk sayısı &gt; oda kapasitesi (3 &gt; 2) | Rezervasyon reddedilir | **Pass** (`TS03_CapacityExceeded_ReservationRejected`) |
| TS-04a | Geçerli rezervasyon (Standard) | Uygun oda, 2 gece, StandardPricing | Confirmed; oda Reserved; toplam = 2 × 1000 | **Pass** (`TS04_ValidReservation_StandardPricing_*`) |
| TS-04b | Geçerli rezervasyon (Weekend) | Cuma gecesi, WeekendPricing | Confirmed; toplam = 1000 × 1.20 | **Pass** (`TS04_ValidReservation_WeekendPricing_*`) |
| TS-05a | Check-in | Confirmed rezervasyon | Stay Active; rezervasyon CheckedIn; oda Occupied | **Pass** (`TS05_CheckIn_CreatesActiveStay_*`) |
| TS-05b | Check-out (Available) | Aktif Stay | Stay Completed; rezervasyon CheckedOut; oda Available | **Pass** (`TS05_CheckOut_CompletesStay_*`) |
| TS-05c | Check-out (Maintenance) | Aktif Stay, Maintenance seçimi | Oda Maintenance; Stay Completed | **Pass** (`TS05_CheckOut_CanSetRoomMaintenance`) |
| TS-06a | Kısmi ödeme | Toplam 2000, ödeme 800 | PaymentStatus Partial; kalan 1200 | **Pass** (`TS06_PartialPayment_*`) |
| TS-06b | Tam ödeme | Toplam 2000, ödeme 2000 | PaymentStatus Paid; kalan 0 | **Pass** (`TS06_FullPayment_*`) |
| TS-06c | Negatif tutar | Amount &lt; 0 | Ödeme reddedilir; kayıt yok | **Pass** (`TS06_NegativeAmount_Rejected`) |
| EK-01 | Aktif kayıt silme engeli | Confirmed rezervasyonlu oda/müşteri | Silme reddedilir | **Pass** (`ActiveReservation_Room/CustomerCannotBeDeleted`) |

## Notlar

- Check-out sonrası konaklama durumu modelde `StayStatus.Completed` (enum’da ayrı `CheckedOut` yok); rezervasyon durumu `ReservationStatus.CheckedOut`.
- WinForms `Program.cs` testleri engellemedi; test projesi `net8.0-windows` hedefliyor ve ana projeye referans veriyor (class library taşıması gerekmedi).
