# Rapor ekran açıklamaları

Şartname 6.1 madde 11 için görsel altı açıklamalar.

## Adım 1

Bu adımda ekran görüntüsü yok (yalnızca modeller ve iskelet).

## Adım 2

Bu adımda ekran görüntüsü yok (depo + servis katmanı; UI yok).

## Adım 3

### 01_ana_sayfa.png — Ana sayfa / navigasyon
TabControl ile modüller arası gezinme. Dashboard sekmesi canlı metrikleri gösterir.

### 02_oda_yonetimi.png — Oda yönetimi
Oda listesi, arama, durum/tür filtresi ve sıralama. CRUD işlemleri `IRoomService` üzerinden yapılır.

### 03_oda_turu.png — Oda türü yönetimi
Oda türü ekleme, güncelleme, silme ve arama/sıralama ekranı.

### 04_musteri.png — Müşteri yönetimi
Müşteri CRUD, iletişim doğrulama hatalarının MessageBox ile gösterimi; listede `GetDisplayInfo` kullanımı.

### 05_musteri_gecmisi.png — Müşteri geçmişi
Seçili müşterinin rezervasyon ve konaklama geçmişinin alt grid’de gösterilmesi.

### 06_silme_engeli.png — Silme engeli
Aktif rezervasyon/konaklama veya bağlı kayıt nedeniyle silme işleminin servis tarafından reddedilmesi ve kullanıcıya uyarı.

## Adım 4

> Görseller bu adımda alınmadı; sonda toplu eklenecek.

### 07_rezervasyon.png — Rezervasyon
Müşteri seçimi, tarih/konuk, müsait oda listesi, `CalculatePreview` ile ücret önizlemesi, oluşturma ve iptal.

### 08_checkin_checkout.png — Check-in / Check-out
Confirmed rezervasyondan check-in; aktif konaklamada ek ücret ve check-out; oda Available/Maintenance seçimi.

### 09_odeme.png — Ödeme
Rezervasyon/konaklama hedefi için ödeme kaydı; toplam, ödenen, kalan ve PaymentStatus.

### 10_iptal_engeli.png — İptal engeli
Check-in yapılmış rezervasyonun iptalinin servis tarafından reddedilmesi.

## Adım 5

> Görseller bu adımda alınmadı; sonda toplu eklenecek.

### 11_dashboard.png — Dashboard
Toplam/müsait/dolu oda, müşteri, aktif rezervasyon, bugünkü giriş-çıkış; `IDashboardService` + `IDataChangeNotifier`.

### 12_rapor_tarih_araligi.png — Tarih aralığı rezervasyonları
Seçilen tarih aralığında giriş yapan rezervasyonlar; LINQ filtre ve sıralama.

### 13_rapor_doluluk.png — Oda doluluk özeti
Oda durumuna göre `GroupBy`; adet ve yüzde oran.

### 14_rapor_tur_gelir.png — Tür dağılımı ve gelir
Oda türüne göre oda/rezervasyon sayısı ve toplam gelir (`GroupBy`).

## Adım 6

Rapor iskeleti: [Proje_Raporu.md](Proje_Raporu.md) §11. README kökünde aynı 01–14 görselleri gömülüdür. PNG’ler sonda toplu eklenecektir.
