namespace KeyEventLogger
{
    // Kayıtları bellekte tutar ve istenirse .txt dosyasına yazar
    public class KayitYoneticisi
    {
        private readonly List<TusKaydi> kayitlar = new List<TusKaydi>();

        public bool KayitAcik { get; private set; }

        public int ToplamTus
        {
            get { return kayitlar.Count; }
        }

        public void Baslat()
        {
            KayitAcik = true;
        }

        public void Durdur()
        {
            KayitAcik = false;
        }

        // Kayıt kapalıyken null döner, olay kaydedilmez
        public TusKaydi Ekle(string tusAdi, string olayTuru)
        {
            if (!KayitAcik)
            {
                return null;
            }

            TusKaydi kayit = new TusKaydi(tusAdi, olayTuru);
            kayitlar.Add(kayit);
            return kayit;
        }

        public void Temizle()
        {
            kayitlar.Clear();
        }

        // En sık basılan tuş (istatistik)
        public string EnSikTus()
        {
            if (kayitlar.Count == 0)
            {
                return "-";
            }

            Dictionary<string, int> sayac = new Dictionary<string, int>();
            foreach (TusKaydi kayit in kayitlar)
            {
                if (sayac.ContainsKey(kayit.TusAdi))
                {
                    sayac[kayit.TusAdi]++;
                }
                else
                {
                    sayac[kayit.TusAdi] = 1;
                }
            }

            string enSik = "";
            int enCok = 0;
            foreach (KeyValuePair<string, int> cift in sayac)
            {
                if (cift.Value > enCok)
                {
                    enSik = cift.Key;
                    enCok = cift.Value;
                }
            }
            return enSik + " (" + enCok + ")";
        }

        public void DosyayaKaydet(string dosyaYolu)
        {
            using (StreamWriter yazici = new StreamWriter(dosyaYolu))
            {
                yazici.WriteLine("Key Event Logger Kayıtları - " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                yazici.WriteLine(new string('-', 50));
                foreach (TusKaydi kayit in kayitlar)
                {
                    yazici.WriteLine(kayit.ToString());
                }
                yazici.WriteLine(new string('-', 50));
                yazici.WriteLine("Toplam: " + kayitlar.Count + " tuş");
            }
        }
    }
}
