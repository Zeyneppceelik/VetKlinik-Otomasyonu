using System.Globalization;
using DevExpress.XtraCharts;

namespace VetKlinik.UI.Raporlar;

/// <summary>Gösterge panelinde ve aylık raporda ortak kullanılan grafik serileri.</summary>
public static class Grafikler
{
    public static Series GelirSerisi(IReadOnlyDictionary<int, decimal> aylikGelir)
    {
        string[] aylar = CultureInfo.GetCultureInfo("tr-TR").DateTimeFormat.AbbreviatedMonthNames;
        Series seri = SutunSerisi("Tahsilat", Color.FromArgb(46, 117, 182), "{V:#,##0}");

        foreach ((int ay, decimal tutar) in aylikGelir.OrderBy(g => g.Key))
            seri.Points.Add(new SeriesPoint(aylar[ay - 1], (double)tutar));

        return seri;
    }

    public static Series TurSerisi(IReadOnlyDictionary<string, int> turDagilimi)
    {
        Series seri = SutunSerisi("Hayvan", Color.FromArgb(84, 150, 110), "{V:0}");

        foreach ((string tur, int adet) in turDagilimi.OrderByDescending(t => t.Value))
            seri.Points.Add(new SeriesPoint(tur, adet));

        return seri;
    }

    /// <summary>Değerler sütunların üzerinde yazdığı için sayı ekseni gösterilmez.</summary>
    public static void EksenleriSadelestir(Diagram? diyagram)
    {
        if (diyagram is not XYDiagram xy)
            return;

        xy.AxisY.Visibility = DevExpress.Utils.DefaultBoolean.False;
        xy.AxisY.GridLines.Visible = false;
        xy.AxisX.Tickmarks.Visible = false;
        xy.AxisX.Tickmarks.MinorVisible = false;
        xy.DefaultPane.BorderVisible = false;
    }

    private static Series SutunSerisi(string ad, Color renk, string etiketBicimi)
    {
        var seri = new Series(ad, ViewType.Bar)
        {
            ArgumentScaleType = ScaleType.Qualitative,
            LabelsVisibility = DevExpress.Utils.DefaultBoolean.True
        };
        seri.Label.TextPattern = etiketBicimi;
        ((BarSeriesLabel)seri.Label).Position = BarSeriesLabelPosition.Top;

        var gorunum = (BarSeriesView)seri.View;
        gorunum.Color = renk;
        gorunum.FillStyle.FillMode = FillMode.Solid;
        gorunum.BarWidth = 0.6;
        return seri;
    }
}
