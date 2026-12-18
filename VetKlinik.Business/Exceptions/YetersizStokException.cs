namespace VetKlinik.Business.Exceptions;

public class YetersizStokException : VetKlinikException
{
    public YetersizStokException(string ilacAdi, int mevcutStok, string birim)
        : base($"{ilacAdi} için stok yetersiz. Mevcut stok: {mevcutStok} {birim}.")
    {
    }
}
