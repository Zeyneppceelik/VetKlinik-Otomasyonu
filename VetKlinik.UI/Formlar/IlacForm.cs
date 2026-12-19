using DevExpress.XtraEditors;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

public class IlacForm : KayitForm
{
    private readonly IlacServisi _servis;
    private readonly Ilac _ilac;

    private readonly TextEdit _ad = new();
    private readonly ComboBoxEdit _birim = new();
    private readonly SpinEdit _stok = Kontroller.Sayi(0, 1_000_000);
    private readonly SpinEdit _kritikStok = Kontroller.Sayi(0, 1_000_000);
    private readonly SpinEdit _birimFiyat = Kontroller.Sayi(0, 1_000_000, 2);

    public IlacForm(IlacServisi servis, Ilac ilac)
        : base(ilac.Id == 0 ? "Yeni İlaç" : "İlaç Düzenle", new Size(420, 290))
    {
        _servis = servis;
        _ilac = ilac;
        _birim.Properties.Items.AddRange(new[] { "Kutu", "Şişe", "Tablet", "Ampul", "Tüp" });

        Alan("İlaç adı", _ad);
        Alan("Birim", _birim);
        Alan("Stok miktarı", _stok);
        Alan("Kritik stok", _kritikStok);
        Alan("Birim fiyat (TL)", _birimFiyat);

        _ad.Text = ilac.Ad;
        _birim.Text = ilac.Birim;
        _stok.Value = ilac.StokMiktari;
        _kritikStok.Value = ilac.KritikStok;
        _birimFiyat.Value = ilac.BirimFiyat;
    }

    protected override void Kaydet()
    {
        _ilac.Ad = _ad.Text.Trim();
        _ilac.Birim = _birim.Text.Trim();
        _ilac.StokMiktari = (int)_stok.Value;
        _ilac.KritikStok = (int)_kritikStok.Value;
        _ilac.BirimFiyat = _birimFiyat.Value;

        if (_ilac.Id == 0)
            _servis.Ekle(_ilac);
        else
            _servis.Guncelle(_ilac);
    }
}
