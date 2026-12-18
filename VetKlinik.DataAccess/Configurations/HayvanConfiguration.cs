using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetKlinik.Entities;

namespace VetKlinik.DataAccess.Configurations;

public class HayvanConfiguration : BaseEntityConfiguration<Hayvan>
{
    protected override string TabloAdi => "Hayvanlar";

    protected override string AnahtarKolonu => "HayvanId";

    protected override void Ayarla(EntityTypeBuilder<Hayvan> builder)
    {
        // Kalıtım tek tabloda (TPH) tutulur, türü HayvanTuru kolonu belirler.
        builder.HasDiscriminator<string>("HayvanTuru")
            .HasValue<Kedi>("Kedi")
            .HasValue<Kopek>("Kopek")
            .HasValue<Kus>("Kus")
            .HasValue<DigerHayvan>("Diger");
        builder.Property("HayvanTuru").HasMaxLength(20);

        builder.Property(x => x.Ad).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Irk).HasMaxLength(50);
        builder.Property(x => x.DogumTarihi).HasColumnType("date");
        builder.Property(x => x.Kilo).HasPrecision(6, 2);
        builder.Property(x => x.CipNo).HasMaxLength(15);
        builder.HasIndex(x => x.CipNo).IsUnique().HasFilter(AktifFiltresi);
        builder.ToTable(t => t.HasCheckConstraint("CK_Hayvanlar_Kilo", "\"Kilo\" > 0"));

        builder.HasOne(x => x.Sahip).WithMany(s => s.Hayvanlar)
            .HasForeignKey(x => x.SahipId).OnDelete(DeleteBehavior.Restrict);
    }
}
