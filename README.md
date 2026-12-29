# TaskFlow – Görev ve Proje Takip Uygulaması

## Projenin Amacı

TaskFlow, bir yazılım ekibindeki çalışanların ve iş kalemlerinin takibini sağlayan C# konsol uygulamasıdır.

## Kullanılan Teknolojiler

- C#
- .NET 8
- Visual Studio Code
- Git ve GitHub

## Projenin Özellikleri

- Çalışan ekleme
- Görev, hata kaydı ve araştırma oluşturma
- Çalışanları ve işleri listeleme
- Ada veya başlığa göre arama
- Çalışanlara iş atama
- İşleri tamamlama
- İş durumlarını ve geciken işleri raporlama

## İş Kuralları

- Çalışan adı ve iş başlığı boş olamaz.
- Bir çalışana en fazla 5 tamamlanmamış iş atanabilir.
- Tamamlanmış bir iş yeniden atanamaz.
- Atanmamış bir iş tamamlanamaz.
- Geçersiz işlemlerde kullanıcıya hata mesajı gösterilir.

## Kullanılan Nesne Yönelimli Programlama Kavramları

- Kalıtım (Inheritance)
- Kapsülleme (Encapsulation)
- Çok biçimlilik (Polymorphism)
- Soyutlama (Abstraction)
- Arayüz (Interface)
- Özel hata sınıfı (Custom Exception)

## Projeyi Çalıştırma

Proje klasöründe terminal açılarak aşağıdaki komut çalıştırılır:

```bash
dotnet run
```

Program açıldığında test amacıyla örnek çalışanlar ve iş kayıtları otomatik olarak oluşturulur.

## Görev Dağılımı

### Zeynep Şevval Şimşek

- Model sınıflarının oluşturulması
- IsKalemi, Gorev, HataKaydi, Arastirma ve Calisan sınıfları
- IsDurumu enum yapısı
- IAranabilir arayüzü

### Zeynep Karakaya

- Proje yönetici sınıfının oluşturulması
- Çalışan ve iş kaydı ekleme işlemleri
- İş atama ve tamamlama işlemleri
- İş kurallarının kontrolü
- Listeleme ve geciken işlerin raporlanması

### Ortak Görevler

- GecersizIslemException sınıfı
- Hata yönetiminin düzenlenmesi
- Program.cs ve kullanıcı menüsü
- Programın test edilmesi
- README dosyasının hazırlanması
- Sunumun hazırlanması