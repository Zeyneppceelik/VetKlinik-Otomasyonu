using Microsoft.EntityFrameworkCore;
using VetKlinik.Entities;

namespace VetKlinik.DataAccess.Repositories;

public class HayvanRepository : Repository<Hayvan>
{
    public HayvanRepository(IDbContextFactory<VetKlinikDbContext> contextFactory) : base(contextFactory)
    {
    }

    public List<Hayvan> SahibineGoreListele(int sahipId) =>
        Listele(h => h.SahipId == sahipId, h => h.Sahip);

    /// <summary>Hayvan kartı için geçmiş muayeneleri ve aşıları birlikte getirir.</summary>
    public Hayvan? GecmisiyleGetir(int hayvanId)
    {
        using VetKlinikDbContext context = ContextFactory.CreateDbContext();
        return context.Hayvanlar
            .AsNoTracking()
            .AsSplitQuery()
            .Include(h => h.Sahip)
            .Include(h => h.Muayeneler.Where(m => m.AktifMi).OrderByDescending(m => m.Tarih))
                .ThenInclude(m => m.Veteriner)
            .Include(h => h.Muayeneler.Where(m => m.AktifMi).OrderByDescending(m => m.Tarih))
                .ThenInclude(m => m.ReceteKalemleri)
                .ThenInclude(k => k.Ilac)
            .Include(h => h.AsiKayitlari.Where(a => a.AktifMi).OrderByDescending(a => a.UygulamaTarihi))
                .ThenInclude(a => a.Asi)
            .FirstOrDefault(h => h.Id == hayvanId);
    }
}
