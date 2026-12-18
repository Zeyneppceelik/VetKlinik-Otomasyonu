using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetKlinik.Entities;

namespace VetKlinik.DataAccess.Configurations;

/// <summary>Tablo adı ve birincil anahtar kolonu gibi ortak ayarları tek yerde toplar.</summary>
public abstract class BaseEntityConfiguration<T> : IEntityTypeConfiguration<T> where T : BaseEntity
{
    protected abstract string TabloAdi { get; }

    protected abstract string AnahtarKolonu { get; }

    /// <summary>Benzersiz index'ler yalnızca aktif kayıtlara uygulanır.</summary>
    protected const string AktifFiltresi = "\"AktifMi\"";

    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.ToTable(TabloAdi);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName(AnahtarKolonu);
        Ayarla(builder);
    }

    protected abstract void Ayarla(EntityTypeBuilder<T> builder);
}
