using System.Linq.Expressions;
using VetKlinik.Business.Dogrulama;
using VetKlinik.Business.Exceptions;
using VetKlinik.DataAccess.Repositories;
using VetKlinik.Entities;

namespace VetKlinik.Business.Servisler;

/// <summary>Ortak CRUD akışı: önce doğrulama, sonra iş kuralı, en son kayıt.</summary>
public abstract class ServisBase<T> : IServis<T> where T : BaseEntity
{
    private readonly IValidator<T> _validator;

    protected IRepository<T> Repository { get; }

    protected ServisBase(IRepository<T> repository, IValidator<T> validator)
    {
        Repository = repository;
        _validator = validator;
    }

    /// <summary>Hata mesajlarında geçen kayıt adı.</summary>
    protected abstract string KayitAdi { get; }

    /// <summary>Listelerde birlikte getirilecek ilişkili kayıtlar.</summary>
    protected virtual Expression<Func<T, object?>>[] Iliskiler => Array.Empty<Expression<Func<T, object?>>>();

    public virtual void Ekle(T varlik)
    {
        Denetle(varlik);
        Repository.Ekle(varlik);
    }

    public virtual void Guncelle(T varlik)
    {
        AktifKaydiGetir(varlik.Id);
        Denetle(varlik);
        Repository.Guncelle(varlik);
    }

    public virtual void Sil(int id)
    {
        T varlik = AktifKaydiGetir(id);
        SilmeKurallari(varlik);
        Repository.Sil(varlik);
    }

    public virtual T GetirId(int id) =>
        Repository.GetirId(id, Iliskiler) ?? throw new KayitBulunamadiException(KayitAdi, id);

    public virtual List<T> Listele(Expression<Func<T, bool>>? filtre = null) =>
        Repository.Listele(filtre, Iliskiler);

    /// <summary>Veritabanına bakmayı gerektiren kayıt kuralları (benzersizlik, çakışma vb.).</summary>
    protected virtual void KayitKurallari(T varlik)
    {
    }

    protected virtual void SilmeKurallari(T varlik)
    {
    }

    protected void Denetle(T varlik)
    {
        Dogrula(_validator, varlik);
        KayitKurallari(varlik);
    }

    protected static void Dogrula<TVarlik>(IValidator<TVarlik> validator, TVarlik varlik)
    {
        IReadOnlyList<string> hatalar = validator.Dogrula(varlik);
        if (hatalar.Count > 0)
            throw new DogrulamaException(hatalar.Distinct().ToArray());
    }

    protected T AktifKaydiGetir(int id)
    {
        T? varlik = Repository.GetirId(id);
        return varlik is { AktifMi: true } ? varlik : throw new KayitBulunamadiException(KayitAdi, id);
    }
}
