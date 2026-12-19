using DevExpress.XtraEditors;
using VetKlinik.Business.Exceptions;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.Entities.Enums;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

public class KullaniciForm : KayitForm
{
    private readonly KullaniciServisi _servis;
    private readonly Kullanici _kullanici;

    private readonly TextEdit _ad = new();
    private readonly ImageComboBoxEdit _rol = Kontroller.EnumSecimi<KullaniciRolu>(r => r.ToString());
    private readonly TextEdit _sifre = new();
    private readonly TextEdit _sifreTekrar = new();

    public KullaniciForm(KullaniciServisi servis, Kullanici kullanici)
        : base(kullanici.Id == 0 ? "Yeni Kullanıcı" : "Kullanıcı Düzenle", new Size(420, 230))
    {
        _servis = servis;
        _kullanici = kullanici;
        _sifre.Properties.UseSystemPasswordChar = true;
        _sifreTekrar.Properties.UseSystemPasswordChar = true;
        if (kullanici.Id != 0)
            _sifre.Properties.NullValuePrompt = "Değişmeyecekse boş bırakın";

        Alan("Kullanıcı adı", _ad);
        Alan("Rol", _rol);
        Alan("Şifre", _sifre);
        Alan("Şifre (tekrar)", _sifreTekrar);

        _ad.Text = kullanici.KullaniciAdi;
        _rol.EditValue = kullanici.Rol;
    }

    protected override void Kaydet()
    {
        if (_sifre.Text != _sifreTekrar.Text)
            throw new DogrulamaException("Şifreler aynı değil.");

        var rol = (KullaniciRolu)_rol.EditValue;

        if (_kullanici.Id == 0)
        {
            _servis.Olustur(_ad.Text, _sifre.Text, rol);
            return;
        }

        _servis.BilgileriGuncelle(_kullanici.Id, _ad.Text, rol, _sifre.Text.Length > 0 ? _sifre.Text : null);
    }
}
