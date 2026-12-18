using Microsoft.EntityFrameworkCore;
using VetKlinik.Entities;
using VetKlinik.Entities.Enums;

namespace VetKlinik.DataAccess.Repositories;

public class MuayeneRepository : Repository<Muayene>
{
    public MuayeneRepository(IDbContextFactory<VetKlinikDbContext> contextFactory) : base(contextFactory)
    {
    }

    public Muayene? DetayliGetir(int muayeneId)
    {
        using VetKlinikDbContext context = ContextFactory.CreateDbContext();
        return context.Muayeneler
            .AsNoTracking()
            .AsSplitQuery()
            .Include(m => m.Hayvan!).ThenInclude(h => h.Sahip)
            .Include(m => m.Veteriner)
            .Include(m => m.ReceteKalemleri).ThenInclude(k => k.Ilac)
            .Include(m => m.Odemeler.Where(o => o.AktifMi))
            .FirstOrDefault(m => m.Id == muayeneId);
    }

    /// <summary>
    /// Muayeneyi, reçeteyi ve stok hareketlerini tek transaction içinde kaydeder.
    /// Stok yetmezse hiçbir şey kaydedilmez ve yetersiz ilacın Id'si döner.
    /// </summary>
    /// <param name="stokDusumleri">İlaç Id → stoktan düşülecek miktar (negatif değer iade demektir).</param>
    public int? Kaydet(Muayene muayene, IReadOnlyDictionary<int, int> stokDusumleri)
    {
        using VetKlinikDbContext context = ContextFactory.CreateDbContext();
        using var transaction = context.Database.BeginTransaction();

        int? yetersizIlacId = StokDus(context, stokDusumleri);
        if (yetersizIlacId is not null)
            return yetersizIlacId;

        if (muayene.Id != 0)
            context.ReceteKalemleri.Where(k => k.MuayeneId == muayene.Id).ExecuteDelete();

        context.Entry(muayene).State = muayene.Id == 0 ? EntityState.Added : EntityState.Modified;
        context.SaveChanges();

        foreach (ReceteKalemi kalem in muayene.ReceteKalemleri)
        {
            kalem.Id = 0;
            kalem.MuayeneId = muayene.Id;
            context.Entry(kalem).State = EntityState.Added;
        }

        if (muayene.RandevuId is int randevuId)
        {
            context.Randevular.Where(r => r.Id == randevuId)
                .ExecuteUpdate(s => s.SetProperty(r => r.Durum, RandevuDurumu.Geldi));
        }

        context.SaveChanges();
        transaction.Commit();
        return null;
    }

    /// <summary>Muayeneyi pasif yapar ve reçetedeki ilaçları stoğa iade eder.</summary>
    public void StokIadesiyleSil(Muayene muayene, IReadOnlyDictionary<int, int> iadeler)
    {
        using VetKlinikDbContext context = ContextFactory.CreateDbContext();
        using var transaction = context.Database.BeginTransaction();

        StokDus(context, iadeler);
        muayene.PasifYap();
        context.Entry(muayene).State = EntityState.Modified;

        context.SaveChanges();
        transaction.Commit();
    }

    private static int? StokDus(VetKlinikDbContext context, IReadOnlyDictionary<int, int> dusumler)
    {
        foreach ((int ilacId, int miktar) in dusumler.Where(d => d.Value != 0).OrderBy(d => d.Key))
        {
            // Koşul ve güncelleme tek SQL komutunda olduğu için stok negatife düşemez.
            int etkilenen = context.Ilaclar
                .Where(i => i.Id == ilacId && i.StokMiktari >= miktar)
                .ExecuteUpdate(s => s.SetProperty(i => i.StokMiktari, i => i.StokMiktari - miktar));

            if (etkilenen == 0)
                return ilacId;
        }

        return null;
    }
}
