namespace VetKlinik.AI.Modeller;

/// <summary>Modele gönderilen muayene verisi. Sahibin kişisel bilgileri bilerek yer almaz.</summary>
public record MuayeneBilgisi(
    string HayvanTuru,
    string? Irk,
    int Yas,
    decimal Kilo,
    string Sikayet,
    string? Bulgular,
    string? Teshis,
    string? Notlar,
    IReadOnlyList<string> Recete);
