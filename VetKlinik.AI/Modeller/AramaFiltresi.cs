using VetKlinik.Entities.Enums;

namespace VetKlinik.AI.Modeller;

public enum AramaHedefi
{
    Hayvan,
    Randevu,
    Muayene,
    Asi
}

public enum AsiDurumu
{
    Geciken,
    Yaklasan
}

/// <summary>
/// Doğal dildeki aramanın karşılığı. Model SQL üretmez; yalnızca buradaki alanları doldurabilir.
/// </summary>
public class AramaFiltresi
{
    public AramaHedefi Hedef { get; set; }
    public HayvanTuru? HayvanTuru { get; set; }
    public string? HayvanAdi { get; set; }
    public string? SahipAdi { get; set; }
    public string? VeterinerAdi { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public RandevuDurumu? RandevuDurumu { get; set; }
    public AsiDurumu? AsiDurumu { get; set; }
}
