using VetKlinik.Entities;

namespace VetKlinik.Business.Dogrulama;

public class KullaniciValidator : ValidatorBase<Kullanici>
{
    protected override void Kontrol(Kullanici varlik, List<string> hatalar)
    {
        Metin(varlik.KullaniciAdi, "Kullanıcı adı", 50, hatalar, zorunlu: true);
        Kural(varlik.SifreHash.Length > 0, "Şifre belirlenmelidir.", hatalar);
    }
}
