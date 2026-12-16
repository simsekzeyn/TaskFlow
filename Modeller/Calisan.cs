using TaskFlow.Arayuzler;

namespace TaskFlow.Modeller
{
    public class Calisan : IAranabilir
    {
        private static int sayac = 0;
        public int Id { get; private set;}
        public string AdSoyad { get; private set; }
        public string Unvan { get; private set; }

        public Calisan(string adSoyad, string unvan)
        {
            if
            (string.IsNullOrWhiteSpace(adSoyad)) 
                throw new ArgumentException("Çalışan adı boş olamaz!");
            if(string.IsNullOrWhiteSpace(unvan))
                throw new ArgumentException("Unvan boş olamaz!");

            Id = ++sayac;
            AdSoyad = adSoyad;
            Unvan = unvan;
        }
           public bool Eslesir(string metin)
           {
            return AdSoyad.Contains(metin, StringComparison.OrdinalIgnoreCase)
                // Unvan.Contains(metin,StringComparison.OrdinalIgnoreCase);
           }

           public override string ToString()
           {
              return $"ID: {Id}  
              Ad Soyad: {AdSoyad}
              Ünvan: {Unvan}"; 
  
        }
    }
}