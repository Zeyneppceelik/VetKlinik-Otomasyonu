using System.Linq.Expressions;
using VetKlinik.Business.Dogrulama;
using VetKlinik.Business.Exceptions;
using VetKlinik.DataAccess.Repositories;
using VetKlinik.Entities;
using VetKlinik.Entities.Enums;

namespace VetKlinik.Business.Servisler;

public class RandevuServisi : ServisBase<Randevu>
{
    private readonly RandevuRepository _randevular;
    private readonly IRepository<Muayene> _muayeneler;

    public RandevuServisi(
        RandevuRepository repository, IValidator<Randevu> validator, MuayeneRepository muayeneler)
        : base(repository, validator)
    {
        _randevular = repository;
        _muayeneler = muayeneler;
    }

    protected override string KayitAdi => "Randevu";

    protected override Expression<Func<Randevu, object?>>[] Iliskiler => new Expression<Func<Randevu, object?>>[]
    {
        r => r.Hayvan!.Sahip, r => r.Veteriner
    };

    public List<Randevu> TarihAraligindaListele(DateTime baslangic, DateTime bitis) =>
        _randevular.TarihAraligindaListele(baslangic, bitis);

    public List<Randevu> BugunkuRandevular() =>
        TarihAraligindaListele(DateTime.Today, DateTime.Today.AddDays(1));

    protected override void KayitKurallari(Randevu randevu)
    {
        // İptal edilen randevu saat tutmaz.
        if (randevu.Durum == RandevuDurumu.Iptal)
            return;

        if (_randevular.CakismaVarMi(
                randevu.VeterinerId, randevu.BaslangicZamani, randevu.BitisZamani, randevu.Id))
            throw new RandevuCakismaException(randevu.BaslangicZamani, randevu.BitisZamani);
    }

    protected override void SilmeKurallari(Randevu randevu)
    {
        if (_muayeneler.Listele(m => m.RandevuId == randevu.Id).Count > 0)
            throw new DogrulamaException("Muayenesi açılmış randevu silinemez.");
    }
}
