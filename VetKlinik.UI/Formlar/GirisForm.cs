using DevExpress.XtraEditors;
using VetKlinik.Business;
using VetKlinik.Business.Servisler;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

public class GirisForm : KayitForm
{
    private readonly KullaniciServisi _servis;
    private readonly Oturum _oturum;

    private readonly TextEdit _ad = new();
    private readonly TextEdit _sifre = new();

    public GirisForm(KullaniciServisi servis, Oturum oturum) : base("VetKlinik - Giriş", new Size(380, 160))
    {
        _servis = servis;
        _oturum = oturum;
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = true;
        MaximizeBox = false;
        _sifre.Properties.UseSystemPasswordChar = true;

        Alan("Kullanıcı adı", _ad);
        Alan("Şifre", _sifre);

        KaydetButonu.Text = "Giriş";
        KaydetButonu.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Kullanici);
        AcceptButton = KaydetButonu;
    }

    protected override void Kaydet() => _oturum.Baslat(_servis.GirisYap(_ad.Text, _sifre.Text));
}
