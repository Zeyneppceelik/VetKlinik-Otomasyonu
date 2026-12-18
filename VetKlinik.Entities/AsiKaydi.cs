namespace VetKlinik.Entities;

/// <summary>Hayvan ile Aşı arasındaki N-N ilişkinin ara tablosu.</summary>
public class AsiKaydi : BaseEntity
{
    public int HayvanId { get; set; }
    public Hayvan? Hayvan { get; set; }

    public int AsiId { get; set; }
    public Asi? Asi { get; set; }

    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    public DateTime UygulamaTarihi { get; set; } = DateTime.Today;

    /// <summary>Tek seferlik aşılarda boş kalır.</summary>
    public DateTime? SonrakiTarih { get; set; }
}
