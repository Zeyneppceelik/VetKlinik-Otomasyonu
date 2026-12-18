using VetKlinik.Entities;

namespace VetKlinik.Business.Dogrulama;

public class MuayeneValidator : ValidatorBase<Muayene>
{
    protected override void Kontrol(Muayene varlik, List<string> hatalar)
    {
        Kural(varlik.HayvanId > 0, "Muayene için hayvan seçilmelidir.", hatalar);
        Kural(varlik.VeterinerId > 0, "Muayene için veteriner seçilmelidir.", hatalar);
        Metin(varlik.Sikayet, "Şikayet", 1000, hatalar, zorunlu: true);
        Metin(varlik.Bulgular, "Bulgular", 2000, hatalar);
        Metin(varlik.Teshis, "Teşhis", 1000, hatalar);
        Metin(varlik.Notlar, "Notlar", 2000, hatalar);

        foreach (ReceteKalemi kalem in varlik.ReceteKalemleri)
        {
            Kural(kalem.IlacId > 0, "Reçetedeki her satırda ilaç seçilmelidir.", hatalar);
            Kural(kalem.Miktar > 0, "Reçetedeki ilaç miktarı 0'dan büyük olmalıdır.", hatalar);
            Kural(kalem.KullanimSuresi >= 0, "Kullanım süresi negatif olamaz.", hatalar);
            Metin(kalem.Doz, "Doz", 100, hatalar);
        }
    }
}
