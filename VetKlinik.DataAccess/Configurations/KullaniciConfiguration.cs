using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetKlinik.Entities;

namespace VetKlinik.DataAccess.Configurations;

public class KullaniciConfiguration : BaseEntityConfiguration<Kullanici>
{
    protected override string TabloAdi => "Kullanicilar";

    protected override string AnahtarKolonu => "KullaniciId";

    protected override void Ayarla(EntityTypeBuilder<Kullanici> builder)
    {
        builder.Property(x => x.KullaniciAdi).HasMaxLength(50).IsRequired();
        builder.Property(x => x.SifreHash).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Rol).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(x => x.KullaniciAdi).IsUnique().HasFilter(AktifFiltresi);
    }
}
