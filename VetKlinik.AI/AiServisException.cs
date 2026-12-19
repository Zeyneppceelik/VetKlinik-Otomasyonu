namespace VetKlinik.AI;

/// <summary>Mesajı kullanıcıya gösterilebilen yapay zeka hataları.</summary>
public class AiServisException : Exception
{
    public AiServisException(string mesaj, Exception? icHata = null) : base(mesaj, icHata)
    {
    }
}
