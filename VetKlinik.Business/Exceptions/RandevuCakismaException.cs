namespace VetKlinik.Business.Exceptions;

public class RandevuCakismaException : VetKlinikException
{
    public RandevuCakismaException(DateTime baslangic, DateTime bitis)
        : base($"Seçilen veterinerin {baslangic:dd.MM.yyyy HH:mm} - {bitis:HH:mm} arasında başka bir randevusu var.")
    {
    }
}
