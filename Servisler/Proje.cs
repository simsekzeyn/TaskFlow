using System;
using System.Collections.Generic;
using System.Linq;
using TaskFlow.Modeller;

namespace TaskFlow.Servisler
{
    public class Proje
    {
        private List<Calisan> calisanlar = new List<Calisan>();
        private List<IsKalemi> isKalemleri = new List<IsKalemi>();

        //Calisan ekleme
        public void CalisanEkle(string adSoyad, string unvan)
        {
            if (string.IsNullOrWhiteSpace(adSoyad))
            {
                throw new ArgumentException("Calisan adi bos olamaz!");
            }
            Calisan yeniCalisan = new Calisan(adSoyad, unvan);
            calisanlar.Add(yeniCalisan);

            Console.WriteLine("Calisan basariyla eklendi.");

        }
        // Gorev ekleme
public void GorevEkle(Gorev gorev)
{
    if (gorev == null)
    {
        throw new ArgumentNullException(nameof(gorev));
    }

    isKalemleri.Add(gorev);

    Console.WriteLine("Gorev basariyla eklendi.");
}
// Hata kaydi ekleme
public void HataKaydiEkle(HataKaydi hata)
{
    if (hata == null)
    {
        throw new ArgumentNullException(nameof(hata));
    }

    isKalemleri.Add(hata);

    Console.WriteLine("Hata kaydi basariyla eklendi.");
}
// Arastirma ekleme
public void ArastirmaEkle(Arastirma arastirma)
{
    if (arastirma == null)
    {
        throw new ArgumentNullException(nameof(arastirma));
    }

    isKalemleri.Add(arastirma);

    Console.WriteLine("Arastirma basariyla eklendi.");
}
// Calisana is atama
public void IsAta(int isId, int calisanId)
{
    IsKalemi? isKalemi = isKalemleri
        .FirstOrDefault(i => i.Id == isId);

    Calisan? calisan = calisanlar
        .FirstOrDefault(c => c.Id == calisanId);

    if (isKalemi == null || calisan == null)
    {
        throw new InvalidOperationException(
            "Is veya calisan bulunamadi!");
    }

    if (isKalemi.Durum == IsDurumu.Tamamlandi)
    {
        throw new InvalidOperationException(
            "Tamamlanan is atanamaz!");
    }

    int aktifIsSayisi = isKalemleri.Count(i =>
        i.AtananCalisan != null &&
        i.AtananCalisan.Id == calisanId &&
        i.Durum != IsDurumu.Tamamlandi);

    if (aktifIsSayisi >= 5 &&
        isKalemi.AtananCalisan?.Id != calisanId)
    {
        throw new InvalidOperationException(
            "Calisana en fazla 5 aktif is atanabilir!");
    }

    isKalemi.AtananCalisan = calisan;

    Console.WriteLine("Is basariyla calisana atandi.");
}
// Is tamamlama
public void IsTamamla(int isId)
{
    IsKalemi? isKalemi = isKalemleri
        .FirstOrDefault(i => i.Id == isId);

    if (isKalemi == null)
    {
        throw new InvalidOperationException(
            "Is bulunamadi!");
    }

    if (isKalemi.Durum == IsDurumu.Tamamlandi)
    {
        throw new InvalidOperationException(
            "Bu is zaten tamamlanmis!");
    }

    isKalemi.Durum = IsDurumu.Tamamlandi;

    Console.WriteLine("Is basariyla tamamlandi.");
}
// Geciken isleri listeleme
public List<IsKalemi> GecikenIsleriGetir()
{
    return isKalemleri
        .Where(i => i.GeciktiMi())
        .ToList();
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