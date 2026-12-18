namespace VetKlinik.Entities;

/// <summary>Tüm varlıkların ortak alanlarını taşıyan soyut sınıf.</summary>
public abstract class BaseEntity
{
    public int Id { get; set; }

    public DateTime OlusturmaTarihi { get; private set; } = DateTime.Now;

    public bool AktifMi { get; private set; } = true;

    /// <summary>Kaydı veritabanından silmek yerine pasif duruma getirir (soft delete).</summary>
    public void PasifYap() => AktifMi = false;
}
