using DevExpress.XtraEditors;
using VetKlinik.Business;
using VetKlinik.Business.Exceptions;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities.Enums;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

/// <summary>Hiç kullanıcı yokken açılır ve yönetici hesabını oluşturur.</summary>
public class IlkKurulumForm : KayitForm
{
    private readonly KullaniciServisi _kullanicilar;
    private readonly VeritabaniServisi _veritabani;
    private readonly Oturum _oturum;

    private readonly TextEdit _ad = new();
    private readonly TextEdit _sifre = new();
    private readonly TextEdit _sifreTekrar = new();
    private readonly CheckEdit _ornekVeri = new() { Text = "Örnek kayıtları yükle", Checked = true };

    public IlkKurulumForm(KullaniciServisi kullanicilar, VeritabaniServisi veritabani, Oturum oturum)
        : base("VetKlinik - Yönetici Hesabı Oluştur", new Size(420, 230))
    {
        _kullanicilar = kullanicilar;
        _veritabani = veritabani;
        _oturum = oturum;
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = true;
        MaximizeBox = false;
        _sifre.Properties.UseSystemPasswordChar = true;
        _sifre.Properties.NullValuePrompt = "En az 8 karakter";
        _sifreTekrar.Properties.UseSystemPasswordChar = true;

        Alan("Kullanıcı adı", _ad);
        Alan("Şifre", _sifre);
        Alan("Şifre (tekrar)", _sifreTekrar);
        Alan(" ", _ornekVeri);

        KaydetButonu.Text = "Oluştur";
        AcceptButton = KaydetButonu;
    }

    protected override void Kaydet()
    {
        if (_sifre.Text != _sifreTekrar.Text)
            throw new DogrulamaException("Şifreler aynı değil.");

        _oturum.Baslat(_kullanicilar.Olustur(_ad.Text, _sifre.Text, KullaniciRolu.Admin));

        if (_ornekVeri.Checked)
            _veritabani.OrnekVeriYukle();
    }
}
