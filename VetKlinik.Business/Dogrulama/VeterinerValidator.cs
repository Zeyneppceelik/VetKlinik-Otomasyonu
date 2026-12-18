using VetKlinik.Entities;

namespace VetKlinik.Business.Dogrulama;

public class VeterinerValidator : ValidatorBase<Veteriner>
{
    protected override void Kontrol(Veteriner varlik, List<string> hatalar)
    {
        Metin(varlik.Ad, "Ad", 50, hatalar, zorunlu: true);
        Metin(varlik.Soyad, "Soyad", 50, hatalar, zorunlu: true);
        Metin(varlik.Telefon, "Telefon", 11, hatalar, zorunlu: true);
        Metin(varlik.Uzmanlik, "Uzmanlık", 100, hatalar);
    }
}
