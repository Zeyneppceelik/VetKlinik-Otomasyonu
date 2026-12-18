using Microsoft.EntityFrameworkCore;
using VetKlinik.Entities;

namespace VetKlinik.DataAccess;

public class VetKlinikDbContext : DbContext
{
    public VetKlinikDbContext(DbContextOptions<VetKlinikDbContext> options) : base(options)
    {
    }

    public DbSet<Sahip> Sahipler => Set<Sahip>();
    public DbSet<Hayvan> Hayvanlar => Set<Hayvan>();
    public DbSet<Veteriner> Veterinerler => Set<Veteriner>();
    public DbSet<Randevu> Randevular => Set<Randevu>();
    public DbSet<Muayene> Muayeneler => Set<Muayene>();
    public DbSet<Ilac> Ilaclar => Set<Ilac>();
    public DbSet<ReceteKalemi> ReceteKalemleri => Set<ReceteKalemi>();
    public DbSet<Asi> Asilar => Set<Asi>();
    public DbSet<AsiKaydi> AsiKayitlari => Set<AsiKaydi>();
    public DbSet<Odeme> Odemeler => Set<Odeme>();
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Klinik tek saat diliminde çalıştığı için tarihler yerel saatle saklanır.
        configurationBuilder.Properties<DateTime>().HaveColumnType("timestamp without time zone");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VetKlinikDbContext).Assembly);
    }
}
