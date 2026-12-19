using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

public class VeterinerlerForm : ListeForm<Veteriner>
{
    private readonly FormFabrikasi _formlar;

    public VeterinerlerForm(VeterinerServisi servis, FormFabrikasi formlar) : base(servis, "Veterinerler")
    {
        _formlar = formlar;

        View.Kolon(nameof(Veteriner.Ad), "Ad");
        View.Kolon(nameof(Veteriner.Soyad), "Soyad");
        View.Kolon(nameof(Veteriner.Uzmanlik), "Uzmanlık", 160);
        View.Kolon(nameof(Veteriner.Telefon), "Telefon");
    }

    protected override string KayitMetni(Veteriner veteriner) => veteriner.AdSoyad;

    protected override bool KayitFormuAc(Veteriner? veteriner) =>
        _formlar.DialogAc<VeterinerForm>(this, veteriner ?? new Veteriner());
}
