using VetKlinik.Entities;

namespace VetKlinik.Business.Dogrulama;

public class AsiKaydiValidator : ValidatorBase<AsiKaydi>
{
    protected override void Kontrol(AsiKaydi varlik, List<string> hatalar)
    {
        Kural(varlik.HayvanId > 0, "Aşı kaydı için hayvan seçilmelidir.", hatalar);
        Kural(varlik.AsiId > 0, "Uygulanan aşı seçilmelidir.", hatalar);
        Kural(varlik.VeterinerId > 0, "Aşıyı yapan veteriner seçilmelidir.", hatalar);
        Kural(varlik.UygulamaTarihi.Date <= DateTime.Today, "Uygulama tarihi gelecekte olamaz.", hatalar);
        Kural(varlik.SonrakiTarih is null || varlik.SonrakiTarih > varlik.UygulamaTarihi,
            "Sonraki doz tarihi uygulama tarihinden sonra olmalıdır.", hatalar);
    }
}
