using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace VetKlinik.DataAccess;

/// <summary>
/// Bağlantı dizesini appsettings.json dosyasından okuyup DbContext üretir.
/// Migration komutları da (Update-Database) bu sınıfı kullanır.
/// </summary>
public class VetKlinikDbContextFactory
    : IDbContextFactory<VetKlinikDbContext>, IDesignTimeDbContextFactory<VetKlinikDbContext>
{
    private const string AyarDosyasi = "appsettings.json";

    private readonly DbContextOptions<VetKlinikDbContext>? _options;

    /// <summary>Migration araçları için gereklidir.</summary>
    public VetKlinikDbContextFactory()
    {
    }

    public VetKlinikDbContextFactory(string baglantiDizesi)
    {
        _options = SecenekOlustur(baglantiDizesi);
    }

    public VetKlinikDbContext CreateDbContext() =>
        new(_options ?? throw new InvalidOperationException("Bağlantı dizesi verilmedi."));

    public VetKlinikDbContext CreateDbContext(string[] args)
    {
        IConfiguration ayarlar = new ConfigurationBuilder()
            .AddJsonFile(AyarDosyasiniBul(), optional: false)
            .Build();

        string baglanti = ayarlar.GetConnectionString("VetKlinik")
            ?? throw new InvalidOperationException($"{AyarDosyasi} içinde VetKlinik bağlantı dizesi yok.");

        return new VetKlinikDbContext(SecenekOlustur(baglanti));
    }

    private static DbContextOptions<VetKlinikDbContext> SecenekOlustur(string baglanti) =>
        new DbContextOptionsBuilder<VetKlinikDbContext>().UseNpgsql(baglanti).Options;

    private static string AyarDosyasiniBul()
    {
        string calismaKlasoru = Directory.GetCurrentDirectory();
        string[] adaylar =
        {
            Path.Combine(calismaKlasoru, AyarDosyasi),
            Path.Combine(calismaKlasoru, "VetKlinik.UI", AyarDosyasi),
            Path.Combine(calismaKlasoru, "..", "VetKlinik.UI", AyarDosyasi),
            Path.Combine(AppContext.BaseDirectory, AyarDosyasi)
        };

        string bulunan = adaylar.FirstOrDefault(File.Exists)
            ?? throw new FileNotFoundException(
                $"{AyarDosyasi} bulunamadı. appsettings.example.json dosyasını kopyalayıp doldurun.");

        return Path.GetFullPath(bulunan);
    }
}
