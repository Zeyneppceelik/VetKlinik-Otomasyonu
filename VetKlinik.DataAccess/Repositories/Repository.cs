using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Entities;

namespace VetKlinik.DataAccess.Repositories;

/// <summary>
/// Her işlem kendi kısa ömürlü DbContext'ini açar. Böylece masaüstünde açık duran
/// formlar eski veriyi bellekte tutmaz ve yarım kalan değişiklikler birbirine karışmaz.
/// </summary>
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly IDbContextFactory<VetKlinikDbContext> ContextFactory;

    public Repository(IDbContextFactory<VetKlinikDbContext> contextFactory)
    {
        ContextFactory = contextFactory;
    }

    public void Ekle(T varlik) => DurumlaKaydet(varlik, EntityState.Added);

    public void Guncelle(T varlik) => DurumlaKaydet(varlik, EntityState.Modified);

    public void Sil(T varlik)
    {
        varlik.PasifYap();
        DurumlaKaydet(varlik, EntityState.Modified);
    }

    public T? GetirId(int id, params Expression<Func<T, object?>>[] iliskiler)
    {
        using VetKlinikDbContext context = ContextFactory.CreateDbContext();
        return Sorgu(context, iliskiler).FirstOrDefault(x => x.Id == id);
    }

    public List<T> Listele(
        Expression<Func<T, bool>>? filtre = null, params Expression<Func<T, object?>>[] iliskiler)
    {
        using VetKlinikDbContext context = ContextFactory.CreateDbContext();
        IQueryable<T> sorgu = Sorgu(context, iliskiler).Where(x => x.AktifMi);

        if (filtre is not null)
            sorgu = sorgu.Where(filtre);

        return sorgu.OrderBy(x => x.Id).ToList();
    }

    private static IQueryable<T> Sorgu(
        VetKlinikDbContext context, IEnumerable<Expression<Func<T, object?>>> iliskiler) =>
        iliskiler.Aggregate(
            context.Set<T>().AsNoTracking(), (sorgu, iliski) => sorgu.Include(iliski));

    private void DurumlaKaydet(T varlik, EntityState durum)
    {
        using VetKlinikDbContext context = ContextFactory.CreateDbContext();

        // Entry yalnızca bu varlığı izler; bağlı nesneler yanlışlıkla tekrar eklenmez.
        context.Entry(varlik).State = durum;
        context.SaveChanges();
    }
}
