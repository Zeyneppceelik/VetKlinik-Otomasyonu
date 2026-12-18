namespace VetKlinik.Entities;

/// <summary>Muayene ile İlaç arasındaki N-N ilişkinin ara tablosu.</summary>
public class ReceteKalemi : BaseEntity
{
    public int MuayeneId { get; set; }
    public Muayene? Muayene { get; set; }

    public int IlacId { get; set; }
    public Ilac? Ilac { get; set; }

    public int Miktar { get; set; } = 1;

    public string? Doz { get; set; }

    /// <summary>Gün cinsinden kullanım süresi.</summary>
    public int KullanimSuresi { get; set; }
}
