using System.Linq.Expressions;
using VetKlinik.Business.Dogrulama;
using VetKlinik.Business.Exceptions;
using VetKlinik.DataAccess.Repositories;
using VetKlinik.Entities;

namespace VetKlinik.Business.Servisler;

public class MuayeneServisi : ServisBase<Muayene>
{
    private readonly MuayeneRepository _muayeneler;
    private readonly IRepository<Ilac> _ilaclar;
    private readonly IRepository<Odeme> _odemeler;
    private readonly IValidator<Odeme> _odemeValidator;

    public MuayeneServisi(
        MuayeneRepository repository,
        IValidator<Muayene> validator,
        IRepository<Ilac> ilaclar,
        IRepository<Odeme> odemeler,
        IValidator<Odeme> odemeValidator)
        : base(repository, validator)
    {
        _muayeneler = repository;
        _ilaclar = ilaclar;
        _odemeler = odemeler;
        _odemeValidator = odemeValidator;
    }

    protected override string KayitAdi => "Muayene";

    protected override Expression<Func<Muayene, object?>>[] Iliskiler => new Expression<Func<Muayene, object?>>[]
    {
        m => m.Hayvan!.Sahip, m => m.Veteriner, m => m.Odemeler
    };

    /// <summary>Muayeneyi reçetesi ve ödemeleriyle birlikte getirir.</summary>
    public override Muayene GetirId(int id) =>
        _muayeneler.DetayliGetir(id) ?? throw new KayitBulunamadiException(KayitAdi, id);

    public override void Ekle(Muayene muayene)
    {
        Denetle(muayene);
        StokluKaydet(muayene, Array.Empty<ReceteKalemi>());
    }

    public override void Guncelle(Muayene muayene)
    {
        AktifKaydiGetir(muayene.Id);
        Muayene eski = GetirId(muayene.Id);
        Denetle(muayene);

        if (muayene.Ucret < eski.OdenenTutar)
            throw new DogrulamaException($"Ücret, alınan ödemelerin toplamından ({eski.OdenenTutar:N2} TL) az olamaz.");

        StokluKaydet(muayene, eski.ReceteKalemleri);
    }

    public override void Sil(int id)
    {
        AktifKaydiGetir(id);
        Muayene muayene = GetirId(id);

        if (muayene.OdenenTutar > 0)
            throw new DogrulamaException("Ödemesi alınmış muayene silinemez.");

        _muayeneler.StokIadesiyleSil(
            muayene, StokFarki(muayene.ReceteKalemleri, Array.Empty<ReceteKalemi>()));
    }

    public void OdemeEkle(Odeme odeme)
    {
        Dogrula(_odemeValidator, odeme);

        AktifKaydiGetir(odeme.MuayeneId);
        decimal kalan = GetirId(odeme.MuayeneId).KalanTutar;
        if (odeme.Tutar > kalan)
            throw new DogrulamaException($"Ödeme, kalan tutardan ({kalan:N2} TL) fazla olamaz.");

        _odemeler.Ekle(odeme);
    }

    protected override void KayitKurallari(Muayene muayene)
    {
        if (muayene.RandevuId is int randevuId
            && Repository.Listele(m => m.RandevuId == randevuId && m.Id != muayene.Id).Count > 0)
            throw new DogrulamaException("Bu randevu için zaten bir muayene kaydı var.");
    }

    private void StokluKaydet(Muayene muayene, IEnumerable<ReceteKalemi> eskiKalemler)
    {
        int? yetersizIlacId = _muayeneler.Kaydet(muayene, StokFarki(eskiKalemler, muayene.ReceteKalemleri));

        if (yetersizIlacId is int ilacId)
        {
            Ilac ilac = _ilaclar.GetirId(ilacId) ?? throw new KayitBulunamadiException("İlaç", ilacId);
            throw new YetersizStokException(ilac.Ad, ilac.StokMiktari, ilac.Birim);
        }
    }

    /// <summary>Reçete değişince stoktan düşülecek (pozitif) veya iade edilecek (negatif) miktarlar.</summary>
    private static Dictionary<int, int> StokFarki(
        IEnumerable<ReceteKalemi> eskiKalemler, IEnumerable<ReceteKalemi> yeniKalemler)
    {
        var fark = new Dictionary<int, int>();

        foreach (ReceteKalemi kalem in yeniKalemler)
            fark[kalem.IlacId] = fark.GetValueOrDefault(kalem.IlacId) + kalem.Miktar;

        foreach (ReceteKalemi kalem in eskiKalemler)
            fark[kalem.IlacId] = fark.GetValueOrDefault(kalem.IlacId) - kalem.Miktar;

        return fark;
    }
}
