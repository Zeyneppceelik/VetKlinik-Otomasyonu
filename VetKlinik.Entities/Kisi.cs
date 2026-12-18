using System.Text.RegularExpressions;

namespace VetKlinik.Entities;

/// <summary>Sahip ve Veteriner sınıflarının ortak kişi bilgileri.</summary>
public abstract partial class Kisi : BaseEntity
{
    private string _ad = string.Empty;
    private string _soyad = string.Empty;
    private string _telefon = string.Empty;

    public string Ad
    {
        get => _ad;
        set => _ad = value?.Trim() ?? string.Empty;
    }

    public string Soyad
    {
        get => _soyad;
        set => _soyad = value?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// Telefon 05XXXXXXXXX biçiminde saklanır. Boş değerin kontrolü doğrulama katmanına aittir.
    /// </summary>
    public string Telefon
    {
        get => _telefon;
        set => _telefon = TelefonuDuzenle(value);
    }

    public string AdSoyad => $"{Ad} {Soyad}".Trim();

    private static string TelefonuDuzenle(string? deger)
    {
        if (string.IsNullOrWhiteSpace(deger))
            return string.Empty;

        string rakamlar = RakamOlmayanlar().Replace(deger, string.Empty);

        if (rakamlar.Length == 12 && rakamlar.StartsWith("90"))
            rakamlar = "0" + rakamlar[2..];
        else if (rakamlar.Length == 10)
            rakamlar = "0" + rakamlar;

        if (rakamlar.Length != 11 || !rakamlar.StartsWith('0'))
            throw new ArgumentException("Telefon numarası 05XX XXX XX XX biçiminde olmalıdır.");

        return rakamlar;
    }

    [GeneratedRegex("[^0-9]")]
    private static partial Regex RakamOlmayanlar();
}
