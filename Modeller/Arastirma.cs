namespace TaskFlow.Modeller
{
    public class Arastirma : IsKalemi
    {
        public string Konu { get; private set; }

        public Arastirma(string baslik, string aciklama,
            DateTime tarih, string konu)
            : base(baslik, aciklama, tarih)
        {
            if (string.IsNullOrWhiteSpace(konu))
                throw new ArgumentException("Araştırma konusu boş olamaz!");

            Konu = konu;
        }

        public override int TeslimSuresiGun()
        {
            return 14;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Konu: {Konu}";
        }
    }
}
