using System.Linq.Expressions;
using VetKlinik.Entities;

namespace VetKlinik.Business.Servisler;

public interface IServis<T> where T : BaseEntity
{
    void Ekle(T varlik);

    void Guncelle(T varlik);

    void Sil(int id);

    T GetirId(int id);

    List<T> Listele(Expression<Func<T, bool>>? filtre = null);
}
