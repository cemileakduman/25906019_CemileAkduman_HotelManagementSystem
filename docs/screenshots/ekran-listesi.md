# Ekran görüntüsü listesi

## Adım 1 — İskelet + modeller

Bu adımda yalnızca domain modelleri ve boş ana form kabuğu eklendi. **Alınacak ekran görüntüsü yok.**

| Dosya adı | Ekran / şartname | Beklenen veri/durum | Mesaj |
|-----------|------------------|---------------------|-------|
| _(yok)_ | — | UI modülleri Adım 3+ | — |

## Adım 2 — Depo, servisler ve iş kuralları

Bu adımda yalnızca `HotelStore`, interface’ler, pricing ve servis katmanı eklendi. **Alınacak ekran görüntüsü yok.**

| Dosya adı | Ekran / şartname | Beklenen veri/durum | Mesaj |
|-----------|------------------|---------------------|-------|
| _(yok)_ | — | Forms/UI Adım 3+ | — |

## Adım 3 — Ana form, oda, oda türü ve müşteri ekranları

| Dosya adı | Ekran / şartname | Beklenen veri/durum | Mesaj |
|-----------|------------------|---------------------|-------|
| `01_ana_sayfa.png` | Ana sayfa / navigasyon (2.2 Dashboard yer tutucu) | TabControl: Dashboard, Oda Türleri, Odalar, Müşteriler görünür; Dashboard’da sabit sayı yok | — |
| `02_oda_yonetimi.png` | Oda Yönetimi (4.1) | Seed odalar listelenir; arama/filtre alanları görünür; en az bir oda Bakımda (302) | — |
| `03_oda_turu.png` | Oda Türü Yönetimi (4.1) | Standart, Deluxe, Suite listede | — |
| `04_musteri.png` | Müşteri Yönetimi (4.2) | Seed müşteriler; arama kutusu; GetDisplayInfo sütunu | — |
| `05_musteri_gecmisi.png` | Müşteri geçmişi (4.2) | Aktif rezervasyonu olan müşteri seçili; alt grid’de rezervasyon satırları | — |
| `06_silme_engeli.png` | Silme engeli uyarısı (4.1 / 4.2) | Aktif rezervasyonlu müşteri veya oda / bağlı tür silinmeye çalışılır; MessageBox uyarısı | `Silme engeli` başlıklı uyarı |

## Adım 4 — Rezervasyon, check-in/out ve ödeme

> Not: Bu adımda ekran görüntüleri henüz alınmadı; görseller proje sonunda toplu alınacak.

| Dosya adı | Ekran / şartname | Beklenen veri/durum | Mesaj |
|-----------|------------------|---------------------|-------|
| `07_rezervasyon.png` | Rezervasyon (4.3) | Müşteri ComboBox (`GetDisplayInfo`), müsait odalar, ücret önizleme, rezervasyon listesi | Başarılı oluşturma veya iş kuralı hatası |
| `08_checkin_checkout.png` | Check-in / Check-out (4.4) | Confirmed listesi + aktif Stay; ek ücret ve check-out özeti | Check-in/out başarı veya uyarı |
| `09_odeme.png` | Ödeme (4.5) | Hedef seçimi, tutar/yöntem/tarih, toplam-ödenen-kalan | Ödeme kaydı / tutar &lt; 0 reddi |
| `10_iptal_engeli.png` | Rezervasyon iptal engeli (4.3) | CheckedIn rezervasyon iptali denemesi | `İptal engeli` MessageBox |

## Adım 5 — Dashboard, raporlama ve filtreleme

> Not: Bu adımda ekran görüntüleri henüz alınmadı; görseller proje sonunda toplu alınacak.

| Dosya adı | Ekran / şartname | Beklenen veri/durum | Mesaj |
|-----------|------------------|---------------------|-------|
| `11_dashboard.png` | Dashboard (4.6) | Altı metrik koleksiyondan; seed sonrası toplam oda/müşteri/aktif rezervasyon dolu | — |
| `12_rapor_tarih_araligi.png` | Rapor 1 (4.6) | Tarih aralığına göre rezervasyon listesi, giriş tarihine sıralı | Geçersiz aralıkta hata MessageBox |
| `13_rapor_doluluk.png` | Rapor 2 (4.6) | Oda durumuna göre GroupBy; sayı ve oran | — |
| `14_rapor_tur_gelir.png` | Rapor 3 (4.6) | Oda türüne göre dağılım ve gelir (GroupBy) | — |

## Adım 6 — Dokümantasyon

Ekran görüntüleri (01–14) README ve `Proje_Raporu.md` içinde gömülü yer tutucu olarak eklendi. PNG dosyaları henüz yoksa kırık görsel beklenen durumdur; görseller toplu alındığında `docs/screenshots/` altına bu adlarla kaydedilip kontrol edilmelidir.
