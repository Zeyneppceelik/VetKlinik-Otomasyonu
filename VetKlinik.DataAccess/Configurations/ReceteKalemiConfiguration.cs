using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetKlinik.Entities;

namespace VetKlinik.DataAccess.Configurations;

public class ReceteKalemiConfiguration : BaseEntityConfiguration<ReceteKalemi>
{
    protected override string TabloAdi => "ReceteKalemleri";

    protected override string AnahtarKolonu => "ReceteKalemId";

    protected override void Ayarla(EntityTypeBuilder<ReceteKalemi> builder)
    {
        builder.Property(x => x.Doz).HasMaxLength(100);
        builder.ToTable(t => t.HasCheckConstraint("CK_ReceteKalemleri_Miktar", "\"Miktar\" > 0"));

        builder.HasOne(x => x.Muayene).WithMany(m => m.ReceteKalemleri)
            .HasForeignKey(x => x.MuayeneId).OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Ilac).WithMany()
            .HasForeignKey(x => x.IlacId).OnDelete(DeleteBehavior.Restrict);
    }
}
