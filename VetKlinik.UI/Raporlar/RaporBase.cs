using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace VetKlinik.UI.Raporlar;

/// <summary>Raporların ortak sayfa düzeni ve tablo yardımcıları.</summary>
public abstract class RaporBase : XtraReport
{
    protected const float Genislik = 727F;

    private static readonly Color BaslikRengi = Color.FromArgb(31, 78, 121);

    protected RaporBase(string baslik, string altBaslik)
    {
        PaperKind = DXPaperKind.A4;
        Margins = new DXMargins(50, 50, 50, 50);
        Font = new DXFont("Segoe UI", 9.5F);
        DisplayName = baslik;

        var ust = new ReportHeaderBand { HeightF = 70 };
        ust.Controls.Add(Etiket("VetKlinik", 0, 14, BaslikRengi, DXFontStyle.Bold));
        ust.Controls.Add(Etiket($"{baslik}   {altBaslik}", 28, 11, Color.Black, DXFontStyle.Regular));
        Bands.Add(ust);

        var alt = new PageFooterBand { HeightF = 25 };
        alt.Controls.Add(new XRPageInfo
        {
            PageInfo = PageInfo.NumberOfTotal, TextFormatString = "Sayfa {0} / {1}",
            BoundsF = new RectangleF(0, 0, Genislik, 20), TextAlignment = TextAlignment.MiddleRight
        });
        Bands.Add(alt);
    }

    private static XRLabel Etiket(string metin, float y, float punto, Color renk, DXFontStyle stil) => new()
    {
        Text = metin, BoundsF = new RectangleF(0, y, Genislik, 26), ForeColor = renk,
        Font = new DXFont("Segoe UI", punto, stil)
    };

    protected static XRLabel BolumBasligi(string metin, float y) =>
        Etiket(metin, y, 11, BaslikRengi, DXFontStyle.Bold);

    /// <summary>Etiket ve değerden oluşan iki kolonlu tablo. Boş değerler yazılmaz.</summary>
    protected static XRTable BilgiTablosu(float y, params (string Etiket, string? Deger)[] satirlar) =>
        Tablo(y, new[] { 1F, 4F }, satirlar
            .Where(s => !string.IsNullOrWhiteSpace(s.Deger))
            .Select(s => new[] { s.Etiket, s.Deger! }), ilkKolonKalin: true);

    protected static XRTable ListeTablosu(
        float y, float[] oranlar, string[] basliklar, IEnumerable<string[]> satirlar)
    {
        XRTable tablo = Tablo(y, oranlar, satirlar.Prepend(basliklar));
        foreach (XRTableCell hucre in tablo.Rows[0].Cells)
        {
            hucre.BackColor = BaslikRengi;
            hucre.ForeColor = Color.White;
            hucre.Font = new DXFont("Segoe UI", 9.5F, DXFontStyle.Bold);
        }
        return tablo;
    }

    private static XRTable Tablo(
        float y, float[] oranlar, IEnumerable<string[]> satirlar, bool ilkKolonKalin = false)
    {
        var tablo = new XRTable { BoundsF = new RectangleF(0, y, Genislik, 22) };
        tablo.BeginInit();

        foreach (string[] degerler in satirlar)
        {
            var satir = new XRTableRow { HeightF = 22 };
            for (int i = 0; i < degerler.Length; i++)
            {
                var hucre = new XRTableCell
                {
                    Text = degerler[i], Weight = oranlar[i], Multiline = true, WordWrap = true, CanGrow = true,
                    Borders = BorderSide.All, BorderColor = Color.LightGray, Padding = new PaddingInfo(6, 6, 3, 3),
                    TextAlignment = TextAlignment.MiddleLeft
                };
                if (ilkKolonKalin && i == 0)
                    hucre.Font = new DXFont("Segoe UI", 9.5F, DXFontStyle.Bold);
                satir.Cells.Add(hucre);
            }
            tablo.Rows.Add(satir);
        }

        tablo.EndInit();
        tablo.HeightF = tablo.Rows.Count * 22;
        return tablo;
    }
}
