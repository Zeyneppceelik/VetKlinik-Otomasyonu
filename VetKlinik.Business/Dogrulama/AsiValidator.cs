using VetKlinik.Entities;

namespace VetKlinik.Business.Dogrulama;

public class AsiValidator : ValidatorBase<Asi>
{
    protected override void Kontrol(Asi varlik, List<string> hatalar)
    {
        Metin(varlik.Ad, "Aşı adı", 100, hatalar, zorunlu: true);
        Kural(varlik.TekrarAraligiGun >= 0, "Tekrar aralığı negatif olamaz.", hatalar);
    }
}
