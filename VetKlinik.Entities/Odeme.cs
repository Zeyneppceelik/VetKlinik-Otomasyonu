using VetKlinik.Entities.Enums;

namespace VetKlinik.Entities;

public class Odeme : BaseEntity
{
    public int MuayeneId { get; set; }
    public Muayene? Muayene { get; set; }

    public decimal Tutar { get; set; }

    public OdemeTipi OdemeTipi { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Now;
}
