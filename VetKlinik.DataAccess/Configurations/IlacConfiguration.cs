using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetKlinik.Entities;

namespace VetKlinik.DataAccess.Configurations;

public class IlacConfiguration : BaseEntityConfiguration<Ilac>
{
    protected override string TabloAdi => "Ilaclar";

    protected override string AnahtarKolonu => "IlacId";

    protected override void Ayarla(EntityTypeBuilder<Ilac> builder)
    {
        builder.Property(x => x.Ad).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Birim).HasMaxLength(20).IsRequired();
        builder.Property(x => x.BirimFiyat).HasPrecision(10, 2);
        builder.ToTable(t => t.HasCheckConstraint("CK_Ilaclar_Stok", "\"StokMiktari\" >= 0"));
    }
}
