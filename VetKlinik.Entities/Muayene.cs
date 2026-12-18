namespace VetKlinik.Entities;

public class Muayene : BaseEntity
{
    private decimal _ucret;

    /// <summary>Randevusuz gelen hastalarda boş kalır.</summary>
    public int? RandevuId { get; set; }
    public Randevu? Randevu { get; set; }

    public int HayvanId { get; set; }
    public Hayvan? Hayvan { get; set; }

    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Now;

    public string Sikayet { get; set; } = string.Empty;

    public string? Bulgular { get; set; }

    public string? Teshis { get; set; }

    public string? Notlar { get; set; }

    /// <summary>Yapay zekanın ürettiği ve veterinerin onayladığı özet.</summary>
    public string? AiOzet { get; set; }

    public decimal Ucret
    {
        get => _ucret;
        set
        {
            if (value < 0)
                throw new ArgumentException("Ücret negatif olamaz.");
            _ucret = value;
        }
    }

    public ICollection<ReceteKalemi> ReceteKalemleri { get; set; } = new List<ReceteKalemi>();

    public ICollection<Odeme> Odemeler { get; set; } = new List<Odeme>();

    public decimal OdenenTutar => Odemeler.Where(o => o.AktifMi).Sum(o => o.Tutar);

    public decimal KalanTutar => Ucret - OdenenTutar;
}
