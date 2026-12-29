using System;
using TaskFlow.Modeller;
using TaskFlow.Servisler;
using TaskFlow.Hatalar;

Proje proje = new Proje();
proje.CalisanEkle("Zeynep Şevval Şimşek", "Yazılımcı");
proje.CalisanEkle("Zeynep Karakaya", "Test Uzmanı");
proje.IsKalemiEkle(new Gorev("Menü tasarımı", "Menüyü oluştur", DateTime.Today.AddDays(-5), Oncelik.Yuksek));
proje.IsKalemiEkle(new HataKaydi("Giriş hatası", "Hatayı düzelt", DateTime.Today.AddDays(-3), true));
proje.IsKalemiEkle(new Arastirma("C# araştırması", "Bilgi topla", DateTime.Today, "OOP"));
proje.Ata(1, 1);
proje.Ata(2, 2);

while (true)
{
   Console.WriteLine("\n========== TASKFLOW ==========");
   Console.WriteLine("1. Çalışan ekle");
   Console.WriteLine("2. İş kaydı ekle");
   Console.WriteLine("3. Tümünü listele");
   Console.WriteLine("4. Ara");
   Console.WriteLine("5. Çalışana iş ata");
   Console.WriteLine("6. İş tamamla");
   Console.WriteLine("7. Rapor");
   Console.WriteLine("0. Çıkış");

    Console.Write("Seçiminiz: ");
    string? secim = Console.ReadLine();

    try
    {
    switch (secim)
{
   case "1":
    Console.Write("Çalışanın adı soyadı: ");
    string adSoyad = Console.ReadLine() ?? "";

    Console.Write("Çalışanın ünvanı: ");
    string unvan = Console.ReadLine() ?? "";

    proje.CalisanEkle(adSoyad, unvan);
    break;

   
    case "2":
    Console.WriteLine("1. Görev\n2. Hata kaydı\n3. Araştırma");
    string? tur = Console.ReadLine();

    Console.Write("Başlık: ");
    string baslik = Console.ReadLine() ?? "";

    Console.Write("Açıklama: ");
    string aciklama = Console.ReadLine() ?? "";

    switch (tur)
    {
        case "1":
            Console.Write("Öncelik (1: Düşük, 2: Orta, 3: Yüksek): ");
            Oncelik oncelik = Console.ReadLine() switch
            {
                "1" => Oncelik.Dusuk,
                "2" => Oncelik.Orta,
                "3" => Oncelik.Yuksek,
                _ => throw new GecersizIslemException("Geçersiz öncelik!")
            };
            proje.IsKalemiEkle(new Gorev(baslik, aciklama, DateTime.Today, oncelik));
            break;

        case "2":
            Console.Write("Kritik mi? (E/H): ");
            string? kritik = Console.ReadLine()?.ToUpper();

            if (kritik != "E" && kritik != "H")
                throw new GecersizIslemException("Geçersiz seçim!");

            proje.IsKalemiEkle(new HataKaydi(baslik, aciklama, DateTime.Today, kritik == "E"));
            break;

        case "3":
            Console.Write("Konu: ");
            string konu = Console.ReadLine() ?? "";
            proje.IsKalemiEkle(new Arastirma(baslik, aciklama, DateTime.Today, konu));
            break;

        default:
            throw new GecersizIslemException("Geçersiz iş türü!");
    }
    break;
         case "3":
         Console.WriteLine("Çalışanlar:");
         proje.CalisanlariListele();
         Console.WriteLine("İş kayıtları:");
         proje.IsleriListele();
        break;

       case "4":
         Console.Write("Aranacak kelime: ");
         proje.Ara(Console.ReadLine() ?? "");
         break;
      case "5":
        Console.Write("Atanacak işin ID numarası: ");
      bool isIdGecerli = int.TryParse(
        Console.ReadLine(), out int isId);

        Console.Write("Çalışanın ID numarası: ");
    bool calisanIdGecerli = int.TryParse(
        Console.ReadLine(), out int calisanId);

    if (!isIdGecerli || !calisanIdGecerli)
    {
        Console.WriteLine("Geçersiz ID numarası!");
        break;
    }

    proje.Ata(isId, calisanId);
    break;

    case "6":
    Console.Write("Tamamlanacak işin ID numarası: ");

    if (!int.TryParse(Console.ReadLine(), out int tamamlanacakIsId))
    {
        Console.WriteLine("Geçersiz ID numarası!");
        break;
    }

    proje.Tamamla(tamamlanacakIsId);
    break;
    
    case "7":
    Console.WriteLine("\n--- Tüm İşlerin Durumu ---");
    proje.IsleriListele();

    Console.WriteLine("\n--- Geciken İşler ---");
    var gecikenIsler = proje.GecikenleriGetir();

    if (gecikenIsler.Count == 0)
        Console.WriteLine("Geciken iş bulunmamaktadır.");

    foreach (IsKalemi isKalemi in gecikenIsler)
        Console.WriteLine(isKalemi);

    break;
   
    case "0":
        Console.WriteLine("Program kapatılıyor...");
        return;

   default:
            Console.WriteLine("Geçersiz seçim yaptınız!");
            break;
        }
    }
    catch (GecersizIslemException ex)
    {
        Console.WriteLine("Hata: " + ex.Message);
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine("Hata: " + ex.Message);
    }
}
