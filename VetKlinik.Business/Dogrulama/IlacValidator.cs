using VetKlinik.Entities;

namespace VetKlinik.Business.Dogrulama;

public class IlacValidator : ValidatorBase<Ilac>
{
    protected override void Kontrol(Ilac varlik, List<string> hatalar)
    {
        Metin(varlik.Ad, "İlaç adı", 100, hatalar, zorunlu: true);
        Metin(varlik.Birim, "Birim", 20, hatalar, zorunlu: true);
        Kural(varlik.StokMiktari >= 0, "Stok miktarı negatif olamaz.", hatalar);
        Kural(varlik.KritikStok >= 0, "Kritik stok negatif olamaz.", hatalar);
        Kural(varlik.BirimFiyat >= 0, "Birim fiyat negatif olamaz.", hatalar);
    }
}
