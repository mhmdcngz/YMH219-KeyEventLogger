namespace YMH219_KeyEventLogger
{
    public partial class MainForm : Form
    {
        private readonly KeyLogger _logger = new KeyLogger();
        private readonly LogFileWriter _fileWriter = new LogFileWriter();

        public MainForm()
        {
            InitializeComponent();

            btnStart.Click += BtnStart_Click;
            btnStop.Click += BtnStop_Click;
            btnClear.Click += BtnClear_Click;
            btnSave.Click += BtnSave_Click;

            chkKeyDown.Click += CheckBox_Click;
            chkKeyUp.Click += CheckBox_Click;
            chkKeyPress.Click += CheckBox_Click;

            KeyDown += MainForm_Keydown;
            KeyUp += MainForm_KeyUp;
            KeyPress += MainForm_KeyPress;
            lstLog.PreviewKeyDown += LstLog_PreviewKeyDown;

            UpdateStatus();
            UpdateStatistics();
        }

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
            if(_logger.Entries.Count > 0)
            {
                DialogResult answer = MessageBox.Show(
                    "Ekrandaki tüm kayıtlar silinecek. Emin misiniz?",
                    "Temizle",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if(answer == DialogResult.Yes)
                {
                    _logger.Clear();
                    lstLog.Items.Clear();
                    UpdateStatistics();
                }
            }

            ReturnFocusToLog();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if(_logger.Entries.Count == 0)
            {
                MessageBox.Show("Kaydedilecek kayıt yok.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ReturnFocusToLog();
                return;
            }

            using(SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin dosyası (*.txt) | *.txt";

                dialog.FileName = $"tus-kayitlar,_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                if(dialog.ShowDialog() == DialogResult.OK)
                {
                    bool success = _fileWriter.Save(dialog.FileName, _logger.Entries, out string error);

                    if (success)
                    {
                        MessageBox.Show("Kayıtlar kaydedildi:\n" + dialog.FileName,
                            "Kaydedildi",MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(error, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            ReturnFocusToLog();
        }

        private void CheckBox_Click(object? sender, EventArgs e)
        {
            ReturnFocusToLog();
        }

        private void MainForm_Keydown(object? sender, KeyEventArgs e)
        {
            if(!chkKeyDown.Checked)
            {
                return;
            }

            AddEntry(KeyEventType.KeyDown, e.KeyCode.ToString());
        }

        private void MainForm_KeyUp(object? sender, KeyEventArgs e)
        {
            if (!chkKeyUp.Checked)
            {
                return;
            }

            AddEntry(KeyEventType.KeyUp, e.KeyCode.ToString());
        }

        private void MainForm_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!chkKeyPress.Checked)
            {
                return;
            }

            AddEntry(KeyEventType.KeyPress, GetCharName(e.KeyChar));
        }

        private void LstLog_PreviewKeyDown(object? sender, PreviewKeyDownEventArgs e)
        {
            if(e.KeyCode == Keys.Tab)
            {
                e.IsInputKey = true;
            }
        }

        private void AddEntry(KeyEventType eventType, string keyName)
        {
            KeyLogEntry? entry = _logger.Add(eventType, keyName);

            if(entry == null)
            {
                return;
            }

            lstLog.Items.Add(entry);
            lstLog.TopIndex = lstLog.Items.Count - 1;

            UpdateStatistics();
        }

        private static string GetCharName(char c)
        {
            switch (c)
            {
                case ' ':
                    return "Boşluk";
                case '\r':
                    return "Enter";
                case '\b':
                    return "Backspace";
                case '\t':
                    return "Tab";
                case (char)27:
                    return "Esc";
            }

            if (char.IsControl(c))
            {
                return $"Kontrol karakteri ({(int)c})";
            }

            return c.ToString();
        }

        private void ReturnFocusToLog()
        {
            lstLog.Focus();
        }

        private void UpdateStatus()
        {
            bool recording = _logger.IsRecording;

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

        private void UpdateStatistics()
        {
            lblTotal.Text = $"Toplam tuş: {_logger.GetKeyPressCount()}";

            string mostFrequent = _logger.GetMostFrequentKey() ?? "-";
            lblMostFrequent.Text = $"En sık tuş: {mostFrequent}";
        }
    }
}
