using DevExpress.XtraEditors;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

public class SahipForm : KayitForm
{
    private readonly SahipServisi _servis;
    private readonly Sahip _sahip;

    private readonly TextEdit _ad = new();
    private readonly TextEdit _soyad = new();
    private readonly TextEdit _telefon = new();
    private readonly TextEdit _eposta = new();
    private readonly MemoEdit _adres = new();

    public SahipForm(SahipServisi servis, Sahip sahip)
        : base(sahip.Id == 0 ? "Yeni Sahip" : "Sahip Düzenle", new Size(460, 330))
    {
        _servis = servis;
        _sahip = sahip;
        _telefon.Properties.NullValuePrompt = "05XX XXX XX XX";

        Alan("Ad", _ad);
        Alan("Soyad", _soyad);
        Alan("Telefon", _telefon);
        Alan("E-posta", _eposta);
        UzunAlan("Adres", _adres);

        _ad.Text = sahip.Ad;
        _soyad.Text = sahip.Soyad;
        _telefon.Text = sahip.Telefon;
        _eposta.Text = sahip.Eposta;
        _adres.Text = sahip.Adres;
    }

    protected override void Kaydet()
    {
        _sahip.Ad = _ad.Text;
        _sahip.Soyad = _soyad.Text;
        _sahip.Telefon = _telefon.Text;
        _sahip.Eposta = _eposta.BosIseNull();
        _sahip.Adres = _adres.BosIseNull();

        if (_sahip.Id == 0)
            _servis.Ekle(_sahip);
        else
            _servis.Guncelle(_sahip);
    }
}
