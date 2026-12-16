using TaskFlow.Arayuzler;

namespace TaskFlow.Modeller
{
    public abstract class IsKalemi : IAranabilir
    {
        private static int sayac = 0;

        public int Id { get; private set; }
        public string Baslik { get; private set; }
        public string Aciklama { get; private set; }
        public DateTime OlusturmaTarihi { get; private set; }
        public IsDurumu Durum { get; set; }
        public Calisan AtananCalisan { get; set; }

        public IsKalemi(string baslik, string aciklama, DateTime olusturmaTarihi)
        {
            if (string.IsNullOrWhiteSpace(baslik))
                throw new ArgumentException("Başlık boş olamaz!");

            if (string.IsNullOrWhiteSpace(aciklama))
                throw new ArgumentException("Açıklama boş olamaz!");

            Id = ++sayac;
            Baslik = baslik;
            Aciklama = aciklama;
            OlusturmaTarihi = olusturmaTarihi;
            Durum = IsDurumu.Yapilacak;
        }

        public abstract int TeslimSuresiGun();

        public DateTime SonTarih
        {
            get { return OlusturmaTarihi.AddDays(TeslimSuresiGun()); }
        }

        public bool GeciktiMi()
        {
            return Durum != IsDurumu.Tamamlandi
                && DateTime.Now.Date > SonTarih.Date;
        }

        public bool Eslesir(string metin)
        {
            return Baslik.Contains(metin, StringComparison.OrdinalIgnoreCase)
                || Aciklama.Contains(metin, StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return $"ID: {Id} | Başlık: {Baslik} | Durum: {Durum}";
        }
    }
}
