namespace YMH219_KeyEventLogger
{
    // Kayıtları tutan ve yöneten sınıf: liste, kayıt durumu (açık/kapalı), istatistikler.
    // MainForm sadece "şu tuşa basıldı" der; kaydedilip kaydedilmeyeceğine bu sınıf karar verir.
    public class KeyLogger
    {
        // private: Form listeye doğrudan ekleyemez/silemez, Add() ve Clear() kullanmak zorunda.
        // readonly: _entries başka bir listeye yeniden atanamaz (içeriği değişebilir).
        private readonly List<KeyLogEntry> _entries = new List<KeyLogEntry>();

        // Herkes okuyabilir, sadece bu sınıf değiştirebilir (Start/Stop ile).
        // Varsayılan false: program kayıt kapalı açılır.
        public bool IsRecording { get; private set; }

        // Kayıtların salt okunur görünümü: dışarıdan gezilebilir ama Add/Remove yok.
        public IReadOnlyList<KeyLogEntry> Entries => _entries;

        public void Start()
        {
            IsRecording = true;
        }

        public void Stop()
        {
            IsRecording = false;
        }

        // Yeni kayıt ekler. Kayıt kapalıysa hiçbir şey eklemez ve null döner;
        // açıksa oluşan kaydı döndürür (form bunu ListBox'a ekler).
        // Zamanı burada alıyoruz ki tüm kayıtlarda tutarlı olsun.
        public KeyLogEntry? Add(KeyEventType eventType, string keyName)
        {
            if (!IsRecording)
            {
                return null;
            }

            KeyLogEntry entry = new KeyLogEntry(DateTime.Now, eventType, keyName);
            _entries.Add(entry);
            return entry;
        }

        public void Clear()
        {
            _entries.Clear();
        }

        // Toplam tuş basışı. Bir basış KeyDown + KeyPress + KeyUp gibi birden çok kayıt
        // üretebildiği için sadece KeyDown'ları sayıyoruz (her basışta bir kez gelir).
        public int GetKeyPressCount()
        {
            int count = 0;

            foreach(KeyLogEntry entry in _entries)
            {
                if(entry.EventType == KeyEventType.KeyDown)
                {
                    count++;
                }
            }

            return count;
        }

        // En sık basılan tuş. Hiç KeyDown yoksa null döner.
        // 1) Her tuşun kaç kez basıldığını Dictionary'de say, 2) en büyüğünü bul.
        public string? GetMostFrequentKey()
        {
            // Anahtar: tuş adı, değer: basılma sayısı. Örn: { "A": 5, "Space": 7 }
            Dictionary<string, int> counts = new Dictionary<string, int>();

            // 1. adım: sayma
            foreach(KeyLogEntry entry in _entries)
            {
                // Sadece KeyDown sayılır; diğerlerinde döngünün bu turunu atla.
                if(entry.EventType != KeyEventType.KeyDown)
                {
                    continue;
                }

                if (counts.ContainsKey(entry.KeyName))
                {
                    counts[entry.KeyName]++;        // Tablodaysa sayıyı artır
                }
                else
                {
                    counts[entry.KeyName] = 1;      // İlk kez görülüyorsa 1 ile ekle
                }
            }

            // 2. adım: maksimum bulma
            string? mostFrequent = null;
            int max = 0;

            foreach(KeyValuePair<string, int> pair in counts)
            {
                // ">" kullandığımız için eşitlikte ilk bulunan tuş kalır.
                if(pair.Value > max)
                {
                    max = pair.Value;
                    mostFrequent = pair.Key;
                }
            }

            return mostFrequent;
        }
    }
}
