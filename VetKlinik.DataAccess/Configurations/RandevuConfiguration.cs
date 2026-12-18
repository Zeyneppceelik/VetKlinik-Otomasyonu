using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetKlinik.Entities;

namespace VetKlinik.DataAccess.Configurations;

public class RandevuConfiguration : BaseEntityConfiguration<Randevu>
{
    protected override string TabloAdi => "Randevular";

    protected override string AnahtarKolonu => "RandevuId";

    protected override void Ayarla(EntityTypeBuilder<Randevu> builder)
    {
        builder.Property(x => x.Sebep).HasMaxLength(250);
        builder.Property(x => x.Durum).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(x => new { x.VeterinerId, x.BaslangicZamani });
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Randevular_Zaman", "\"BitisZamani\" > \"BaslangicZamani\""));

        builder.HasOne(x => x.Hayvan).WithMany(h => h.Randevular)
            .HasForeignKey(x => x.HayvanId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Veteriner).WithMany(v => v.Randevular)
            .HasForeignKey(x => x.VeterinerId).OnDelete(DeleteBehavior.Restrict);
    }
}
