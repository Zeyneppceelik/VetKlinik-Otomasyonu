namespace VetKlinik.Entities;

public class Sahip : Kisi
{
    public string? Eposta { get; set; }

    public string? Adres { get; set; }

    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    public List<Hayvan> Hayvanlar { get; set; } = new();
}
