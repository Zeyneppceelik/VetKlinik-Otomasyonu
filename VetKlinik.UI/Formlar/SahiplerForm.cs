using DevExpress.XtraGrid.Views.Grid;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

public class SahiplerForm : ListeForm<Sahip>
{
    private readonly FormFabrikasi _formlar;

    public SahiplerForm(SahipServisi servis, FormFabrikasi formlar) : base(servis, "Hayvan Sahipleri")
    {
        _formlar = formlar;

        View.Kolon(nameof(Sahip.Ad), "Ad", 120);
        View.Kolon(nameof(Sahip.Soyad), "Soyad", 120);
        View.Kolon(nameof(Sahip.Telefon), "Telefon", 110);
        View.Kolon(nameof(Sahip.Eposta), "E-posta", 170);
        View.Kolon(nameof(Sahip.Adres), "Adres", 250);
        View.Kolon(nameof(Sahip.KayitTarihi), "Kayıt Tarihi", 100, Kontroller.TarihBicimi);

        // Sahibin hayvanları satırın altında açılan ikinci grid'de gösterilir (master-detail).
        var hayvanView = new GridView(Grid);
        Kontroller.GridAyarla(hayvanView, arama: false);
        hayvanView.Kolon(nameof(Hayvan.Ad), "Hayvan");
        hayvanView.Kolon(nameof(Hayvan.TurAdi), "Tür", 80);
        hayvanView.Kolon(nameof(Hayvan.Irk), "Irk", 140);
        hayvanView.Kolon(nameof(Hayvan.Yas), "Yaş", 50);
        hayvanView.Kolon(nameof(Hayvan.Kilo), "Kilo", 60, "0.## kg");
        Grid.LevelTree.Nodes.Add(nameof(Sahip.Hayvanlar), hayvanView);
    }

    protected override string KayitMetni(Sahip sahip) => sahip.AdSoyad;

    protected override bool KayitFormuAc(Sahip? sahip) =>
        _formlar.DialogAc<SahipForm>(this, sahip ?? new Sahip());
}
