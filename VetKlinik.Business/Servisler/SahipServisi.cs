using System.Linq.Expressions;
using VetKlinik.Business.Dogrulama;
using VetKlinik.Business.Exceptions;
using VetKlinik.DataAccess.Repositories;
using VetKlinik.Entities;

namespace VetKlinik.Business.Servisler;

public class SahipServisi : ServisBase<Sahip>
{
    private readonly HayvanRepository _hayvanlar;

    public SahipServisi(IRepository<Sahip> repository, IValidator<Sahip> validator, HayvanRepository hayvanlar)
        : base(repository, validator)
    {
        _hayvanlar = hayvanlar;
    }

    protected override string KayitAdi => "Sahip";

    protected override Expression<Func<Sahip, object?>>[] Iliskiler => new Expression<Func<Sahip, object?>>[]
    {
        s => s.Hayvanlar.Where(h => h.AktifMi)
    };

    protected override void KayitKurallari(Sahip sahip)
    {
        if (Repository.Listele(s => s.Telefon == sahip.Telefon && s.Id != sahip.Id).Count > 0)
            throw new DogrulamaException("Bu telefon numarasıyla kayıtlı başka bir sahip var.");
    }

    protected override void SilmeKurallari(Sahip sahip)
    {
        if (_hayvanlar.SahibineGoreListele(sahip.Id).Count > 0)
            throw new DogrulamaException($"{sahip.AdSoyad} silinemez: kayıtlı hayvanı var.");
    }
}
