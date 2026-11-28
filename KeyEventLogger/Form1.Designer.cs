namespace KeyEventLogger
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnBaslat = new Button();
            btnDurdur = new Button();
            btnTemizle = new Button();
            btnKaydet = new Button();
            lblGosterge = new Label();
            lblDeneme = new Label();
            txtDeneme = new TextBox();
            lstKayitlar = new ListBox();
            lblIstatistik = new Label();
            SuspendLayout();
            //
            // btnBaslat
            //
            btnBaslat.Location = new Point(12, 12);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(100, 32);
            btnBaslat.TabIndex = 0;
            btnBaslat.Text = "Başlat";
            btnBaslat.UseVisualStyleBackColor = true;
            btnBaslat.Click += btnBaslat_Click;
            //
            // btnDurdur
            //
            btnDurdur.Location = new Point(118, 12);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(100, 32);
            btnDurdur.TabIndex = 1;
            btnDurdur.Text = "Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            btnDurdur.Click += btnDurdur_Click;
            //
            // btnTemizle
            //
            btnTemizle.Location = new Point(224, 12);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(100, 32);
            btnTemizle.TabIndex = 2;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(330, 12);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(110, 32);
            btnKaydet.TabIndex = 3;
            btnKaydet.Text = ".txt Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            //
            // lblGosterge
            //
            lblGosterge.AutoSize = true;
            lblGosterge.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGosterge.Location = new Point(455, 18);
            lblGosterge.Name = "lblGosterge";
            lblGosterge.Size = new Size(120, 20);
            lblGosterge.TabIndex = 4;
            lblGosterge.Text = "■ KAYIT KAPALI";
            //
            // lblDeneme
            //
            lblDeneme.AutoSize = true;
            lblDeneme.Location = new Point(12, 56);
            lblDeneme.Name = "lblDeneme";
            lblDeneme.Size = new Size(170, 15);
            lblDeneme.TabIndex = 5;
            lblDeneme.Text = "Deneme alanı (buraya yazın):";
            //
            // txtDeneme
            //
            txtDeneme.Location = new Point(12, 76);
            txtDeneme.Name = "txtDeneme";
            txtDeneme.Size = new Size(576, 23);
            txtDeneme.TabIndex = 6;
            //
            // lstKayitlar
            //
            lstKayitlar.Font = new Font("Consolas", 10F);
            lstKayitlar.FormattingEnabled = true;
            lstKayitlar.ItemHeight = 15;
            lstKayitlar.Location = new Point(12, 110);
            lstKayitlar.Name = "lstKayitlar";
            lstKayitlar.Size = new Size(576, 319);
            lstKayitlar.TabIndex = 7;
            //
            // lblIstatistik
            //
            lblIstatistik.AutoSize = true;
            lblIstatistik.Location = new Point(12, 440);
            lblIstatistik.Name = "lblIstatistik";
            lblIstatistik.Size = new Size(150, 15);
            lblIstatistik.TabIndex = 8;
            lblIstatistik.Text = "Toplam tuş: 0     En sık: -";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 466);
            Controls.Add(lblIstatistik);
            Controls.Add(lstKayitlar);
            Controls.Add(txtDeneme);
            Controls.Add(lblDeneme);
            Controls.Add(lblGosterge);
            Controls.Add(btnKaydet);
            Controls.Add(btnTemizle);
            Controls.Add(btnDurdur);
            Controls.Add(btnBaslat);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Key Event Logger (Eğitsel)";
            Load += Form1_Load;
            KeyDown += Form1_KeyDown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBaslat;
        private Button btnDurdur;
        private Button btnTemizle;
        private Button btnKaydet;
        private Label lblGosterge;
        private Label lblDeneme;
        private TextBox txtDeneme;
        private ListBox lstKayitlar;
        private Label lblIstatistik;
    }
}
