using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.Entities.Enums;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

public class KullanicilarForm : ListeForm<Kullanici>
{
    private readonly FormFabrikasi _formlar;

    public KullanicilarForm(KullaniciServisi servis, FormFabrikasi formlar) : base(servis, "Kullanıcılar")
    {
        _formlar = formlar;

        View.Kolon(nameof(Kullanici.KullaniciAdi), "Kullanıcı Adı", 180);
        View.Kolon(nameof(Kullanici.Rol), "Rol", 120);
        View.Kolon(nameof(Kullanici.OlusturmaTarihi), "Oluşturma", 120, Kontroller.TarihBicimi);
    }

    protected override string KayitMetni(Kullanici kullanici) => kullanici.KullaniciAdi;

    protected override bool KayitFormuAc(Kullanici? kullanici) =>
        _formlar.DialogAc<KullaniciForm>(this, kullanici ?? new Kullanici { Rol = KullaniciRolu.Sekreter });
}
