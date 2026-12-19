using DevExpress.XtraEditors;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

public class VeterinerForm : KayitForm
{
    private readonly VeterinerServisi _servis;
    private readonly Veteriner _veteriner;

    private readonly TextEdit _ad = new();
    private readonly TextEdit _soyad = new();
    private readonly TextEdit _uzmanlik = new();
    private readonly TextEdit _telefon = new();

    public VeterinerForm(VeterinerServisi servis, Veteriner veteriner)
        : base(veteriner.Id == 0 ? "Yeni Veteriner" : "Veteriner Düzenle", new Size(420, 230))
    {
        _servis = servis;
        _veteriner = veteriner;
        _telefon.Properties.NullValuePrompt = "05XX XXX XX XX";

        Alan("Ad", _ad);
        Alan("Soyad", _soyad);
        Alan("Uzmanlık", _uzmanlik);
        Alan("Telefon", _telefon);

        _ad.Text = veteriner.Ad;
        _soyad.Text = veteriner.Soyad;
        _uzmanlik.Text = veteriner.Uzmanlik;
        _telefon.Text = veteriner.Telefon;
    }

    protected override void Kaydet()
    {
        _veteriner.Ad = _ad.Text;
        _veteriner.Soyad = _soyad.Text;
        _veteriner.Uzmanlik = _uzmanlik.BosIseNull();
        _veteriner.Telefon = _telefon.Text;

        if (_veteriner.Id == 0)
            _servis.Ekle(_veteriner);
        else
            _servis.Guncelle(_veteriner);
    }
}
