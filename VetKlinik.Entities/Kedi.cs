using VetKlinik.Entities.Enums;

namespace VetKlinik.Entities;

public class Kedi : Hayvan
{
    public override HayvanTuru Tur => HayvanTuru.Kedi;

    public override string TurAdi => "Kedi";

    public override IReadOnlyList<string> VarsayilanAsiListesi() =>
        new[] { "Kuduz", "Kedi Karma", "Kedi Lösemi" };

    public override string BakimHatirlatmasi() =>
        base.BakimHatirlatmasi() + " Tüy yumağı ve iç parazit kontrolünü ihmal etmeyin.";
}
