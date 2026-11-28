namespace KeyEventLogger
{
    // Tek bir tuş olayının kaydı
    public class TusKaydi
    {
        public DateTime Zaman { get; private set; }
        public string TusAdi { get; private set; }
        public string OlayTuru { get; private set; }

        public TusKaydi(string tusAdi, string olayTuru)
        {
            Zaman = DateTime.Now;
            TusAdi = tusAdi;
            OlayTuru = olayTuru;
        }

        public override string ToString()
        {
            return "[" + Zaman.ToString("HH:mm:ss.fff") + "]  " + OlayTuru + "  →  " + TusAdi;
        }
    }
}
