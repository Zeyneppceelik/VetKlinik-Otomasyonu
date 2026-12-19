using DevExpress.XtraCharts;
using DevExpress.XtraReports.UI;
using VetKlinik.Entities;

namespace VetKlinik.UI.Raporlar;

public class AylikRapor : RaporBase
{
    public AylikRapor(
        DateTime ay, IReadOnlyList<Muayene> muayeneler, IReadOnlyDictionary<int, decimal> yillikGelir,
        IReadOnlyDictionary<string, int> turDagilimi)
        : base("Aylık Rapor", ay.ToString("MMMM yyyy"))
    {
        var ozet = new DetailBand { HeightF = 490 };
        ozet.Controls.Add(BilgiTablosu(0,
            ("Muayene sayısı", muayeneler.Count.ToString()),
            ("Muayene ücretleri", $"{muayeneler.Sum(m => m.Ucret):N2} TL"),
            ("Tahsil edilen", $"{yillikGelir[ay.Month]:N2} TL")));

        ozet.Controls.Add(BolumBasligi($"{ay.Year} yılı aylık tahsilat (TL)", 85));
        ozet.Controls.Add(Grafik(112, Grafikler.GelirSerisi(yillikGelir)));
        ozet.Controls.Add(BolumBasligi("Kayıtlı hayvanların tür dağılımı", 305));
        ozet.Controls.Add(Grafik(332, Grafikler.TurSerisi(turDagilimi), 150));
        Bands.Add(ozet);

        if (muayeneler.Count == 0)
            return;

        var liste = new ReportFooterBand { HeightF = 70 };
        liste.Controls.Add(BolumBasligi("Muayeneler", 5));
        liste.Controls.Add(ListeTablosu(33, new[] { 1.2F, 1.2F, 1.8F, 1.8F, 3F, 1.3F },
            new[] { "Tarih", "Hayvan", "Sahibi", "Veteriner", "Teşhis", "Ücret" },
            muayeneler.OrderBy(m => m.Tarih).Select(m => new[]
            {
                m.Tarih.ToString("dd.MM.yyyy"), m.Hayvan?.Ad ?? "", m.Hayvan?.Sahip?.AdSoyad ?? "",
                m.Veteriner?.AdSoyad ?? "", m.Teshis ?? "-", $"{m.Ucret:N2} TL"
            })));
        Bands.Add(liste);
    }

    private static XRChart Grafik(float y, Series seri, float yukseklik = 185)
    {
        var grafik = new XRChart { BoundsF = new RectangleF(0, y, Genislik, yukseklik) };
        grafik.Series.Add(seri);
        grafik.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
        Grafikler.EksenleriSadelestir(grafik.Diagram);
        return grafik;
    }
}
