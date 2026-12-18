using VetKlinik.Entities.Enums;

namespace VetKlinik.Entities;

public class Kopek : Hayvan
{
    public override HayvanTuru Tur => HayvanTuru.Kopek;

    public override string TurAdi => "Köpek";

    public override IReadOnlyList<string> VarsayilanAsiListesi() =>
        new[] { "Kuduz", "Köpek Karma", "Bronchine" };

    public override string BakimHatirlatmasi() =>
        base.BakimHatirlatmasi() + " İç ve dış parazit uygulamalarını düzenli yaptırın.";
}
