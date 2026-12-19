using VetKlinik.Entities;
using VetKlinik.Entities.Enums;

namespace VetKlinik.Business;

/// <summary>Giriş yapan kullanıcı ve rolünün izin verdiği işlemler.</summary>
public class Oturum
{
    public Kullanici? Kullanici { get; private set; }

    public bool YoneticiMi => Kullanici?.Rol == KullaniciRolu.Admin;

    /// <summary>Sekreter muayene yazamaz; yalnızca görüntüler ve ödeme alır.</summary>
    public bool MuayeneYazabilirMi => Kullanici?.Rol is KullaniciRolu.Admin or KullaniciRolu.Veteriner;

    public void Baslat(Kullanici kullanici) => Kullanici = kullanici;
}
