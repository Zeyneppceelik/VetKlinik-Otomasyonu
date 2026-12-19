using DevExpress.XtraEditors;
using DevExpress.XtraPrinting.Preview;
using DevExpress.XtraReports.UI;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.UI.Ortak;
using VetKlinik.UI.Raporlar;

namespace VetKlinik.UI.Formlar;

public class RaporlarForm : BaseForm
{
    private readonly RaporServisi _raporlar;
    private readonly MuayeneServisi _muayeneler;
    private readonly DocumentViewer _gorunum = new() { Dock = DockStyle.Fill };
    private readonly DateEdit _ay = new() { Width = 140, Margin = new Padding(0, 1, 6, 0) };
    private XtraReport? _rapor;

    public RaporlarForm(RaporServisi raporlar, MuayeneServisi muayeneler)
    {
        _raporlar = raporlar;
        _muayeneler = muayeneler;
        Text = "Raporlar";

        _ay.Properties.VistaCalendarViewStyle = DevExpress.XtraEditors.VistaCalendarViewStyle.YearView;
        _ay.Properties.VistaCalendarInitialViewStyle = DevExpress.XtraEditors.VistaCalendarInitialViewStyle.YearView;
        _ay.Properties.MaskSettings.Set("mask", "MMMM yyyy");
        _ay.Properties.UseMaskAsDisplayFormat = true;
        _ay.DateTime = DateTime.Today;

        Controls.Add(_gorunum);
        Controls.Add(Kontroller.AracCubugu(
            _ay,
            Kontroller.Buton("Aylık Raporu Göster", Simgeler.Rapor, (_, _) => Goster()),
            Kontroller.Buton("PDF Kaydet", Simgeler.Kaydet, (_, _) => PdfKaydet()),
            Kontroller.Buton("Yazdır", Simgeler.Yazdir, (_, _) => Yazdir())));

        Shown += (_, _) => Goster();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _rapor?.Dispose();
        base.Dispose(disposing);
    }

    private void Goster() => Calistir(() =>
    {
        var ay = new DateTime(_ay.DateTime.Year, _ay.DateTime.Month, 1);
        DateTime sonraki = ay.AddMonths(1);
        List<Muayene> muayeneler = _muayeneler.Listele(m => m.Tarih >= ay && m.Tarih < sonraki);

        XtraReport? eski = _rapor;
        _rapor = new AylikRapor(ay, muayeneler, _raporlar.AylikGelir(ay.Year), _raporlar.TurDagilimi());
        _gorunum.DocumentSource = _rapor;
        _rapor.CreateDocument();
        eski?.Dispose();
    });

    private void PdfKaydet()
    {
        using var pencere = new SaveFileDialog
        {
            Filter = "PDF dosyası (*.pdf)|*.pdf", FileName = $"Aylık Rapor {_ay.DateTime:yyyy-MM}.pdf"
        };

        if (_rapor is not null && pencere.ShowDialog(this) == DialogResult.OK
            && Calistir(() => _rapor.ExportToPdf(pencere.FileName)))
            Mesaj.Bilgi(this, "Rapor PDF olarak kaydedildi.");
    }

    private void Yazdir() => Calistir(() =>
    {
        if (_rapor is null)
            return;

        using var arac = new ReportPrintTool(_rapor);
        arac.PrintDialog();
    });
}
