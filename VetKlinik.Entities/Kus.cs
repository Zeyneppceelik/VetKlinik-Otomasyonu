using VetKlinik.Entities.Enums;

namespace VetKlinik.Entities;

public class Kus : Hayvan
{
    public override HayvanTuru Tur => HayvanTuru.Kus;

    public override string TurAdi => "Kuş";

    public override IReadOnlyList<string> VarsayilanAsiListesi() =>
        new[] { "Kuş Çiçeği" };

    public override string BakimHatirlatmasi() =>
        $"{Ad} için gaga ve tırnak kontrolü yaptırın, kafes hijyenine dikkat edin.";
}
