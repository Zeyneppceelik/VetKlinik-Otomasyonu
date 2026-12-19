using VetKlinik.Entities.Enums;

namespace VetKlinik.Business;

/// <summary>Enum değerlerinin ekranda görünen Türkçe karşılıkları.</summary>
public static class EnumMetinleri
{
    public static string Metin(this RandevuDurumu durum) => durum switch
    {
        RandevuDurumu.Planlandi => "Planlandı",
        RandevuDurumu.Iptal => "İptal",
        _ => durum.ToString()
    };

    public static string Metin(this Cinsiyet cinsiyet) => cinsiyet == Cinsiyet.Disi ? "Dişi" : "Erkek";

    public static string Metin(this HayvanTuru tur) => tur switch
    {
        HayvanTuru.Kopek => "Köpek",
        HayvanTuru.Kus => "Kuş",
        HayvanTuru.Diger => "Diğer",
        _ => tur.ToString()
    };
}
