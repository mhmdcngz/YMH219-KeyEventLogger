# YMH219-KeyEventLogger

Windows Forms ile yazılmış eğitsel bir **tuş olayı kaydedici**. Uygulamanın **kendi penceresi odaktayken** basılan tuşları olay türü (KeyDown / KeyUp / KeyPress) ve zamanıyla birlikte listeler. Kayıt başlatılıp durdurulabilir, ekran temizlenebilir ve kayıtlar `.txt` dosyasına kaydedilebilir. Toplam tuş sayısını ve en sık basılan tuşu da gösterir.

Fırat Üniversitesi, Nesne Tabanlı Programlama (YMH 219) dersi, ek uygulama ödevi (Ödev 4 – Key Event Logger).

> **Güvenlik sınırı:** Uygulama yalnızca kendi penceresine gelen klavye olaylarını dinler. Global keyboard hook, arka planda gizli çalışma, Windows açılışında otomatik başlama, başka uygulamalardan veri toplama ve ağ üzerinden veri gönderme **yoktur**. Pencere odakta değilken hiçbir tuş kaydedilmez.

![Kayıt sırasında uygulama](docs/ekran-kayit.png)

## Kullanılan Teknolojiler

- **Dil:** C#
- **Platform:** .NET 10 (`net10.0-windows`)
- **Arayüz:** Windows Forms
- **Geliştirme ortamı:** Visual Studio 2026
- **Sürüm kontrolü:** Git / GitHub

## Kurulum ve Çalıştırma

### Gereksinimler

- Windows 10 veya 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (veya daha yeni bir SDK)
- Visual Studio ile açmak için: Visual Studio 2026, **.NET masaüstü geliştirme** iş yükü

### Visual Studio ile

1. Depoyu klonlayın:
   ```powershell
   git clone https://github.com/mhmdcngz/YMH219-KeyEventLogger.git
   ```
2. `YMH219-KeyEventLogger.slnx` dosyasını Visual Studio ile açın.
3. **F5** ile derleyip çalıştırın.

### Komut satırı ile

```powershell
cd YMH219-KeyEventLogger
dotnet run
```

## Özellikler

- **Tuş kaydı:** Pencere aktifken basılan her tuş, tarih-saat (salise hassasiyetinde) ve olay türüyle listeye eklenir.
  Örnek satır: `[28.11.2026 14:05:31.42] KeyDown  A`
- **Olay seçimi:** KeyDown, KeyUp ve KeyPress olaylarından hangilerinin kaydedileceği onay kutularıyla seçilir.
  - *KeyDown / KeyUp:* Fiziksel tuşun adı (`A`, `Enter`, `ShiftKey`, `F5`…)
  - *KeyPress:* Üretilen karakter (`a`, `A`, `ş`, `?`…); boşluk, Enter gibi görünmez karakterler adıyla yazılır.
- **Başlat / Durdur:** Kayıt yalnızca Başlat'a basıldıktan sonra yapılır. Aynı anda yalnızca uygun buton aktiftir.
- **Kayıt durumu göstergesi:** Üstteki gösterge kayıt açıkken yeşil **● Kayıt AÇIK**, kapalıyken kırmızı **● Kayıt KAPALI** olur.
- **Temizle:** Onay alındıktan sonra ekrandaki kayıtları ve istatistikleri sıfırlar.
- **Dosyaya kaydet:** Kayıtlar, başlık bilgisiyle birlikte seçilen konuma UTF-8 `.txt` dosyası olarak yazılır. Önerilen dosya adı tarih-saat içerir (`tus-kayitlari_20261128_143015.txt`).
- **İstatistik:** Toplam tuş basışı ve en sık basılan tuş anlık olarak güncellenir.
- **Hata yönetimi:** Yazma izni olmayan klasör veya başka programda açık dosya gibi durumlarda uygulama çökmez, açıklayıcı bir hata mesajı gösterir.

![Kayıtların .txt dosyasına kaydedilmesi](docs/ekran-kaydet.png)

## Proje Yapısı

Arayüz, kayıt mantığı ve dosya işlemleri ayrı sınıflara bölünmüştür:

| Dosya | Görevi |
|---|---|
| `KeyLogEntry.cs` | Tek bir tuş kaydı (zaman, olay türü, tuş adı) ve kayıt satırı formatı (`ToString`). `KeyEventType` enum'u da buradadır. |
| `KeyLogger.cs` | Kayıt listesini tutar; başlat/durdur durumu, ekleme, temizleme ve istatistik hesapları. |
| `LogFileWriter.cs` | Kayıtları `StreamWriter` ile `.txt` dosyasına yazar, dosya hatalarını yakalar. |
| `MainForm.cs` | Arayüz: buton ve klavye olaylarını alır, ilgili sınıflara iletir, ekranı günceller. |
| `MainForm.Designer.cs` | Visual Studio tasarımcısının oluşturduğu arayüz kodu. |
| `Program.cs` | Uygulamanın giriş noktası. |

### Dikkat edilen WinForms ayrıntıları

- **`KeyPreview = true`:** Odak liste kutusundayken bile tuş olaylarını önce form yakalar.
- **Odak yönetimi:** Bir butona tıklandıktan sonra odak liste kutusuna geri verilir. Böylece Space/Enter butona tekrar basmaz ve kayıt yanlışlıkla durmaz.
- **Tab tuşu:** Windows Tab'ı odak değiştirme komutu olarak işlediği için `PreviewKeyDown` içinde `IsInputKey = true` yapılarak Tab da kaydedilir.

## Bilinen Sınırlamalar

- **Yalnızca kendi penceresi:** Uygulama arka plandayken veya başka bir pencere odaktayken tuş kaydı yapılmaz (bu bir güvenlik tercihidir).
- **Sistem kısayolları:** Alt+Tab, Ctrl+Alt+Del gibi Windows'un kendisinin işlediği kısayollar uygulamaya ulaşmaz.
- **Türkçe karakterlerde tuş adları:** KeyDown/KeyUp, `Keys` adlarını kullanır. Bu yüzden `ş`, `ğ`, `ü` gibi tuşlar `Oem1`, `OemOpenBrackets` gibi görünür. Karakterin kendisi KeyPress satırında doğru gösterilir.
- **İstatistikler KeyDown'a dayanır:** Toplam ve en sık tuş, KeyDown kayıtlarından hesaplanır. KeyDown onay kutusu kapalıyken istatistikler güncellenmez.
- **Basılı tutma:** Bir tuş basılı tutulduğunda Windows'un otomatik tekrarı nedeniyle birden fazla KeyDown kaydı oluşur ve istatistiğe ayrı ayrı sayılır.
- **Kalıcılık:** Kayıtlar bellekte tutulur. `.txt` olarak kaydedilmeden program kapatılırsa kayıtlar kaybolur.
- **Filtreleme yok:** Föyde isteğe bağlı olan tarih/saat aralığına göre filtreleme eklenmemiştir.
- **Platform:** Windows Forms kullandığı için yalnızca Windows'ta çalışır.

## Geliştirici

- **Ad Soyad:** Muhammed Cengiz
- **Öğrenci Numarası:** 250541037
