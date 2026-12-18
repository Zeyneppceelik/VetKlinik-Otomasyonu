using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetKlinik.Entities;

namespace VetKlinik.DataAccess.Configurations;

public class AsiKaydiConfiguration : BaseEntityConfiguration<AsiKaydi>
{
    protected override string TabloAdi => "AsiKayitlari";

    protected override string AnahtarKolonu => "AsiKayitId";

    protected override void Ayarla(EntityTypeBuilder<AsiKaydi> builder)
    {
        builder.Property(x => x.UygulamaTarihi).HasColumnType("date");
        builder.Property(x => x.SonrakiTarih).HasColumnType("date");
        builder.HasIndex(x => x.SonrakiTarih);

        builder.HasOne(x => x.Hayvan).WithMany(h => h.AsiKayitlari)
            .HasForeignKey(x => x.HayvanId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Asi).WithMany()
            .HasForeignKey(x => x.AsiId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Veteriner).WithMany()
            .HasForeignKey(x => x.VeterinerId).OnDelete(DeleteBehavior.Restrict);
    }
}
