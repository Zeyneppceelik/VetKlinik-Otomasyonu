namespace VetKlinik.Business.Exceptions;

/// <summary>Mesajı doğrudan kullanıcıya gösterilebilen iş kuralı hatalarının atası.</summary>
public abstract class VetKlinikException : Exception
{
    protected VetKlinikException(string mesaj) : base(mesaj)
    {
    }
}
