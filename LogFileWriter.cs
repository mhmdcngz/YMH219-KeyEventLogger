using System.Text;

namespace YMH219_KeyEventLogger
{
    public class LogFileWriter
    {
        public bool Save(string filePath, IReadOnlyList<KeyLogEntry> entries, out string errorMessage)
        {
            errorMessage = string.Empty;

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

            try
            {
                using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    writer.WriteLine("YMH219 Key Event Logger - Kayıt Dosyası");
                    writer.WriteLine($"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                    writer.WriteLine($"Toplam kayıt: {entries.Count}");

                    writer.WriteLine(new string('-', 50));

                    foreach(KeyLogEntry entry in entries)
                    {
                        writer.WriteLine(entry.ToString());
                    }
                }

                return true;

            }
            catch(UnauthorizedAccessException)
            {
                errorMessage = "Bu konuma yazma izniniz yok. Başka bir klasör seçin.";
                return false;
            }
            catch(IOException ex)
            {
                errorMessage = "Dosya yazılırken bir hata oluştu: " + ex.Message;
                return false;
            }
        }
    }
}