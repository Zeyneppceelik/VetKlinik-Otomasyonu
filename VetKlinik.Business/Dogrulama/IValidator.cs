namespace VetKlinik.Business.Dogrulama;

public interface IValidator<in T>
{
    /// <returns>Hata mesajları; kayıt geçerliyse boş liste.</returns>
    IReadOnlyList<string> Dogrula(T varlik);
}
