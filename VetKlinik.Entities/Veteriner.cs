namespace VetKlinik.Entities;

public class Veteriner : Kisi
{
    public string? Uzmanlik { get; set; }

    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();

    public ICollection<Muayene> Muayeneler { get; set; } = new List<Muayene>();
}
