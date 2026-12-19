using System.Globalization;
using VetKlinik.AI;
using VetKlinik.AI.Modeller;
using VetKlinik.Business.Exceptions;
using VetKlinik.DataAccess.Repositories;
using VetKlinik.Entities;

namespace VetKlinik.Business.Servisler;

/// <summary>
/// Yapay zekanın çıkardığı filtreyi LINQ sorgusuna dönüştürür. Modelden gelen metin
/// hiçbir zaman SQL olarak çalıştırılmaz.
/// </summary>
public class AkilliAramaServisi
{
    private const int YaklasanGun = 30;

    private static readonly CompareInfo Turkce = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;

    private readonly IAiService _ai;
    private readonly HayvanServisi _hayvanlar;
    private readonly RandevuServisi _randevular;
    private readonly MuayeneServisi _muayeneler;
    private readonly AsiKaydiRepository _asiKayitlari;

    public AkilliAramaServisi(
        IAiService ai, HayvanServisi hayvanlar, RandevuServisi randevular,
        MuayeneServisi muayeneler, AsiKaydiRepository asiKayitlari)
    {
        _ai = ai;
        _hayvanlar = hayvanlar;
        _randevular = randevular;
        _muayeneler = muayeneler;
        _asiKayitlari = asiKayitlari;
    }

    public Task<AramaFiltresi> FiltreCikarAsync(string cumle, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(cumle))
            throw new DogrulamaException("Aramak istediğiniz şeyi yazın.");

        return _ai.AramaFiltresiCikarAsync(cumle.Trim(), iptal);
    }

    public List<AramaSonucu> Ara(AramaFiltresi filtre) => filtre.Hedef switch
    {
        AramaHedefi.Randevu => RandevuAra(filtre),
        AramaHedefi.Muayene => MuayeneAra(filtre),
        AramaHedefi.Asi => AsiAra(filtre),
        _ => HayvanAra(filtre)
    };

    private List<AramaSonucu> HayvanAra(AramaFiltresi f) =>
        _hayvanlar.Listele()
            .Where(h => HayvanUyuyor(h, f))
            .Select(h => Satir(null, h, null, $"{h.Irk}, {h.Yas} yaş, {h.Kilo:0.##} kg"))
            .ToList();

    private List<AramaSonucu> RandevuAra(AramaFiltresi f) =>
        _randevular.Listele()
            .Where(r => TarihUyuyor(r.BaslangicZamani, f)
                && HayvanUyuyor(r.Hayvan, f)
                && Iceriyor(r.Veteriner?.AdSoyad, f.VeterinerAdi)
                && (f.RandevuDurumu is null || r.Durum == f.RandevuDurumu))
            .OrderBy(r => r.BaslangicZamani)
            .Select(r => Satir(r.BaslangicZamani, r.Hayvan, r.Veteriner, $"{r.Durum.Metin()} - {r.Sebep}"))
            .ToList();

    private List<AramaSonucu> MuayeneAra(AramaFiltresi f) =>
        _muayeneler.Listele()
            .Where(m => TarihUyuyor(m.Tarih, f)
                && HayvanUyuyor(m.Hayvan, f)
                && Iceriyor(m.Veteriner?.AdSoyad, f.VeterinerAdi))
            .OrderByDescending(m => m.Tarih)
            .Select(m => Satir(m.Tarih, m.Hayvan, m.Veteriner, m.Teshis ?? m.Sikayet))
            .ToList();

    private List<AramaSonucu> AsiAra(AramaFiltresi f)
    {
        DateTime bugun = DateTime.Today;
        DateTime sonTarih = f.BitisTarihi ?? bugun.AddDays(YaklasanGun);

        return _asiKayitlari.SonrakiDozuGelenler(sonTarih)
            .Where(k => TarihUyuyor(k.SonrakiTarih!.Value, f)
                && HayvanUyuyor(k.Hayvan, f)
                && Iceriyor(k.Veteriner?.AdSoyad, f.VeterinerAdi)
                && f.AsiDurumu switch
                {
                    AsiDurumu.Geciken => k.SonrakiTarih < bugun,
                    AsiDurumu.Yaklasan => k.SonrakiTarih >= bugun,
                    _ => true
                })
            .Select(k => Satir(k.SonrakiTarih, k.Hayvan, k.Veteriner,
                $"{k.Asi!.Ad} - {(k.SonrakiTarih < bugun ? "gecikti" : "yaklaşıyor")}"))
            .ToList();
    }

    private static bool TarihUyuyor(DateTime tarih, AramaFiltresi f) =>
        (f.BaslangicTarihi is null || tarih.Date >= f.BaslangicTarihi.Value.Date)
        && (f.BitisTarihi is null || tarih.Date <= f.BitisTarihi.Value.Date);

    private static bool HayvanUyuyor(Hayvan? hayvan, AramaFiltresi f) =>
        hayvan is not null
        && (f.HayvanTuru is null || hayvan.Tur == f.HayvanTuru)
        && Iceriyor(hayvan.Ad, f.HayvanAdi)
        && Iceriyor(hayvan.Sahip?.AdSoyad, f.SahipAdi);

    private static bool Iceriyor(string? metin, string? aranan) =>
        string.IsNullOrWhiteSpace(aranan)
        || (metin is not null && Turkce.IndexOf(metin, aranan.Trim(), CompareOptions.IgnoreCase) >= 0);

    private static AramaSonucu Satir(DateTime? tarih, Hayvan? hayvan, Veteriner? veteriner, string aciklama) =>
        new(tarih, hayvan?.Ad ?? "", hayvan?.TurAdi ?? "", hayvan?.Sahip?.AdSoyad ?? "",
            hayvan?.Sahip?.Telefon ?? "", veteriner?.AdSoyad ?? "", aciklama);
}
