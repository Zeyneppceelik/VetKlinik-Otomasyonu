using System.Linq.Expressions;
using VetKlinik.Business.Dogrulama;
using VetKlinik.Business.Exceptions;
using VetKlinik.DataAccess.Repositories;
using VetKlinik.Entities;
using VetKlinik.Entities.Enums;

namespace VetKlinik.Business.Servisler;

public class HayvanServisi : ServisBase<Hayvan>
{
    private readonly HayvanRepository _hayvanlar;
    private readonly RandevuRepository _randevular;

    public HayvanServisi(HayvanRepository repository, IValidator<Hayvan> validator, RandevuRepository randevular)
        : base(repository, validator)
    {
        _hayvanlar = repository;
        _randevular = randevular;
    }

    protected override string KayitAdi => "Hayvan";

    protected override Expression<Func<Hayvan, object?>>[] Iliskiler => new Expression<Func<Hayvan, object?>>[]
    {
        h => h.Sahip
    };

    /// <summary>Seçilen türe uygun alt sınıftan boş bir hayvan oluşturur.</summary>
    public static Hayvan YeniHayvan(HayvanTuru tur) => tur switch
    {
        HayvanTuru.Kedi => new Kedi(),
        HayvanTuru.Kopek => new Kopek(),
        HayvanTuru.Kus => new Kus(),
        _ => new DigerHayvan()
    };

    public List<Hayvan> SahibineGoreListele(int sahipId) => _hayvanlar.SahibineGoreListele(sahipId);

    public Hayvan GecmisiyleGetir(int hayvanId) =>
        _hayvanlar.GecmisiyleGetir(hayvanId) ?? throw new KayitBulunamadiException(KayitAdi, hayvanId);

    protected override void KayitKurallari(Hayvan hayvan)
    {
        if (hayvan.CipNo is not null
            && Repository.Listele(h => h.CipNo == hayvan.CipNo && h.Id != hayvan.Id).Count > 0)
            throw new DogrulamaException("Bu çip numarası başka bir hayvana ait.");
    }

    protected override void SilmeKurallari(Hayvan hayvan)
    {
        DateTime simdi = DateTime.Now;
        if (_randevular.Listele(r => r.HayvanId == hayvan.Id
                && r.Durum == RandevuDurumu.Planlandi && r.BitisZamani > simdi).Count > 0)
            throw new DogrulamaException($"{hayvan.Ad} silinemez: planlanmış randevusu var.");
    }
}
