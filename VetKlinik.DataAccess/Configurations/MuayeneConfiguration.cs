using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetKlinik.Entities;

namespace VetKlinik.DataAccess.Configurations;

public class MuayeneConfiguration : BaseEntityConfiguration<Muayene>
{
    protected override string TabloAdi => "Muayeneler";

    protected override string AnahtarKolonu => "MuayeneId";

    protected override void Ayarla(EntityTypeBuilder<Muayene> builder)
    {
        builder.Property(x => x.Sikayet).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.Bulgular).HasMaxLength(2000);
        builder.Property(x => x.Teshis).HasMaxLength(1000);
        builder.Property(x => x.Notlar).HasMaxLength(2000);
        builder.Property(x => x.Ucret).HasPrecision(10, 2);
        builder.ToTable(t => t.HasCheckConstraint("CK_Muayeneler_Ucret", "\"Ucret\" >= 0"));

        // Bir randevudan en fazla bir muayene açılabilir.
        builder.HasOne(x => x.Randevu).WithOne(r => r.Muayene)
            .HasForeignKey<Muayene>(x => x.RandevuId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.RandevuId).IsUnique().HasFilter(AktifFiltresi);

        builder.HasOne(x => x.Hayvan).WithMany(h => h.Muayeneler)
            .HasForeignKey(x => x.HayvanId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Veteriner).WithMany(v => v.Muayeneler)
            .HasForeignKey(x => x.VeterinerId).OnDelete(DeleteBehavior.Restrict);
    }
}
