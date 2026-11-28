// Encoding sınıfı System.Text içinde; ImplicitUsings bunu otomatik eklemediği için elle ekliyoruz.
// (StreamWriter'ın bulunduğu System.IO otomatik geliyor.)
using System.Text;

namespace YMH219_KeyEventLogger
{
    // Kayıtları .txt dosyasına yazan sınıf. Dosya işini ayrı tuttuk;
    // ileride başka bir formata yazmak istersek sadece bu sınıf değişir.
    public class LogFileWriter
    {
        // Başarılıysa true, değilse false döner.
        // out errorMessage: Metottan ikinci bir değer (hata açıklaması) döndürmek için.
        // out parametreye metot bitmeden mutlaka değer atanmalı, o yüzden ilk satırda boş atıyoruz.
        public bool Save(string filePath, IReadOnlyList<KeyLogEntry> entries, out string errorMessage)
        {
            errorMessage = string.Empty;

            // Ön kontroller: dosyaya dokunmadan önce anlamsız durumları ele.
            if (string.IsNullOrWhiteSpace(filePath))
            {
                errorMessage = "Dosya yolu boş olamaz";
                return false;
            }

            if(entries.Count == 0)
            {
                errorMessage = "Kaydedilecek kayıt yok";
                return false;
            }

            // Dosya işlemleri hata verebilir; try içinde hata olursa program çökmez,
            // uygun catch bloğuna geçilir.
            try
            {
                // false: dosya varsa üzerine yaz (true olsaydı sonuna eklerdi).
                // UTF8: Türkçe karakterler Not Defteri'nde bozuk görünmesin.
                // using: blok bitince dosya otomatik kapanır (hata olsa bile), kilit kalkar.
                using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    // Başlık
                    writer.WriteLine("YMH219 Key Event Logger - Kayıt Dosyası");
                    writer.WriteLine($"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                    writer.WriteLine($"Toplam kayıt: {entries.Count}");

                    writer.WriteLine(new string('-', 50));      // 50 tane '-' ile ayırıcı çizgi

                    // Kayıtlar: ekrandaki satırların aynısı (KeyLogEntry.ToString)
                    foreach(KeyLogEntry entry in entries)
                    {
                        writer.WriteLine(entry.ToString());
                    }
                }

                return true;

            }
            // catch blokları sırayla denenir; özel hata önce, genel hata sonra.
            // Yazma izni yok (örn. C:\Windows veya salt okunur dosya).
            catch(UnauthorizedAccessException)
            {
                errorMessage = "Bu konuma yazma izniniz yok. Başka bir klasör seçin.";
                return false;
            }
            // Genel giriş/çıkış hatası (dosya başka programda açık, disk dolu, klasör yok...).
            catch(IOException ex)
            {
                errorMessage = "Dosya yazılırken bir hata oluştu: " + ex.Message;
                return false;
            }
        }
    }
}
