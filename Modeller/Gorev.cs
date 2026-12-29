namespace TaskFlow.Modeller
{
    public class Gorev : IsKalemi
    {
        public Oncelik Seviyesi { get; private set; }

        public Gorev(string baslik, string aciklama,
            DateTime tarih, Oncelik seviyesi)
            : base(baslik, aciklama, tarih)
        {
            Seviyesi = seviyesi;
        }

        public override int TeslimSuresiGun()
        {
            switch (Seviyesi)
            {
                case Oncelik.Yuksek:
                    return 3;

                case Oncelik.Orta:
                    return 7;

                case Oncelik.Dusuk:
                    return 14;

                default:
                    return 7;
            }
        }

        public override string ToString()
        {
            return base.ToString() + $" | Öncelik: {Seviyesi}";
        }
    }

    public enum Oncelik
    {
        Dusuk = 1,
        Orta = 2,
        Yuksek = 3
    }
}
