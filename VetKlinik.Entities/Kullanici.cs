using VetKlinik.Entities.Enums;

namespace VetKlinik.Entities;

public class Kullanici : BaseEntity
{
    public string KullaniciAdi { get; set; } = string.Empty;

    /// <summary>Şifrenin kendisi hiçbir zaman saklanmaz.</summary>
    public string SifreHash { get; set; } = string.Empty;

    public KullaniciRolu Rol { get; set; }
}
