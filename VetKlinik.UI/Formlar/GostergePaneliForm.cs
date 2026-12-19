using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.UI.Ortak;
using VetKlinik.UI.Raporlar;

namespace VetKlinik.UI.Formlar;

public class GostergePaneliForm : BaseForm
{
    private readonly RandevuServisi _randevular;
    private readonly AsiServisi _asilar;
    private readonly IlacServisi _ilaclar;
    private readonly RaporServisi _raporlar;

    private readonly TileItem _randevuKutusu;
    private readonly TileItem _yaklasanKutusu;
    private readonly TileItem _gecikenKutusu;
    private readonly TileItem _stokKutusu;
    private readonly ChartControl _gelirGrafigi = new() { Dock = DockStyle.Fill };
    private readonly ChartControl _turGrafigi = new() { Dock = DockStyle.Fill };
    private readonly GridControl _randevuGrid;

    /// <summary>Bir kutuya tıklanınca açılması istenen ekranın form tipi.</summary>
    public event Action<Type>? EkranIstendi;

    public GostergePaneliForm(
        RandevuServisi randevular, AsiServisi asilar, IlacServisi ilaclar, RaporServisi raporlar)
    {
        _randevular = randevular;
        _asilar = asilar;
        _ilaclar = ilaclar;
        _raporlar = raporlar;
        Text = "Gösterge Paneli";

        _randevuKutusu = Kutu("Bugünkü randevu", Color.FromArgb(46, 117, 182), typeof(RandevuTakvimiForm));
        _yaklasanKutusu = Kutu("30 gün içinde aşı", Color.FromArgb(62, 125, 88), typeof(AsiTakibiForm));
        _gecikenKutusu = Kutu("Geciken aşı", Color.FromArgb(176, 58, 46), typeof(AsiTakibiForm));
        _stokKutusu = Kutu("Kritik stok", Color.FromArgb(156, 93, 20), typeof(IlaclarForm));

        var kutular = new TileControl
        {
            Dock = DockStyle.Top, Height = 124, ItemSize = 100, AllowDrag = false, Padding = new Padding(12),
            ShowGroupText = false, IndentBetweenItems = 10, AnimateArrival = false,
            HorizontalContentAlignment = DevExpress.Utils.HorzAlignment.Near
        };
        var grup = new TileGroup();
        foreach (TileItem kutu in new[] { _randevuKutusu, _yaklasanKutusu, _gecikenKutusu, _stokKutusu })
            grup.Items.Add(kutu);
        kutular.Groups.Add(grup);

        GridView view = Kontroller.GridOlustur(out _randevuGrid, arama: false);
        view.Kolon(nameof(Randevu.BaslangicZamani), "Saat", 60, "HH:mm");
        view.Kolon("Hayvan.Ad", "Hayvan");
        view.Kolon("Hayvan.Sahip.AdSoyad", "Sahibi", 130);
        view.Kolon("Veteriner.AdSoyad", "Veteriner", 130);
        view.Kolon(nameof(Randevu.Sebep), "Sebep", 160);
        view.Kolon(nameof(Randevu.Durum), "Durum", 80);

        var alt = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Padding = new Padding(8) };
        alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        alt.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        alt.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        alt.Controls.Add(Bolum($"{DateTime.Today.Year} aylık tahsilat (TL)", _gelirGrafigi), 0, 0);
        alt.Controls.Add(Bolum("Tür dağılımı", _turGrafigi), 1, 0);
        GroupControl randevuBolumu = Bolum("Bugünün randevuları", _randevuGrid);
        alt.Controls.Add(randevuBolumu, 0, 1);
        alt.SetColumnSpan(randevuBolumu, 2);

        Controls.Add(alt);
        Controls.Add(kutular);
    }

    public override void VerileriYukle() => Calistir(() =>
    {
        List<Randevu> bugun = _randevular.BugunkuRandevular();
        _randevuGrid.DataSource = bugun;

        SayiYaz(_randevuKutusu, bugun.Count);
        SayiYaz(_yaklasanKutusu, _asilar.YaklasanAsilar().Count);
        SayiYaz(_gecikenKutusu, _asilar.GecikenAsilar().Count);
        SayiYaz(_stokKutusu, _ilaclar.KritikStoktakiler().Count);

        GrafikDoldur(_gelirGrafigi, Grafikler.GelirSerisi(_raporlar.AylikGelir(DateTime.Today.Year)));
        GrafikDoldur(_turGrafigi, Grafikler.TurSerisi(_raporlar.TurDagilimi()));
    });

    private TileItem Kutu(string baslik, Color renk, Type ekran)
    {
        var kutu = new TileItem { ItemSize = TileItemSize.Wide };
        kutu.AppearanceItem.Normal.BackColor = renk;
        kutu.AppearanceItem.Normal.ForeColor = Color.White;
        kutu.AppearanceItem.Normal.BorderColor = renk;
        kutu.Elements.Add(new TileItemElement { Text = baslik, TextAlignment = TileItemContentAlignment.TopLeft });

        var sayi = new TileItemElement { Text = "0", TextAlignment = TileItemContentAlignment.BottomLeft };
        sayi.Appearance.Normal.Font = new Font("Segoe UI", 24F);
        sayi.Appearance.Normal.Options.UseFont = true;
        kutu.Elements.Add(sayi);

        kutu.ItemClick += (_, _) => EkranIstendi?.Invoke(ekran);
        return kutu;
    }

    private static void SayiYaz(TileItem kutu, int sayi) => kutu.Elements[1].Text = sayi.ToString();

    private static GroupControl Bolum(string baslik, Control icerik)
    {
        var bolum = new GroupControl { Text = baslik, Dock = DockStyle.Fill, Margin = new Padding(4) };
        bolum.Controls.Add(icerik);
        return bolum;
    }

    private static void GrafikDoldur(ChartControl grafik, Series seri)
    {
        grafik.Series.Clear();
        grafik.Series.Add(seri);
        grafik.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
        grafik.CrosshairEnabled = DevExpress.Utils.DefaultBoolean.False;
        grafik.AutoLayout = false; // Dar alanda eksen etiketleri gizlenmesin.
        Grafikler.EksenleriSadelestir(grafik.Diagram);
    }
}
