using DevExpress.XtraEditors;
using VetKlinik.Business;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.Entities.Enums;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

public class HayvanForm : KayitForm
{
    private readonly HayvanServisi _servis;
    private readonly Hayvan? _hayvan;

    private readonly LookUpEdit _sahip = Kontroller.Secim(("AdSoyad", "Sahip"), ("Telefon", "Telefon"));
    private readonly ImageComboBoxEdit _tur = Kontroller.EnumSecimi<HayvanTuru>(t => t.Metin());
    private readonly TextEdit _ad = new();
    private readonly TextEdit _irk = new();
    private readonly ImageComboBoxEdit _cinsiyet = Kontroller.EnumSecimi<Cinsiyet>(c => c.Metin());
    private readonly DateEdit _dogumTarihi = Kontroller.Tarih();
    private readonly SpinEdit _kilo = Kontroller.Sayi(0, 9999, 2);
    private readonly TextEdit _cipNo = new();
    private readonly CheckEdit _kisir = new() { Text = "Kısırlaştırıldı" };

    /// <param name="hayvan">Yeni kayıtta boş bırakılır; hangi alt sınıfın oluşacağı tür seçimiyle belli olur.</param>
    public HayvanForm(HayvanServisi servis, SahipServisi sahipler, Hayvan? hayvan = null)
        : base(hayvan is null ? "Yeni Hayvan" : "Hayvan Düzenle", new Size(460, 430))
    {
        _servis = servis;
        _hayvan = hayvan;
        _sahip.Properties.DataSource = sahipler.Listele();

        Alan("Sahibi", _sahip);
        Alan("Tür", _tur);
        Alan("Ad", _ad);
        Alan("Irk", _irk);
        Alan("Cinsiyet", _cinsiyet);
        Alan("Doğum tarihi", _dogumTarihi);
        Alan("Kilo (kg)", _kilo);
        Alan("Çip no", _cipNo);
        Alan(" ", _kisir);

        _dogumTarihi.DateTime = DateTime.Today;

        if (hayvan is null)
            return;

        // Tür, nesnenin sınıfıdır (TPH); kayıt açıldıktan sonra değiştirilemez.
        _tur.Enabled = false;
        _tur.EditValue = hayvan.Tur;
        _sahip.EditValue = hayvan.SahipId;
        _ad.Text = hayvan.Ad;
        _irk.Text = hayvan.Irk;
        _cinsiyet.EditValue = hayvan.Cinsiyet;
        _dogumTarihi.DateTime = hayvan.DogumTarihi;
        _kilo.Value = hayvan.Kilo;
        _cipNo.Text = hayvan.CipNo;
        _kisir.Checked = hayvan.KisirlastirildiMi;
    }

    protected override void Kaydet()
    {
        Hayvan hayvan = _hayvan ?? HayvanServisi.YeniHayvan((HayvanTuru)_tur.EditValue);
        hayvan.SahipId = _sahip.SeciliId();
        hayvan.Ad = _ad.Text.Trim();
        hayvan.Irk = _irk.BosIseNull();
        hayvan.Cinsiyet = (Cinsiyet)_cinsiyet.EditValue;
        hayvan.DogumTarihi = _dogumTarihi.DateTime.Date;
        hayvan.Kilo = _kilo.Value;
        hayvan.CipNo = _cipNo.Text;
        hayvan.KisirlastirildiMi = _kisir.Checked;

        if (hayvan.Id == 0)
            _servis.Ekle(hayvan);
        else
            _servis.Guncelle(hayvan);
    }
}
