using VetKlinik.Entities.Enums;

namespace VetKlinik.Entities;

public class DigerHayvan : Hayvan
{
    public override HayvanTuru Tur => HayvanTuru.Diger;

    public override string TurAdi => "Diğer";

    /// <summary>Standart bir liste yoktur; aşıya veteriner karar verir.</summary>
    public override IReadOnlyList<string> VarsayilanAsiListesi() => Array.Empty<string>();
}
