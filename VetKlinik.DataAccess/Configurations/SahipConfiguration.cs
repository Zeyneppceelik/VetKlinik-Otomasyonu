using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetKlinik.Entities;

namespace VetKlinik.DataAccess.Configurations;

public class SahipConfiguration : BaseEntityConfiguration<Sahip>
{
    protected override string TabloAdi => "Sahipler";

    protected override string AnahtarKolonu => "SahipId";

    protected override void Ayarla(EntityTypeBuilder<Sahip> builder)
    {
        builder.Property(x => x.Ad).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Soyad).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Telefon).HasMaxLength(11).IsRequired();
        builder.HasIndex(x => x.Telefon).IsUnique().HasFilter(AktifFiltresi);
        builder.Property(x => x.Eposta).HasMaxLength(100);
        builder.Property(x => x.Adres).HasMaxLength(250);
    }
}
