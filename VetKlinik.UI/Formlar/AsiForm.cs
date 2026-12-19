using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using VetKlinik.Business;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.Entities.Enums;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

public class AsiForm : KayitForm
{
    private readonly AsiServisi _servis;
    private readonly Asi _asi;

    private readonly TextEdit _ad = new();
    private readonly ImageComboBoxEdit _hedefTur = Kontroller.EnumSecimi<HayvanTuru>(t => t.Metin());
    private readonly SpinEdit _tekrar = Kontroller.Sayi(0, 3650);

    public AsiForm(AsiServisi servis, Asi asi)
        : base(asi.Id == 0 ? "Yeni Aşı" : "Aşı Düzenle", new Size(420, 200))
    {
        _servis = servis;
        _asi = asi;
        _hedefTur.Properties.Items.Insert(0, new ImageComboBoxItem("Tüm türler", null, -1));

        Alan("Aşı adı", _ad);
        Alan("Hedef tür", _hedefTur);
        Alan("Tekrar (gün, 0: tek doz)", _tekrar);

        _ad.Text = asi.Ad;
        _hedefTur.EditValue = asi.HedefTur;
        _tekrar.Value = asi.TekrarAraligiGun;
    }

    protected override void Kaydet()
    {
        _asi.Ad = _ad.Text.Trim();
        _asi.HedefTur = _hedefTur.EditValue as HayvanTuru?;
        _asi.TekrarAraligiGun = (int)_tekrar.Value;

        if (_asi.Id == 0)
            _servis.Ekle(_asi);
        else
            _servis.Guncelle(_asi);
    }
}
