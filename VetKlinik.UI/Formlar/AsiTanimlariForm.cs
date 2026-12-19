using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

public class AsiTanimlariForm : ListeForm<Asi>
{
    private readonly FormFabrikasi _formlar;

    public AsiTanimlariForm(AsiServisi servis, FormFabrikasi formlar) : base(servis, "Aşı Tanımları")
    {
        _formlar = formlar;
        ClientSize = new Size(680, 420);
        ShowIcon = false;

        View.Kolon(nameof(Asi.Ad), "Aşı", 200);
        View.Kolon(nameof(Asi.HedefTur), "Hedef Tür (boşsa hepsi)", 150);
        View.Kolon(nameof(Asi.TekrarAraligiGun), "Tekrar (gün)", 100);

        // Pencere olarak açıldığı için veriyi ana form değil kendisi yükler.
        Shown += (_, _) => VerileriYukle();
    }

    protected override string KayitMetni(Asi asi) => asi.Ad;

    protected override bool KayitFormuAc(Asi? asi) => _formlar.DialogAc<AsiForm>(this, asi ?? new Asi());
}
