using VetKlinik.Entities.Enums;

namespace VetKlinik.Entities;

/// <summary>Bütün hayvan türlerinin soyut atası. Türler aynı tabloda (TPH) saklanır.</summary>
public abstract class Hayvan : BaseEntity
{
    private decimal _kilo = 1;
    private string? _cipNo;

    public int SahipId { get; set; }
    public Sahip? Sahip { get; set; }

    public string Ad { get; set; } = string.Empty;

    public string? Irk { get; set; }

    public Cinsiyet Cinsiyet { get; set; }

    public DateTime DogumTarihi { get; set; } = DateTime.Today;

    public decimal Kilo
    {
        get => _kilo;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Kilo 0'dan büyük olmalıdır.");
            _kilo = value;
        }
    }

    /// <summary>Çipi olmayan hayvanlarda null olur; böylece benzersizlik kuralı bozulmaz.</summary>
    public string? CipNo
    {
        get => _cipNo;
        set => _cipNo = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public bool KisirlastirildiMi { get; set; }

    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    public ICollection<Muayene> Muayeneler { get; set; } = new List<Muayene>();
    public ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();

    public int Yas
    {
        get
        {
            DateTime bugun = DateTime.Today;
            int yas = bugun.Year - DogumTarihi.Year;
            if (DogumTarihi.Date > bugun.AddYears(-yas))
                yas--;
            return Math.Max(yas, 0);
        }
    }

    public abstract HayvanTuru Tur { get; }

    public abstract string TurAdi { get; }

    /// <summary>Türe göre yapılması beklenen aşıların adları.</summary>
    public abstract IReadOnlyList<string> VarsayilanAsiListesi();

    public virtual string BakimHatirlatmasi() =>
        $"{Ad} için yılda en az bir kez genel sağlık kontrolü önerilir.";
}
