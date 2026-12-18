using VetKlinik.Entities.Enums;

namespace VetKlinik.Entities;

/// <summary>Aşı tanımı (kuduz, karma vb.).</summary>
public class Asi : BaseEntity
{
    public string Ad { get; set; } = string.Empty;

    /// <summary>Boş ise aşı bütün türlere uygulanabilir.</summary>
    public HayvanTuru? HedefTur { get; set; }

    /// <summary>0 ise aşı tek seferliktir.</summary>
    public int TekrarAraligiGun { get; set; }
}
