using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetKlinik.Entities;

namespace VetKlinik.DataAccess.Configurations;

public class VeterinerConfiguration : BaseEntityConfiguration<Veteriner>
{
    protected override string TabloAdi => "Veterinerler";

    protected override string AnahtarKolonu => "VeterinerId";

    protected override void Ayarla(EntityTypeBuilder<Veteriner> builder)
    {
        builder.Property(x => x.Ad).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Soyad).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Telefon).HasMaxLength(11).IsRequired();
        builder.HasIndex(x => x.Telefon).IsUnique().HasFilter(AktifFiltresi);
        builder.Property(x => x.Uzmanlik).HasMaxLength(100);
    }
}
