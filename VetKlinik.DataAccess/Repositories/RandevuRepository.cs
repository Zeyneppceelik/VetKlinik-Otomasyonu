using Microsoft.EntityFrameworkCore;
using VetKlinik.Entities;
using VetKlinik.Entities.Enums;

namespace VetKlinik.DataAccess.Repositories;

public class RandevuRepository : Repository<Randevu>
{
    public RandevuRepository(IDbContextFactory<VetKlinikDbContext> contextFactory) : base(contextFactory)
    {
    }

    public List<Randevu> TarihAraligindaListele(DateTime baslangic, DateTime bitis)
    {
        using VetKlinikDbContext context = ContextFactory.CreateDbContext();
        return context.Randevular
            .AsNoTracking()
            .Include(r => r.Hayvan!).ThenInclude(h => h.Sahip)
            .Include(r => r.Veteriner)
            .Where(r => r.AktifMi && r.BaslangicZamani < bitis && r.BitisZamani > baslangic)
            .OrderBy(r => r.BaslangicZamani)
            .ToList();
    }

    /// <summary>Uç uca gelen randevular (biri biterken diğerinin başlaması) çakışma sayılmaz.</summary>
    public bool CakismaVarMi(int veterinerId, DateTime baslangic, DateTime bitis, int haricRandevuId = 0)
    {
        using VetKlinikDbContext context = ContextFactory.CreateDbContext();
        return context.Randevular.Any(r =>
            r.AktifMi
            && r.Id != haricRandevuId
            && r.VeterinerId == veterinerId
            && r.Durum != RandevuDurumu.Iptal
            && r.BaslangicZamani < bitis
            && r.BitisZamani > baslangic);
    }
}
