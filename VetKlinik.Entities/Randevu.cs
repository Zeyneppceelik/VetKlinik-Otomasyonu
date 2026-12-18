using VetKlinik.Entities.Enums;

namespace VetKlinik.Entities;

public class Randevu : BaseEntity
{
    public int HayvanId { get; set; }
    public Hayvan? Hayvan { get; set; }

    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    public DateTime BaslangicZamani { get; set; }

    public DateTime BitisZamani { get; set; }

    public string? Sebep { get; set; }

    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Planlandi;

    public Muayene? Muayene { get; set; }
}
