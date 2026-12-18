using System.Security.Cryptography;

namespace VetKlinik.Business;

/// <summary>Şifreleri PBKDF2 ile, her kullanıcı için ayrı tuz kullanarak hash'ler.</summary>
public static class SifreHashleyici
{
    private const int TuzBoyutu = 16;
    private const int HashBoyutu = 32;
    private const int Tekrar = 600_000;

    public static string Hashle(string sifre)
    {
        byte[] tuz = RandomNumberGenerator.GetBytes(TuzBoyutu);
        byte[] hash = HashUret(sifre, tuz);
        return $"{Convert.ToBase64String(tuz)}.{Convert.ToBase64String(hash)}";
    }

    public static bool Dogrula(string sifre, string kayitliHash)
    {
        string[] parcalar = kayitliHash.Split('.');
        if (parcalar.Length != 2)
            return false;

        byte[] tuz = Convert.FromBase64String(parcalar[0]);
        byte[] beklenen = Convert.FromBase64String(parcalar[1]);
        return CryptographicOperations.FixedTimeEquals(HashUret(sifre, tuz), beklenen);
    }

    private static byte[] HashUret(string sifre, byte[] tuz) =>
        Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, Tekrar, HashAlgorithmName.SHA256, HashBoyutu);
}
