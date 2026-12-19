using DevExpress.XtraReports.UI;
using VetKlinik.Business;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.UI.Ortak;
using VetKlinik.UI.Raporlar;

namespace VetKlinik.UI.Formlar;

public class MuayenelerForm : ListeForm<Muayene>
{
    private readonly FormFabrikasi _formlar;

    public MuayenelerForm(MuayeneServisi servis, Oturum oturum, FormFabrikasi formlar) : base(servis, "Muayeneler")
    {
        _formlar = formlar;

        View.Kolon(nameof(Muayene.Tarih), "Tarih", 110, Kontroller.TarihSaatBicimi);
        View.Kolon("Hayvan.Ad", "Hayvan", 90);
        View.Kolon("Hayvan.Sahip.AdSoyad", "Sahibi", 120);
        View.Kolon("Veteriner.AdSoyad", "Veteriner", 120);
        View.Kolon(nameof(Muayene.Sikayet), "Şikayet", 180);
        View.Kolon(nameof(Muayene.Teshis), "Teşhis", 180);
        View.Kolon(nameof(Muayene.Ucret), "Ücret", 90, Kontroller.ParaBicimi);
        View.Kolon(nameof(Muayene.KalanTutar), "Kalan", 90, Kontroller.ParaBicimi);

        EkleButonu.Enabled = DuzenleButonu.Enabled = SilButonu.Enabled = oturum.MuayeneYazabilirMi;

        ButonEkle("Ödeme Al", Simgeler.Odeme, () => SeciliyleCalis(muayene =>
        {
            if (_formlar.DialogAc<OdemeForm>(this, servis.GetirId(muayene.Id)))
                VerileriYukle();
        }));

        ButonEkle("Rapor / Fatura", Simgeler.Yazdir, () => SeciliyleCalis(muayene =>
        {
            using var rapor = new MuayeneRaporu(servis.GetirId(muayene.Id));
            using var arac = new ReportPrintTool(rapor);
            arac.ShowRibbonPreviewDialog();
        }));
    }

    protected override string KayitMetni(Muayene muayene) =>
        $"{muayene.Hayvan?.Ad} için {muayene.Tarih:dd.MM.yyyy} tarihli muayene";

    protected override bool KayitFormuAc(Muayene? muayene) =>
        _formlar.DialogAc<MuayeneForm>(this, muayene ?? new Muayene());
}
