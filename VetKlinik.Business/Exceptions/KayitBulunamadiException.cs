namespace VetKlinik.Business.Exceptions;

public class KayitBulunamadiException : VetKlinikException
{
    public KayitBulunamadiException(string kayitAdi, int id)
        : base($"{kayitAdi} kaydı bulunamadı (No: {id}). Kayıt silinmiş olabilir.")
    {
    }
}
