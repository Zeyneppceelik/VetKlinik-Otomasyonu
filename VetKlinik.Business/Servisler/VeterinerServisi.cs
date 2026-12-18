using VetKlinik.Business.Dogrulama;
using VetKlinik.Business.Exceptions;
using VetKlinik.DataAccess.Repositories;
using VetKlinik.Entities;
using VetKlinik.Entities.Enums;

namespace VetKlinik.Business.Servisler;

public class VeterinerServisi : ServisBase<Veteriner>
{
    private readonly RandevuRepository _randevular;

    public VeterinerServisi(
        IRepository<Veteriner> repository, IValidator<Veteriner> validator, RandevuRepository randevular)
        : base(repository, validator)
    {
        _randevular = randevular;
    }

    protected override string KayitAdi => "Veteriner";

    protected override void KayitKurallari(Veteriner veteriner)
    {
        if (Repository.Listele(v => v.Telefon == veteriner.Telefon && v.Id != veteriner.Id).Count > 0)
            throw new DogrulamaException("Bu telefon numarasıyla kayıtlı başka bir veteriner var.");
    }

    protected override void SilmeKurallari(Veteriner veteriner)
    {
        DateTime simdi = DateTime.Now;
        if (_randevular.Listele(r => r.VeterinerId == veteriner.Id
                && r.Durum == RandevuDurumu.Planlandi && r.BitisZamani > simdi).Count > 0)
            throw new DogrulamaException($"{veteriner.AdSoyad} silinemez: planlanmış randevusu var.");
    }
}
