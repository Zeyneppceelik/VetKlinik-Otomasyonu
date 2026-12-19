using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

public class HayvanlarForm : ListeForm<Hayvan>
{
    private readonly FormFabrikasi _formlar;

    public HayvanlarForm(HayvanServisi servis, FormFabrikasi formlar) : base(servis, "Hayvanlar")
    {
        _formlar = formlar;

        View.Kolon(nameof(Hayvan.Ad), "Ad");
        View.Kolon(nameof(Hayvan.TurAdi), "Tür", 70);
        View.Kolon(nameof(Hayvan.Irk), "Irk", 130);
        View.Kolon(nameof(Hayvan.Cinsiyet), "Cinsiyet", 70);
        View.Kolon(nameof(Hayvan.Yas), "Yaş", 50);
        View.Kolon(nameof(Hayvan.Kilo), "Kilo", 70, "0.## kg");
        View.Kolon(nameof(Hayvan.CipNo), "Çip No", 130);
        View.Kolon(nameof(Hayvan.KisirlastirildiMi), "Kısır", 50);
        View.Kolon("Sahip.AdSoyad", "Sahibi", 130);
        View.Kolon("Sahip.Telefon", "Telefon", 100);

        ButonEkle("Hayvan Kartı", Simgeler.Hayvan, () => SeciliyleCalis(hayvan =>
            _formlar.DialogAc<HayvanKartiForm>(this, servis.GecmisiyleGetir(hayvan.Id))));
    }

    protected override string KayitMetni(Hayvan hayvan) => hayvan.Ad;

    protected override bool KayitFormuAc(Hayvan? hayvan) => hayvan is null
        ? _formlar.DialogAc<HayvanForm>(this)
        : _formlar.DialogAc<HayvanForm>(this, hayvan);
}
