using VetKlinik.DataAccess.Repositories;
using VetKlinik.Entities;

namespace VetKlinik.Business.Servisler;

public class RaporServisi
{
    private readonly HayvanRepository _hayvanlar;
    private readonly IRepository<Odeme> _odemeler;

    public RaporServisi(HayvanRepository hayvanlar, IRepository<Odeme> odemeler)
    {
        _hayvanlar = hayvanlar;
        _odemeler = odemeler;
    }

    /// <summary>Tür adı → hayvan sayısı.</summary>
    public Dictionary<string, int> TurDagilimi() =>
        _hayvanlar.Listele()
            .GroupBy(h => h.TurAdi)
            .ToDictionary(g => g.Key, g => g.Count());

    /// <summary>Ay numarası → tahsil edilen tutar. Geliri olmayan aylar 0 olarak yer alır.</summary>
    public Dictionary<int, decimal> AylikGelir(int yil)
    {
        var baslangic = new DateTime(yil, 1, 1);
        DateTime bitis = baslangic.AddYears(1);

        ILookup<int, decimal> tutarlar = _odemeler
            .Listele(o => o.Tarih >= baslangic && o.Tarih < bitis)
            .ToLookup(o => o.Tarih.Month, o => o.Tutar);

        return Enumerable.Range(1, 12).ToDictionary(ay => ay, ay => tutarlar[ay].Sum());
    }
}
