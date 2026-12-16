namespace TaskFlow.Modeller
{
    public class HataKaydi : IsKalemi
    {
        public bool KritikMi { get; private set; }

        public HataKaydi(string baslik, string aciklama,
            DateTime tarih, bool kritikMi)
            : base(baslik, aciklama, tarih)
        {
            KritikMi = kritikMi;
        }

        public override int TeslimSuresiGun()
        {
            return KritikMi ? 1 : 3;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Kritik: {KritikMi}";
        }
    }
}
