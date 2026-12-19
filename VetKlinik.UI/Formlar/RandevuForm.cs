using DevExpress.XtraEditors;
using VetKlinik.Business;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.Entities.Enums;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

public class RandevuForm : KayitForm
{
    private readonly RandevuServisi _servis;
    private readonly Randevu _randevu;

    private readonly LookUpEdit _hayvan = Kontroller.Secim(("Ad", "Hayvan"), ("TurAdi", "Tür"), ("Sahip.AdSoyad", "Sahibi"));
    private readonly LookUpEdit _veteriner = Kontroller.Secim(("AdSoyad", "Veteriner"), ("Uzmanlik", "Uzmanlık"));
    private readonly DateEdit _baslangic = Kontroller.Tarih(saatli: true);
    private readonly SpinEdit _sure = Kontroller.Sayi(5, 480);
    private readonly ImageComboBoxEdit _durum = Kontroller.EnumSecimi<RandevuDurumu>(d => d.Metin());
    private readonly MemoEdit _sebep = new();

    public RandevuForm(RandevuServisi servis, HayvanServisi hayvanlar, VeterinerServisi veterinerler, Randevu randevu)
        : base(randevu.Id == 0 ? "Yeni Randevu" : "Randevu Düzenle", new Size(460, 340))
    {
        _servis = servis;
        _randevu = randevu;
        _hayvan.Properties.DataSource = hayvanlar.Listele();
        _veteriner.Properties.DataSource = veterinerler.Listele();
        _sure.Properties.Increment = 15;

        Alan("Hayvan", _hayvan);
        Alan("Veteriner", _veteriner);
        Alan("Başlangıç", _baslangic);
        Alan("Süre (dakika)", _sure);
        Alan("Durum", _durum);
        UzunAlan("Sebep", _sebep);

        if (randevu.HayvanId > 0)
            _hayvan.EditValue = randevu.HayvanId;
        if (randevu.VeterinerId > 0)
            _veteriner.EditValue = randevu.VeterinerId;
        _baslangic.DateTime = randevu.BaslangicZamani;
        _sure.Value = (decimal)(randevu.BitisZamani - randevu.BaslangicZamani).TotalMinutes;
        _durum.EditValue = randevu.Durum;
        _sebep.Text = randevu.Sebep;
    }

    protected override void Kaydet()
    {
        _randevu.HayvanId = _hayvan.SeciliId();
        _randevu.VeterinerId = _veteriner.SeciliId();
        _randevu.BaslangicZamani = _baslangic.DateTime;
        _randevu.BitisZamani = _baslangic.DateTime.AddMinutes((double)_sure.Value);
        _randevu.Durum = (RandevuDurumu)_durum.EditValue;
        _randevu.Sebep = _sebep.BosIseNull();

        if (_randevu.Id == 0)
            _servis.Ekle(_randevu);
        else
            _servis.Guncelle(_randevu);
    }
}
