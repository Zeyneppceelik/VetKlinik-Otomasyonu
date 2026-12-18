using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetKlinik.Entities;

namespace VetKlinik.DataAccess.Configurations;

public class OdemeConfiguration : BaseEntityConfiguration<Odeme>
{
    protected override string TabloAdi => "Odemeler";

    protected override string AnahtarKolonu => "OdemeId";

    protected override void Ayarla(EntityTypeBuilder<Odeme> builder)
    {
        builder.Property(x => x.Tutar).HasPrecision(10, 2);
        builder.Property(x => x.OdemeTipi).HasConversion<string>().HasMaxLength(10);
        builder.ToTable(t => t.HasCheckConstraint("CK_Odemeler_Tutar", "\"Tutar\" > 0"));

        builder.HasOne(x => x.Muayene).WithMany(m => m.Odemeler)
            .HasForeignKey(x => x.MuayeneId).OnDelete(DeleteBehavior.Restrict);
    }
}
