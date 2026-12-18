using Microsoft.EntityFrameworkCore;
using VetKlinik.Entities;
using VetKlinik.Entities.Enums;

namespace VetKlinik.DataAccess;

/// <summary>Boş veritabanını demo için uydurma kayıtlarla doldurur.</summary>
public class OrnekVeriYukleyici
{
    private readonly IDbContextFactory<VetKlinikDbContext> _contextFactory;

    public OrnekVeriYukleyici(IDbContextFactory<VetKlinikDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    /// <returns>Veri yüklendiyse true, veritabanı zaten doluysa false.</returns>
    public bool Yukle()
    {
        using VetKlinikDbContext context = _contextFactory.CreateDbContext();

        if (context.Sahipler.Any() || context.Veterinerler.Any() || context.Ilaclar.Any() || context.Asilar.Any())
            return false;

        DateTime bugun = DateTime.Today;

        var ahmet = new Veteriner { Ad = "Ahmet", Soyad = "Yıldız", Telefon = "05550000001", Uzmanlik = "Cerrahi" };
        var elif = new Veteriner { Ad = "Elif", Soyad = "Demir", Telefon = "05550000002", Uzmanlik = "İç Hastalıkları" };

        var pamuk = new Kedi { Ad = "Pamuk", Irk = "Van Kedisi", Cinsiyet = Cinsiyet.Disi, DogumTarihi = bugun.AddYears(-3), Kilo = 4.2m, CipNo = "900000000000001", KisirlastirildiMi = true };
        var karabas = new Kopek { Ad = "Karabaş", Irk = "Kangal", Cinsiyet = Cinsiyet.Erkek, DogumTarihi = bugun.AddYears(-5), Kilo = 48.5m, CipNo = "900000000000002" };
        var boncuk = new Kus { Ad = "Boncuk", Irk = "Muhabbet Kuşu", Cinsiyet = Cinsiyet.Erkek, DogumTarihi = bugun.AddYears(-1), Kilo = 0.04m };
        var zeytin = new Kopek { Ad = "Zeytin", Irk = "Labrador", Cinsiyet = Cinsiyet.Disi, DogumTarihi = bugun.AddMonths(-20), Kilo = 27m, CipNo = "900000000000003" };
        var findik = new DigerHayvan { Ad = "Fındık", Irk = "Hollanda Lop Tavşanı", Cinsiyet = Cinsiyet.Disi, DogumTarihi = bugun.AddMonths(-14), Kilo = 1.8m };

        context.AddRange(
            new Sahip { Ad = "Ayşe", Soyad = "Kaya", Telefon = "05550000011", Eposta = "ayse@example.com", Adres = "Örnek Mah. 1. Sok. No: 5", Hayvanlar = { pamuk, boncuk } },
            new Sahip { Ad = "Mehmet", Soyad = "Arslan", Telefon = "05550000012", Eposta = "mehmet@example.com", Adres = "Örnek Mah. 2. Sok. No: 8", Hayvanlar = { karabas } },
            new Sahip { Ad = "Deniz", Soyad = "Şahin", Telefon = "05550000013", Adres = "Örnek Mah. 3. Sok. No: 12", Hayvanlar = { zeytin, findik } });

        var antibiyotik = new Ilac { Ad = "Amoksisilin 250 mg", Birim = "Kutu", StokMiktari = 40, KritikStok = 10, BirimFiyat = 120m };
        var agriKesici = new Ilac { Ad = "Meloksikam", Birim = "Şişe", StokMiktari = 6, KritikStok = 8, BirimFiyat = 180m };
        var parazit = new Ilac { Ad = "İç Parazit Tableti", Birim = "Tablet", StokMiktari = 100, KritikStok = 20, BirimFiyat = 45m };
        context.AddRange(antibiyotik, agriKesici, parazit);

        var kuduz = new Asi { Ad = "Kuduz", TekrarAraligiGun = 365 };
        var kediKarma = new Asi { Ad = "Kedi Karma", HedefTur = HayvanTuru.Kedi, TekrarAraligiGun = 365 };
        var kopekKarma = new Asi { Ad = "Köpek Karma", HedefTur = HayvanTuru.Kopek, TekrarAraligiGun = 365 };
        context.AddRange(
            kuduz, kediKarma, kopekKarma,
            new Asi { Ad = "Kedi Lösemi", HedefTur = HayvanTuru.Kedi, TekrarAraligiGun = 365 },
            new Asi { Ad = "Bronchine", HedefTur = HayvanTuru.Kopek, TekrarAraligiGun = 180 },
            new Asi { Ad = "Kuş Çiçeği", HedefTur = HayvanTuru.Kus, TekrarAraligiGun = 365 });

        context.AddRange(
            AsiYap(karabas, kuduz, ahmet, bugun.AddDays(-380)),
            AsiYap(zeytin, kopekKarma, elif, bugun.AddDays(-355)),
            AsiYap(pamuk, kediKarma, elif, bugun.AddDays(-100)));

        context.AddRange(
            new Randevu { Hayvan = pamuk, Veteriner = elif, BaslangicZamani = bugun.AddHours(10), BitisZamani = bugun.AddHours(10.5), Sebep = "Genel kontrol" },
            new Randevu { Hayvan = karabas, Veteriner = ahmet, BaslangicZamani = bugun.AddHours(14), BitisZamani = bugun.AddHours(14.5), Sebep = "Kuduz aşısı" },
            new Randevu { Hayvan = zeytin, Veteriner = ahmet, BaslangicZamani = bugun.AddDays(1).AddHours(11), BitisZamani = bugun.AddDays(1).AddHours(11.5), Sebep = "Topallama" });

        context.AddRange(
            new Muayene
            {
                Hayvan = pamuk, Veteriner = elif, Tarih = bugun.AddMonths(-2).AddHours(11),
                Sikayet = "İştahsızlık ve halsizlik", Bulgular = "Ateş 39,6 °C, hafif dehidrasyon",
                Teshis = "Üst solunum yolu enfeksiyonu", Ucret = 750m,
                ReceteKalemleri = { new ReceteKalemi { Ilac = antibiyotik, Miktar = 1, Doz = "Günde 2 kez yarım tablet", KullanimSuresi = 7 } },
                Odemeler = { new Odeme { Tutar = 750m, OdemeTipi = OdemeTipi.Kart, Tarih = bugun.AddMonths(-2).AddHours(12) } }
            },
            new Muayene
            {
                Hayvan = karabas, Veteriner = ahmet, Tarih = bugun.AddMonths(-1).AddHours(15),
                Sikayet = "Sağ ön ayakta topallama", Bulgular = "Pati yastığında yüzeysel kesik",
                Teshis = "Yumuşak doku yaralanması", Ucret = 1200m,
                ReceteKalemleri = { new ReceteKalemi { Ilac = agriKesici, Miktar = 1, Doz = "Günde 1 kez", KullanimSuresi = 5 } },
                Odemeler = { new Odeme { Tutar = 800m, OdemeTipi = OdemeTipi.Nakit, Tarih = bugun.AddMonths(-1).AddHours(16) } }
            });

        context.SaveChanges();
        return true;
    }

    private static AsiKaydi AsiYap(Hayvan hayvan, Asi asi, Veteriner veteriner, DateTime tarih) => new()
    {
        Hayvan = hayvan,
        Asi = asi,
        Veteriner = veteriner,
        UygulamaTarihi = tarih,
        SonrakiTarih = tarih.AddDays(asi.TekrarAraligiGun)
    };
}
