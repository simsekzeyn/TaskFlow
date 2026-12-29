using System;
using System.Collections.Generic;
using System.Linq;
using TaskFlow.Modeller;
using TaskFlow.Hatalar;

namespace TaskFlow.Servisler
{
    public class Proje
    {
        private List<Calisan> calisanlar = new List<Calisan>();
        private List<IsKalemi> isKalemleri = new List<IsKalemi>();
        public string Ad { get; private set; } = "TaskFlow";
        //Calisan ekleme
        public void CalisanEkle(string adSoyad, string unvan)
        {
           
            Calisan yeniCalisan = new Calisan(adSoyad, unvan);
            calisanlar.Add(yeniCalisan);

            Console.WriteLine("Calisan basariyla eklendi.");

        }
        public void IsKalemiEkle(IsKalemi isKalemi)
   {
    if (isKalemi == null)
        throw new GecersizIslemException("İş kaydı boş olamaz!");

    isKalemleri.Add(isKalemi);
    Console.WriteLine("İş kaydı başarıyla eklendi.");
    }
    // Calisana is atama
    public void Ata(int isId, int calisanId)
    {
    IsKalemi? isKalemi = isKalemleri
        .FirstOrDefault(i => i.Id == isId);
   
    Calisan? calisan = calisanlar
        .FirstOrDefault(c => c.Id == calisanId);

    if (isKalemi == null || calisan == null)
    {
        throw new GecersizIslemException(
            "Is veya calisan bulunamadi!");
    }

    if (isKalemi.Durum == IsDurumu.Tamamlandi)
    {
        throw new GecersizIslemException(
            "Tamamlanan is atanamaz!");
    }

    int aktifIsSayisi = isKalemleri.Count(i =>
        i.AtananCalisan != null &&
        i.AtananCalisan.Id == calisanId &&
        i.Durum != IsDurumu.Tamamlandi);

    if (aktifIsSayisi >= 5 &&
        isKalemi.AtananCalisan?.Id != calisanId)
    {
        throw new GecersizIslemException(
            "Calisana en fazla 5 aktif is atanabilir!");
    }

    isKalemi.AtananCalisan?.IsSil(isKalemi);
    isKalemi.AtananCalisan = calisan;
    calisan.IsEkle(isKalemi);
    isKalemi.Durum = IsDurumu.DevamEdiyor;
    Console.WriteLine("Is basariyla calisana atandi.");
}
// Is tamamlama
    public void Tamamla(int isId)
{
    IsKalemi? isKalemi = isKalemleri
        .FirstOrDefault(i => i.Id == isId);

    if (isKalemi == null)
    {
        throw new GecersizIslemException(
            "Is bulunamadi!");
    }

    if (isKalemi.Durum == IsDurumu.Tamamlandi)
    {
        throw new GecersizIslemException(
            "Bu is zaten tamamlanmis!");
    }
    if (isKalemi.AtananCalisan == null)
    throw new GecersizIslemException("Atanmamış iş tamamlanamaz!");
    isKalemi.Durum = IsDurumu.Tamamlandi;

    Console.WriteLine("Is basariyla tamamlandi.");
}
// Geciken isleri listeleme
    public List<IsKalemi> GecikenleriGetir()
{
    return isKalemleri
        .Where(i => i.GeciktiMi())
        .ToList();
}    
     public void Ara(string metin)
{
    foreach (Calisan calisan in calisanlar)
        if (calisan.Eslesir(metin))
            Console.WriteLine(calisan);

    foreach (IsKalemi isKalemi in isKalemleri)
        if (isKalemi.Eslesir(metin))
            Console.WriteLine(isKalemi);
}

// Calisanlari listeleme
public void CalisanlariListele()
{
    foreach (Calisan calisan in calisanlar)
    {
        Console.WriteLine(calisan);
    }
}

// Isleri listeleme
public void IsleriListele()
{
    foreach (IsKalemi isKalemi in isKalemleri)
    {
        Console.WriteLine(isKalemi);
    }
}

    }
}