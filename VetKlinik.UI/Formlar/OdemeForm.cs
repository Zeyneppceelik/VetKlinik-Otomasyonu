using DevExpress.XtraEditors;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.Entities.Enums;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

public class OdemeForm : KayitForm
{
    private readonly MuayeneServisi _servis;
    private readonly Muayene _muayene;

    private readonly SpinEdit _tutar = Kontroller.Sayi(0, 10_000_000, 2);
    private readonly ImageComboBoxEdit _tip = Kontroller.EnumSecimi<OdemeTipi>(t => t.ToString());

    public OdemeForm(MuayeneServisi servis, Muayene muayene)
        : base($"Ödeme Al - {muayene.Hayvan?.Ad}", new Size(400, 210))
    {
        _servis = servis;
        _muayene = muayene;

        Alan("Muayene ücreti", new LabelControl { Text = $"{muayene.Ucret:N2} TL" });
        Alan("Kalan tutar", new LabelControl { Text = $"{muayene.KalanTutar:N2} TL" });
        Alan("Alınan tutar (TL)", _tutar);
        Alan("Ödeme tipi", _tip);

        _tutar.Value = muayene.KalanTutar;
    }

    protected override void Kaydet() => _servis.OdemeEkle(new Odeme
    {
        MuayeneId = _muayene.Id, Tutar = _tutar.Value, OdemeTipi = (OdemeTipi)_tip.EditValue
    });
}
