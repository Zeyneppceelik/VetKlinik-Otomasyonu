using Microsoft.EntityFrameworkCore;
using VetKlinik.Entities;

namespace VetKlinik.DataAccess.Repositories;

public class AsiKaydiRepository : Repository<AsiKaydi>
{
    public AsiKaydiRepository(IDbContextFactory<VetKlinikDbContext> contextFactory) : base(contextFactory)
    {
    }

    /// <summary>
    /// Sonraki dozu verilen tarihe kadar gelen kayıtlar. Aynı aşının daha yeni dozu
    /// yapılmışsa eski kayıt listeye girmez.
    /// </summary>
    public List<AsiKaydi> SonrakiDozuGelenler(DateTime sonTarih)
    {
        using VetKlinikDbContext context = ContextFactory.CreateDbContext();
        return context.AsiKayitlari
            .AsNoTracking()
            .Include(a => a.Hayvan!).ThenInclude(h => h.Sahip)
            .Include(a => a.Asi)
            .Include(a => a.Veteriner)
            .Where(a => a.AktifMi && a.Hayvan!.AktifMi && a.SonrakiTarih <= sonTarih)
            .Where(a => !context.AsiKayitlari.Any(y =>
                y.AktifMi
                && y.HayvanId == a.HayvanId
                && y.AsiId == a.AsiId
                && (y.UygulamaTarihi > a.UygulamaTarihi
                    || (y.UygulamaTarihi == a.UygulamaTarihi && y.Id > a.Id))))
            .OrderBy(a => a.SonrakiTarih)
            .ToList();
    }
}
