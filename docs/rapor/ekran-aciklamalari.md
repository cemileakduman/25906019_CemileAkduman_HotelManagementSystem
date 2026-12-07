# Rapor ekran açıklamaları

Şartname 6.1 madde 11 için görsel altı açıklamalar.

## Adım 1

Bu adımda ekran görüntüsü yok (yalnızca modeller ve iskelet).

## Adım 2

Bu adımda ekran görüntüsü yok (depo + servis katmanı; UI yok).

## Adım 3

### 01_ana_sayfa.png — Ana sayfa / navigasyon
TabControl ile modüller arası gezinme. Dashboard bu adımda yer tutucu metin gösterir; sayılar Adım 5’te eklenecektir.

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
