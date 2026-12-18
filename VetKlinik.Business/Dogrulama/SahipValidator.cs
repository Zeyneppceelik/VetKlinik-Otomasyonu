using System.Net.Mail;
using VetKlinik.Entities;

namespace VetKlinik.Business.Dogrulama;

public class SahipValidator : ValidatorBase<Sahip>
{
    protected override void Kontrol(Sahip varlik, List<string> hatalar)
    {
        Metin(varlik.Ad, "Ad", 50, hatalar, zorunlu: true);
        Metin(varlik.Soyad, "Soyad", 50, hatalar, zorunlu: true);
        Metin(varlik.Telefon, "Telefon", 11, hatalar, zorunlu: true);
        Metin(varlik.Eposta, "E-posta", 100, hatalar);
        Metin(varlik.Adres, "Adres", 250, hatalar);

        if (!string.IsNullOrWhiteSpace(varlik.Eposta))
            Kural(MailAddress.TryCreate(varlik.Eposta, out _), "E-posta adresi geçerli değil.", hatalar);
    }
}
