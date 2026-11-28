namespace KeyEventLogger
{
    // NOT: Uygulama yalnızca KENDİ penceresi odaktayken olay yakalar.
    // Global hook, arka planda çalışma veya ağa gönderme yoktur.
    public partial class Form1 : Form
    {
        private readonly KayitYoneticisi yonetici = new KayitYoneticisi();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GostergeyiGuncelle();
        }

        // KeyPreview = true olduğu için hangi kontrol odakta olursa olsun
        // tuş önce formun KeyDown olayına gelir
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            string tusAdi = e.KeyCode.ToString();
            if (e.Shift && e.KeyCode != Keys.ShiftKey) tusAdi = "Shift+" + tusAdi;
            if (e.Alt && e.KeyCode != Keys.Menu) tusAdi = "Alt+" + tusAdi;
            if (e.Control && e.KeyCode != Keys.ControlKey) tusAdi = "Ctrl+" + tusAdi;

            TusKaydi kayit = yonetici.Ekle(tusAdi, "KeyDown");
            if (kayit != null)
            {
                lstKayitlar.Items.Add(kayit);
                lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;   // en alta kaydır
                IstatistigiGuncelle();
            }
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            yonetici.Baslat();
            GostergeyiGuncelle();
            txtDeneme.Focus();
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            yonetici.Durdur();
            GostergeyiGuncelle();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            yonetici.Temizle();
            lstKayitlar.Items.Clear();
            IstatistigiGuncelle();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (yonetici.ToplamTus == 0)
            {
                MessageBox.Show("Kaydedilecek kayıt yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin Dosyası (*.txt)|*.txt";
                dialog.FileName = "tus_kayitlari_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".txt";

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    yonetici.DosyayaKaydet(dialog.FileName);
                    MessageBox.Show("Kayıtlar kaydedildi:\n" + dialog.FileName, "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya yazılamadı:\n" + ex.Message, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void GostergeyiGuncelle()
        {
            if (yonetici.KayitAcik)
            {
                lblGosterge.Text = "● KAYIT AÇIK";
                lblGosterge.ForeColor = Color.Red;
            }
            else
            {
                lblGosterge.Text = "■ KAYIT KAPALI";
                lblGosterge.ForeColor = Color.Gray;
            }
            btnBaslat.Enabled = !yonetici.KayitAcik;
            btnDurdur.Enabled = yonetici.KayitAcik;
        }

        private void IstatistigiGuncelle()
        {
            lblIstatistik.Text = "Toplam tuş: " + yonetici.ToplamTus
                               + "     En sık: " + yonetici.EnSikTus();
        }
    }
}
