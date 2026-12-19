using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using VetKlinik.Business.Exceptions;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

public class StokHareketiForm : KayitForm
{
    private readonly IlacServisi _servis;
    private readonly Ilac _ilac;

    private readonly RadioGroup _yon = new();
    private readonly SpinEdit _miktar = Kontroller.Sayi(0, 1_000_000);

    public StokHareketiForm(IlacServisi servis, Ilac ilac)
        : base($"Stok Hareketi - {ilac.Ad}", new Size(400, 190))
    {
        _servis = servis;
        _ilac = ilac;

        _yon.Properties.Items.Add(new RadioGroupItem(1, "Giriş"));
        _yon.Properties.Items.Add(new RadioGroupItem(-1, "Çıkış"));
        _yon.Properties.Columns = 2;
        _yon.SelectedIndex = 0;

        Alan("Mevcut stok", new LabelControl { Text = $"{ilac.StokMiktari} {ilac.Birim}" });
        UzunAlan("Hareket", _yon, 40);
        Alan("Miktar", _miktar);
    }

    protected override void Kaydet()
    {
        if (_miktar.Value <= 0)
            throw new DogrulamaException("Miktar 0'dan büyük olmalıdır.");

        _servis.StokHareketi(_ilac.Id, (int)_yon.EditValue * (int)_miktar.Value);
    }
}
