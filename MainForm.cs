namespace YMH219_KeyEventLogger
{
    // Uygulamanın ana penceresi. Görevi sadece arayüz: olayları (tıklama, tuş) alıp
    // KeyLogger ve LogFileWriter'a iletmek ve ekranı güncellemek.
    // partial: Sınıfın diğer yarısı MainForm.Designer.cs'te (VS'in yazdığı tasarım kodu).
    // : Form => Form sınıfından türer (kalıtım); pencere özellikleri oradan gelir.
    public partial class MainForm : Form
    {
        // Formun kullandığı yardımcı nesneler (kompozisyon: MainForm bunlara sahip).
        private readonly KeyLogger _logger = new KeyLogger();
        private readonly LogFileWriter _fileWriter = new LogFileWriter();

        public MainForm()
        {
            // Designer'daki kontrolleri oluşturur; kontrollere erişmeden önce çağrılmalı.
            InitializeComponent();

            // Olay bağlama: "tıklanınca şu metodu çalıştır". += metodu olaya abone eder.
            btnStart.Click += BtnStart_Click;
            btnStop.Click += BtnStop_Click;
            btnClear.Click += BtnClear_Click;
            btnSave.Click += BtnSave_Click;

            // Üç checkbox aynı metoda bağlı (hepsinde yapılacak iş aynı: odağı geri almak).
            chkKeyDown.Click += CheckBox_Click;
            chkKeyUp.Click += CheckBox_Click;
            chkKeyPress.Click += CheckBox_Click;

            // Formun klavye olayları. Designer'da KeyPreview = true olduğu için
            // odak ListBox'tayken de tuşları önce form yakalar.
            KeyDown += MainForm_Keydown;
            KeyUp += MainForm_KeyUp;
            KeyPress += MainForm_KeyPress;
            // Tab tuşunun da kaydedilebilmesi için (aşağıda LstLog_PreviewKeyDown).
            lstLog.PreviewKeyDown += LstLog_PreviewKeyDown;

            // Açılışta gösterge ve etiketler doğru başlasın.
            UpdateStatus();
            UpdateStatistics();
        }

        // ================= BUTON OLAYLARI =================
        // sender: olayı tetikleyen kontrol, e: olayla ilgili ek bilgi.

        private void BtnStart_Click(object? sender, EventArgs e)
        {
            _logger.Start();

            UpdateStatus();
            ReturnFocusToLog();
        }

        private void BtnStop_Click(object? sender, EventArgs e)
        {
            _logger.Stop();
            UpdateStatus();
            ReturnFocusToLog();
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            // Liste boşsa sormaya gerek yok.
            if(_logger.Entries.Count > 0)
            {
                // Yanlışlıkla silinmesin diye Evet/Hayır onayı.
                DialogResult answer = MessageBox.Show(
                    "Ekrandaki tüm kayıtlar silinecek. Emin misiniz?",
                    "Temizle",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if(answer == DialogResult.Yes)
                {
                    _logger.Clear();            // Veriyi sil
                    lstLog.Items.Clear();       // Ekranı sil
                    UpdateStatistics();         // İstatistikleri sıfırla
                }
            }

            ReturnFocusToLog();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            // Kayıt yoksa diyalog açmadan bilgilendir.
            if(_logger.Entries.Count == 0)
            {
                MessageBox.Show("Kaydedilecek kayıt yok.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ReturnFocusToLog();
                return;
            }

            // Windows'un "Farklı Kaydet" penceresi; using ile iş bitince temizlenir.
            using(SaveFileDialog dialog = new SaveFileDialog())
            {
                // Dosya türü listesi: "Görünen ad|desen"
                dialog.Filter = "Metin dosyası (*.txt)|*.txt";

                // Tarih-saatli önerilen ad: her kayıtta farklı isim, eski dosya ezilmez.
                dialog.FileName = $"tus-kayitlari_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                // ShowDialog kullanıcı pencereyi kapatana kadar bekler; Kaydet'e basılırsa OK döner.
                if(dialog.ShowDialog() == DialogResult.OK)
                {
                    // Asıl yazma işi LogFileWriter'da; hata olursa mesajı "error"a gelir.
                    bool success = _fileWriter.Save(dialog.FileName, _logger.Entries, out string error);

                    if (success)
                    {
                        MessageBox.Show("Kayıtlar kaydedildi:\n" + dialog.FileName,
                            "Kaydedildi",MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // Program çökmez, yakalanan hata kullanıcıya gösterilir.
                        MessageBox.Show(error, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            ReturnFocusToLog();
        }

        private void CheckBox_Click(object? sender, EventArgs e)
        {
            // İşaretleme işini WinForms yapıyor; biz sadece odağı geri alıyoruz.
            ReturnFocusToLog();
        }

        // ================= KLAVYE OLAYLARI =================
        // Bir basışta sıra: KeyDown -> KeyPress -> KeyUp.
        // Tuş basılı tutulursa KeyDown (ve KeyPress) tekrar tekrar gelir.

        // KeyDown: Her tuşta gelir. e.KeyCode fiziksel tuşu verir ("A", "ShiftKey", "F5"),
        // büyük/küçük harf ayırmaz.
        private void MainForm_Keydown(object? sender, KeyEventArgs e)
        {
            // İlgili checkbox kapalıysa bu olayı kaydetme.
            if(!chkKeyDown.Checked)
            {
                return;
            }

            AddEntry(KeyEventType.KeyDown, e.KeyCode.ToString());
        }

        // KeyUp: Tuş bırakılınca gelir, KeyDown ile aynı bilgiyi taşır.
        private void MainForm_KeyUp(object? sender, KeyEventArgs e)
        {
            if (!chkKeyUp.Checked)
            {
                return;
            }

            AddEntry(KeyEventType.KeyUp, e.KeyCode.ToString());
        }

        // KeyPress: Sadece karakter üreten tuşlarda gelir. Parametre türü KeyPressEventArgs;
        // e.KeyChar üretilen karakteri verir ('a', 'A', 'ş'), büyük/küçük harf ayırır.
        private void MainForm_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!chkKeyPress.Checked)
            {
                return;
            }

            AddEntry(KeyEventType.KeyPress, GetCharName(e.KeyChar));
        }

        // Windows Tab'ı "odağı sonraki kontrole geçir" komutu sayar, normalde KeyDown gelmez.
        // PreviewKeyDown tuş işlenmeden önce çalışır; IsInputKey = true ile Tab'ı
        // normal giriş tuşu yapıyoruz, böylece o da kaydediliyor.
        private void LstLog_PreviewKeyDown(object? sender, PreviewKeyDownEventArgs e)
        {
            if(e.KeyCode == Keys.Tab)
            {
                e.IsInputKey = true;
            }
        }

        // Üç klavye olayının ortak işi (kod tekrarı yok).
        private void AddEntry(KeyEventType eventType, string keyName)
        {
            // Kayıt kapalıysa KeyLogger null döner; karar KeyLogger'da.
            KeyLogEntry? entry = _logger.Add(eventType, keyName);

            if(entry == null)
            {
                return;
            }

            // Nesne doğrudan eklenir; ListBox ekranda entry.ToString()'i gösterir.
            lstLog.Items.Add(entry);
            // Son satıra kaydır, yeni kayıtlar hep görünsün.
            lstLog.TopIndex = lstLog.Items.Count - 1;

            UpdateStatistics();
        }

        // KeyPress karakterini okunabilir isme çevirir.
        // Gerekli çünkü ' ' doğrudan verilseydi KeyLogEntry'deki IsNullOrWhiteSpace
        // kontrolü hata fırlatırdı; Enter, Backspace gibi karakterler de listede görünmezdi.
        // static: Formun hiçbir alanını kullanmıyor.
        private static string GetCharName(char c)
        {
            switch (c)
            {
                case ' ':
                    return "Boşluk";
                case '\r':              // Enter
                    return "Enter";
                case '\b':              // Backspace
                    return "Backspace";
                case '\t':              // Tab
                    return "Tab";
                case (char)27:          // Esc (karakter kodu 27)
                    return "Esc";
            }

            // Diğer görünmez karakterler (örn. Ctrl+A -> 1). (int)c karakterin sayısal kodu.
            if (char.IsControl(c))
            {
                return $"Kontrol karakteri ({(int)c})";
            }

            // Diğer boşluk türleri (örn. bölünmez boşluk, Alt+0160). Doğrudan verilirse
            // KeyLogEntry'deki IsNullOrWhiteSpace kontrolü hata fırlatırdı.
            // Kontrol karakteri kontrolünden sonra olmalı ('\n' ikisine de uyar).
            if (char.IsWhiteSpace(c))
            {
                return $"Boşluk karakteri ({(int)c})";
            }

            return c.ToString();
        }

        // ================= YARDIMCI METOTLAR =================

        // Odak tuzağı: Fareyle tıklanan buton/checkbox odağı alır. Odak oradayken
        // Space/Enter o kontrole tekrar basmak demek (kayıt yanlışlıkla durabilir).
        // Her tıklamadan sonra odağı ListBox'a veriyoruz.
        private void ReturnFocusToLog()
        {
            lstLog.Focus();
        }

        // Kayıt durumuna göre göstergeyi ve butonları ayarlar (Başlat ve Durdur ortak kullanır).
        private void UpdateStatus()
        {
            bool recording = _logger.IsRecording;

            // Kayıt açıkken Başlat kapalı, Durdur açık; kapalıyken tersi.
            btnStart.Enabled = !recording;
            btnStop.Enabled = recording;

            if(recording)
            {
                lblStatus.Text = "● Kayıt AÇIK";
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                lblStatus.Text = "● Kayıt KAPALI";
                lblStatus.ForeColor = Color.DarkRed;
            }
        }

        // Alttaki istatistik etiketleri. Hesabı KeyLogger yapar, form sadece gösterir.
        private void UpdateStatistics()
        {
            lblTotal.Text = $"Toplam tuş: {_logger.GetKeyPressCount()}";

            // ?? : soldaki null ise sağdakini kullan (hiç kayıt yoksa "-").
            string mostFrequent = _logger.GetMostFrequentKey() ?? "-";
            lblMostFrequent.Text = $"En sık tuş: {mostFrequent}";
        }
    }
}
