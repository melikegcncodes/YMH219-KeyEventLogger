using System;

namespace KeyEventLogger
{
    public class TusKaydi
    {
        public string TusAdi { get; }
        public DateTime Zaman { get; }

        public TusKaydi(string tusAdi)
        {
            TusAdi = tusAdi;
            Zaman = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Zaman:dd.MM.yyyy HH:mm:ss.fff} — {TusAdi}";
        }
    }
}