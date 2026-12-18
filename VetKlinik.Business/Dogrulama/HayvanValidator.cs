using VetKlinik.Entities;

namespace VetKlinik.Business.Dogrulama;

public class HayvanValidator : ValidatorBase<Hayvan>
{
    protected override void Kontrol(Hayvan varlik, List<string> hatalar)
    {
        Kural(varlik.SahipId > 0, "Hayvanın sahibi seçilmelidir.", hatalar);
        Metin(varlik.Ad, "Hayvan adı", 50, hatalar, zorunlu: true);
        Metin(varlik.Irk, "Irk", 50, hatalar);
        Kural(varlik.DogumTarihi.Date <= DateTime.Today, "Doğum tarihi gelecekte olamaz.", hatalar);
        Kural(varlik.Kilo < 10000, "Kilo 10.000'den küçük olmalıdır.", hatalar);

        if (varlik.CipNo is not null)
        {
            Kural(varlik.CipNo.Length == 15 && varlik.CipNo.All(char.IsAsciiDigit),
                "Çip numarası 15 rakamdan oluşmalıdır.", hatalar);
        }
    }
}
