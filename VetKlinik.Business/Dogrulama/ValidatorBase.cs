namespace VetKlinik.Business.Dogrulama;

public abstract class ValidatorBase<T> : IValidator<T>
{
    public IReadOnlyList<string> Dogrula(T varlik)
    {
        var hatalar = new List<string>();
        Kontrol(varlik, hatalar);
        return hatalar;
    }

    protected abstract void Kontrol(T varlik, List<string> hatalar);

    protected static void Kural(bool gecerli, string mesaj, List<string> hatalar)
    {
        if (!gecerli)
            hatalar.Add(mesaj);
    }

    protected static void Metin(
        string? deger, string alan, int enFazla, List<string> hatalar, bool zorunlu = false)
    {
        if (string.IsNullOrWhiteSpace(deger))
            Kural(!zorunlu, $"{alan} boş bırakılamaz.", hatalar);
        else
            Kural(deger.Length <= enFazla, $"{alan} en fazla {enFazla} karakter olabilir.", hatalar);
    }
}
