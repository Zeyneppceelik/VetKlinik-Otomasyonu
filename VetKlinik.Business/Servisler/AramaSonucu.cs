namespace VetKlinik.Business.Servisler;

/// <summary>Akıllı arama sonucunun grid'de gösterilen satırı.</summary>
public record AramaSonucu(
    DateTime? Tarih,
    string Hayvan,
    string Tur,
    string Sahip,
    string Telefon,
    string Veteriner,
    string Aciklama);
