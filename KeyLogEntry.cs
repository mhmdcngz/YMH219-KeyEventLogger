namespace YMH219_KeyEventLogger
{
    // Bir kaydın hangi klavye olayından geldiğini belirtir.
    // String yerine enum: yanlış yazım derleme hatası verir.
    public enum KeyEventType
    {
        KeyDown,    // Tuşa basıldı (her tuşta gelir: Shift, F1, oklar dahil)
        KeyUp,      // Tuş bırakıldı
        KeyPress    // Karakter üretildi (sadece karakter tuşlarında gelir)
    }


    // Tek bir tuş kaydı: ne zaman, hangi olay, hangi tuş.
    // Ekranla veya dosyayla ilgilenmez, sadece veriyi tutar.
    public class KeyLogEntry
    {
        // Salt okunur özellikler (set yok): değer sadece constructor'da atanır,
        // oluşturulduktan sonra değiştirilemez. (Kapsülleme)
        public DateTime Time { get; }
        public KeyEventType EventType { get; }
        public string KeyName { get; }

        public KeyLogEntry(DateTime time, KeyEventType eventType, string keyName)
        {
            // Hata kontrolü: boş veya sadece boşluktan oluşan tuş adıyla kayıt oluşturulamaz.
            // throw ile nesne oluşmadan metot durur.
            if (string.IsNullOrWhiteSpace(keyName))
            {
                throw new ArgumentException("Tuş adı boş olamaz.", nameof(keyName));
            }

            Time = time;
            EventType = eventType;
            KeyName = keyName;
        }

        // object'ten gelen ToString'i eziyoruz (override). ListBox ekranda bu metni gösterir,
        // LogFileWriter da dosyaya bu metni yazar; kayıt formatı tek yerde tanımlı.
        // dd.MM.yyyy = gün.ay.yıl, HH = 24 saat, ff = salise (yüzde bir saniye)
        // {EventType,-8} = 8 karakter genişlik, sola yaslı (satırlar hizalı dursun)
        // Örnek: [28.11.2026 14:05:31.42] KeyDown  A
        public override string ToString()
        {
            return $"[{Time:dd.MM.yyyy HH:mm:ss.ff}] {EventType,-8} {KeyName}";
        }
    }
}
