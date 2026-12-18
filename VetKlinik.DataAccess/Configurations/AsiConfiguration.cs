using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetKlinik.Entities;

namespace VetKlinik.DataAccess.Configurations;

public class AsiConfiguration : BaseEntityConfiguration<Asi>
{
    protected override string TabloAdi => "Asilar";

    protected override string AnahtarKolonu => "AsiId";

    protected override void Ayarla(EntityTypeBuilder<Asi> builder)
    {
        builder.Property(x => x.Ad).HasMaxLength(100).IsRequired();
        builder.Property(x => x.HedefTur).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(x => x.Ad).IsUnique().HasFilter(AktifFiltresi);
    }
}
