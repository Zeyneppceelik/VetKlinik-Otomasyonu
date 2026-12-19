using DevExpress.XtraEditors;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

public class AsiKaydiForm : KayitForm
{
    private readonly AsiServisi _servis;
    private readonly AsiKaydi _kayit;

    private readonly LookUpEdit _hayvan = Kontroller.Secim(("Ad", "Hayvan"), ("TurAdi", "Tür"), ("Sahip.AdSoyad", "Sahibi"));
    private readonly LookUpEdit _asi = Kontroller.Secim(("Ad", "Aşı"), ("TekrarAraligiGun", "Tekrar (gün)"));
    private readonly LookUpEdit _veteriner = Kontroller.Secim(("AdSoyad", "Veteriner"));
    private readonly DateEdit _uygulama = Kontroller.Tarih();
    private readonly DateEdit _sonraki = Kontroller.Tarih();

    public AsiKaydiForm(AsiServisi servis, HayvanServisi hayvanlar, VeterinerServisi veterinerler, AsiKaydi kayit)
        : base(kayit.Id == 0 ? "Aşı Uygula" : "Aşı Kaydı Düzenle", new Size(440, 270))
    {
        _servis = servis;
        _kayit = kayit;
        List<Hayvan> hayvanListesi = hayvanlar.Listele();
        List<Asi> asiListesi = servis.Listele();
        _hayvan.Properties.DataSource = hayvanListesi;
        _veteriner.Properties.DataSource = veterinerler.Listele();
        _sonraki.Properties.NullValuePrompt = "Boş bırakılırsa otomatik hesaplanır";

        // Yalnızca seçilen hayvanın türüne uygun aşılar listelenir.
        _hayvan.EditValueChanged += (_, _) =>
        {
            Hayvan? secilen = hayvanListesi.Find(h => h.Id == _hayvan.SeciliId());
            _asi.Properties.DataSource = asiListesi
                .Where(a => a.HedefTur is null || a.HedefTur == secilen?.Tur).ToList();
        };

        Alan("Hayvan", _hayvan);
        Alan("Aşı", _asi);
        Alan("Veteriner", _veteriner);
        Alan("Uygulama tarihi", _uygulama);
        Alan("Sonraki doz", _sonraki);

        if (kayit.HayvanId > 0)
            _hayvan.EditValue = kayit.HayvanId;
        if (kayit.AsiId > 0)
            _asi.EditValue = kayit.AsiId;
        if (kayit.VeterinerId > 0)
            _veteriner.EditValue = kayit.VeterinerId;
        _uygulama.DateTime = kayit.UygulamaTarihi;
        _sonraki.EditValue = kayit.SonrakiTarih;
    }

    protected override void Kaydet()
    {
        // Listedeki nesne bozulmasın diye doğrulama geçene kadar kopya üzerinde çalışılır.
        AsiKaydi kayit = _kayit.Id == 0 ? new AsiKaydi() : _servis.KayitGetir(_kayit.Id);
        kayit.HayvanId = _hayvan.SeciliId();
        kayit.AsiId = _asi.SeciliId();
        kayit.VeterinerId = _veteriner.SeciliId();
        kayit.UygulamaTarihi = _uygulama.DateTime.Date;
        kayit.SonrakiTarih = (_sonraki.EditValue as DateTime?)?.Date;

        if (kayit.Id == 0)
            _servis.KayitEkle(kayit);
        else
            _servis.KayitGuncelle(kayit);
    }
}
