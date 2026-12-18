using VetKlinik.Entities;

namespace VetKlinik.Business.Dogrulama;

public class RandevuValidator : ValidatorBase<Randevu>
{
    protected override void Kontrol(Randevu varlik, List<string> hatalar)
    {
        Kural(varlik.HayvanId > 0, "Randevu için hayvan seçilmelidir.", hatalar);
        Kural(varlik.VeterinerId > 0, "Randevu için veteriner seçilmelidir.", hatalar);
        Kural(varlik.BitisZamani > varlik.BaslangicZamani,
            "Randevunun bitişi başlangıcından sonra olmalıdır.", hatalar);
        Metin(varlik.Sebep, "Randevu sebebi", 250, hatalar);
    }
}
