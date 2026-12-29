using TaskFlow.Arayuzler;
using TaskFlow.Hatalar;

namespace TaskFlow.Modeller
{
    public class Calisan : IAranabilir
    {
        private static int sayac = 0;
        public int Id { get; private set;}
        public string AdSoyad { get; private set; }
        public string Unvan { get; private set; }
        private List<IsKalemi> isler = new List<IsKalemi>();
        public IReadOnlyList<IsKalemi> Isler => isler.AsReadOnly();
        internal void IsEkle(IsKalemi isKalemi) => isler.Add(isKalemi);
        internal void IsSil(IsKalemi isKalemi) => isler.Remove(isKalemi);

        public Calisan(string adSoyad, string unvan)
        {
            if
            (string.IsNullOrWhiteSpace(adSoyad)) 
               throw new GecersizIslemException("Çalışan adı boş olamaz!");
            

            Id = ++sayac;
            AdSoyad = adSoyad;
            Unvan = unvan;
        }
           public bool Eslesir(string metin)
           {
            return AdSoyad.Contains(metin, StringComparison.OrdinalIgnoreCase)
                || Unvan.Contains(metin,StringComparison.OrdinalIgnoreCase);
           }

           public override string ToString()
           {
              return $"ID: {Id}\nAd Soyad: {AdSoyad}\nÜnvan: {Unvan}";
        }
    }
}