namespace VetKlinik.Business.Exceptions;

public class DogrulamaException : VetKlinikException
{
    public IReadOnlyList<string> Hatalar { get; }

    public DogrulamaException(params string[] hatalar) : base(string.Join(Environment.NewLine, hatalar))
    {
        Hatalar = hatalar;
    }
}
