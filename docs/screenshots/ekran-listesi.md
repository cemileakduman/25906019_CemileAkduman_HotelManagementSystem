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
