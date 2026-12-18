using System.Linq.Expressions;
using VetKlinik.Entities;

namespace VetKlinik.DataAccess.Repositories;

public interface IRepository<T> where T : BaseEntity
{
    void Ekle(T varlik);

    void Guncelle(T varlik);

    /// <summary>Kaydı pasif yapar; geçmiş kayıtlar korunur.</summary>
    void Sil(T varlik);

    T? GetirId(int id, params Expression<Func<T, object?>>[] iliskiler);

    /// <summary>Yalnızca aktif kayıtları döndürür.</summary>
    List<T> Listele(Expression<Func<T, bool>>? filtre = null, params Expression<Func<T, object?>>[] iliskiler);
}
