using VetKlinik.Business.Dogrulama;
using VetKlinik.Business.Exceptions;
using VetKlinik.DataAccess.Repositories;
using VetKlinik.Entities;

namespace VetKlinik.Business.Servisler;

/// <summary>Aşı tanımlarını ve hayvanlara uygulanan aşı kayıtlarını yönetir.</summary>
public class AsiServisi : ServisBase<Asi>
{
    private readonly AsiKaydiRepository _kayitlar;
    private readonly HayvanRepository _hayvanlar;
    private readonly IValidator<AsiKaydi> _kayitValidator;

    public AsiServisi(
        IRepository<Asi> repository,
        IValidator<Asi> validator,
        AsiKaydiRepository kayitlar,
        HayvanRepository hayvanlar,
        IValidator<AsiKaydi> kayitValidator)
        : base(repository, validator)
    {
        _kayitlar = kayitlar;
        _hayvanlar = hayvanlar;
        _kayitValidator = kayitValidator;
    }

    protected override string KayitAdi => "Aşı";

    public List<AsiKaydi> KayitlariListele() =>
        _kayitlar.Listele(null, k => k.Hayvan!.Sahip, k => k.Asi, k => k.Veteriner);

    public AsiKaydi KayitGetir(int kayitId) => AktifAsiKaydi(kayitId);

    public void KayitEkle(AsiKaydi kayit)
    {
        KaydiHazirla(kayit);
        _kayitlar.Ekle(kayit);
    }

    public void KayitGuncelle(AsiKaydi kayit)
    {
        AktifAsiKaydi(kayit.Id);
        KaydiHazirla(kayit);
        _kayitlar.Guncelle(kayit);
    }

    public void KayitSil(int kayitId) => _kayitlar.Sil(AktifAsiKaydi(kayitId));

    /// <summary>Bugünden itibaren verilen gün sayısı içinde zamanı gelecek aşılar.</summary>
    public List<AsiKaydi> YaklasanAsilar(int gun = 30) =>
        _kayitlar.SonrakiDozuGelenler(DateTime.Today.AddDays(gun))
            .Where(k => k.SonrakiTarih >= DateTime.Today)
            .ToList();

    public List<AsiKaydi> GecikenAsilar() =>
        _kayitlar.SonrakiDozuGelenler(DateTime.Today.AddDays(-1));

    /// <summary>Hayvanın türüne göre yapılması gereken ama hiç yapılmamış aşılar.</summary>
    public List<string> EksikAsilar(int hayvanId)
    {
        Hayvan hayvan = _hayvanlar.GecmisiyleGetir(hayvanId)
            ?? throw new KayitBulunamadiException("Hayvan", hayvanId);

        return hayvan.VarsayilanAsiListesi()
            .Except(hayvan.AsiKayitlari.Select(k => k.Asi!.Ad))
            .ToList();
    }

    protected override void KayitKurallari(Asi asi)
    {
        if (Repository.Listele(a => a.Ad == asi.Ad && a.Id != asi.Id).Count > 0)
            throw new DogrulamaException("Bu adla kayıtlı başka bir aşı var.");
    }

    private void KaydiHazirla(AsiKaydi kayit)
    {
        Dogrula(_kayitValidator, kayit);

        Asi asi = AktifKaydiGetir(kayit.AsiId);
        Hayvan hayvan = _hayvanlar.GetirId(kayit.HayvanId)
            ?? throw new KayitBulunamadiException("Hayvan", kayit.HayvanId);

        if (asi.HedefTur is not null && asi.HedefTur != hayvan.Tur)
            throw new DogrulamaException($"{asi.Ad} aşısı {hayvan.TurAdi.ToLower()} türüne uygulanamaz.");

        if (kayit.SonrakiTarih is null && asi.TekrarAraligiGun > 0)
            kayit.SonrakiTarih = kayit.UygulamaTarihi.AddDays(asi.TekrarAraligiGun);
    }

    private AsiKaydi AktifAsiKaydi(int id)
    {
        AsiKaydi? kayit = _kayitlar.GetirId(id);
        return kayit is { AktifMi: true } ? kayit : throw new KayitBulunamadiException("Aşı uygulaması", id);
    }
}
