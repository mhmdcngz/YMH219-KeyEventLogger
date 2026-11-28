namespace YMH219_KeyEventLogger
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblStatus = new Label();
            btnStart = new Button();
            btnStop = new Button();
            btnClear = new Button();
            btnSave = new Button();
            chkKeyDown = new CheckBox();
            chkKeyUp = new CheckBox();
            chkKeyPress = new CheckBox();
            lstLog = new ListBox();
            lblTotal = new Label();
            lblMostFrequent = new Label();
            SuspendLayout();
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblStatus.ForeColor = Color.DarkRed;
            lblStatus.Location = new Point(12, 12);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(106, 20);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "● Kayıt KAPALI";
            // 
            // btnStart
            // 
            btnStart.Location = new Point(12, 45);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(100, 32);
            btnStart.TabIndex = 1;
            btnStart.TabStop = false;
            btnStart.Text = "Başlat";
            btnStart.UseVisualStyleBackColor = true;
            // 
            // btnStop
            // 
            btnStop.Enabled = false;
            btnStop.Location = new Point(118, 45);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(100, 32);
            btnStop.TabIndex = 2;
            btnStop.TabStop = false;
            btnStop.Text = "Durdur";
            btnStop.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(224, 45);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 32);
            btnClear.TabIndex = 3;
            btnClear.TabStop = false;
            btnClear.Text = "Temizle";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(330, 45);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 32);
            btnSave.TabIndex = 4;
            btnSave.TabStop = false;
            btnSave.Text = "Kaydet (.txt)";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // chkKeyDown
            // 
            chkKeyDown.AutoSize = true;
            chkKeyDown.Checked = true;
            chkKeyDown.CheckState = CheckState.Checked;
            chkKeyDown.Location = new Point(12, 88);
            chkKeyDown.Name = "chkKeyDown";
            chkKeyDown.Size = new Size(76, 19);
            chkKeyDown.TabIndex = 5;
            chkKeyDown.TabStop = false;
            chkKeyDown.Text = "KeyDown";
            chkKeyDown.UseVisualStyleBackColor = true;
            // 
            // chkKeyUp
            // 
            chkKeyUp.AutoSize = true;
            chkKeyUp.Location = new Point(110, 88);
            chkKeyUp.Name = "chkKeyUp";
            chkKeyUp.Size = new Size(60, 19);
            chkKeyUp.TabIndex = 6;
            chkKeyUp.TabStop = false;
            chkKeyUp.Text = "KeyUp";
            chkKeyUp.UseVisualStyleBackColor = true;
            // 
            // chkKeyPress
            // 
            chkKeyPress.AutoSize = true;
            chkKeyPress.Checked = true;
            chkKeyPress.CheckState = CheckState.Checked;
            chkKeyPress.Location = new Point(200, 88);
            chkKeyPress.Name = "chkKeyPress";
            chkKeyPress.Size = new Size(72, 19);
            chkKeyPress.TabIndex = 7;
            chkKeyPress.TabStop = false;
            chkKeyPress.Text = "KeyPress";
            chkKeyPress.UseVisualStyleBackColor = true;
            // 
            // lstLog
            // 
            lstLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstLog.Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lstLog.FormattingEnabled = true;
            lstLog.HorizontalScrollbar = true;
            lstLog.IntegralHeight = false;
            lstLog.Location = new Point(12, 118);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(720, 300);
            lstLog.TabIndex = 8;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(12, 430);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(78, 15);
            lblTotal.TabIndex = 9;
            lblTotal.Text = "Toplam tuş: 0";
            // 
            // lblMostFrequent
            // 
            lblMostFrequent.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblMostFrequent.AutoSize = true;
            lblMostFrequent.Location = new Point(200, 430);
            lblMostFrequent.Name = "lblMostFrequent";
            lblMostFrequent.Size = new Size(67, 15);
            lblMostFrequent.TabIndex = 10;
            lblMostFrequent.Text = "En sık tuş: -";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(744, 481);
            Controls.Add(lblMostFrequent);
            Controls.Add(lblTotal);
            Controls.Add(lstLog);
            Controls.Add(chkKeyPress);
            Controls.Add(chkKeyUp);
            Controls.Add(chkKeyDown);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(lblStatus);
            KeyPreview = true;
            MinimumSize = new Size(600, 400);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Key Event Logger";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStatus;
        private Button btnStart;
        private Button btnStop;
        private Button btnClear;
        private Button btnSave;
        private CheckBox chkKeyDown;
        private CheckBox chkKeyUp;
        private CheckBox chkKeyPress;
        private ListBox lstLog;
        private Label lblTotal;
        private Label lblMostFrequent;
    }
}
