namespace VetKlinik.Entities;

public class Ilac : BaseEntity
{
    public string Ad { get; set; } = string.Empty;

    /// <summary>Kutu, tablet, şişe gibi stok birimi.</summary>
    public string Birim { get; set; } = string.Empty;

    public int StokMiktari { get; set; }

    public int KritikStok { get; set; }

    public decimal BirimFiyat { get; set; }

    public bool StokKritikMi => StokMiktari <= KritikStok;
}
