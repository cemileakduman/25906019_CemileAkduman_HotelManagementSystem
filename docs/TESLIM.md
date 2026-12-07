# Teslim (ALMS ZIP) kontrol listesi

Şartname bölüm **7, 8, 11**. ZIP oluşturulmadan önce bu listeyi işaretleyin.

## ZIP adı

`[OKUL NO]_[AdSoyad]_HotelManagementSystem.zip`  
Örnek format: `25906019_CemileAkduman_HotelManagementSystem.zip`

## Klasör yapısı

```
[OKUL NO]_[AdSoyad]_HotelManagementSystem.zip
├── 01_SourceCode/
│   ├── HotelManagementSystem.sln
│   ├── HotelManagementSystem/
│   └── HotelManagementSystem.Tests/
├── 02_Application/
│   └── Release/          # net8.0-windows Release çıktısı
├── 03_Report/
│   └── Proje_Raporu.pdf  # veya .docx (Markdown'dan üretin)
├── 04_GitHub/
│   └── Repository_Link.txt
└── README.md
```

## Adımlar

### 1) Release build → 02_Application

```powershell
dotnet build HotelManagementSystem.sln -c Release
```

Çıktı klasörü (yaklaşık):

`HotelManagementSystem\bin\Release\net8.0-windows\`

Bu içeriği ZIP içindeki `02_Application/Release/` altına kopyalayın.  
Not: Proje `.gitignore` içinde `Release/` vardır; teslim ZIP’ine elle konur, repo’ya commit zorunlu değildir.

### 2) Kaynak → 01_SourceCode

Solution, `HotelManagementSystem/` ve `HotelManagementSystem.Tests/` klasörlerini kopyalayın.  
`bin/`, `obj/`, `.vs/` kopyalamayın.

### 3) Rapor → 03_Report

`docs/rapor/Proje_Raporu.md` içeriğini PDF veya DOCX’e çevirin; ekran görüntülerini ekleyin.  
Dosyayı `03_Report/Proje_Raporu.pdf` (veya `.docx`) olarak koyun.

### 4) GitHub → 04_GitHub

`04_GitHub/Repository_Link.txt` örneği:

```
https://github.com/cemileakduman/25906019_CemileAkduman_HotelManagementSystem
```

### 5) Kök README

ZIP kökünde `README.md` olsun (repo kökündeki ile aynı; ekran görüntüleri gömülü).

## Teslim öncesi kontrol

- [ ] GitHub repo **PRIVATE**
- [ ] Collaborator: **tohid.yousefi**
- [ ] En az **5 anlamlı commit** geçmişi
- [ ] README kökte ve ekran görüntüleri `![...](docs/screenshots/...)` ile görünür (01–14 dosyaları mevcut)
- [ ] Raporda da aynı görseller + alt açıklamalar
- [ ] `dotnet test` yeşil (17 Pass)
- [ ] Uygulama Release’ten açılıyor
- [ ] `[AD SOYAD]` / `[OKUL NO]` yer tutucuları dolduruldu
- [ ] Tek ZIP ALMS’e yüklendi
