using VetKlinik.Entities;

namespace VetKlinik.Business.Dogrulama;

public class OdemeValidator : ValidatorBase<Odeme>
{
    protected override void Kontrol(Odeme varlik, List<string> hatalar)
    {
        Kural(varlik.MuayeneId > 0, "Ödeme bir muayeneye bağlı olmalıdır.", hatalar);
        Kural(varlik.Tutar > 0, "Ödeme tutarı 0'dan büyük olmalıdır.", hatalar);
    }
}
