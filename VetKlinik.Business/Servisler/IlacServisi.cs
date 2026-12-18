using VetKlinik.Business.Dogrulama;
using VetKlinik.Business.Exceptions;
using VetKlinik.DataAccess.Repositories;
using VetKlinik.Entities;

namespace VetKlinik.Business.Servisler;

public class IlacServisi : ServisBase<Ilac>
{
    public IlacServisi(IRepository<Ilac> repository, IValidator<Ilac> validator) : base(repository, validator)
    {
    }

    protected override string KayitAdi => "İlaç";

    public List<Ilac> KritikStoktakiler() => Listele(i => i.StokMiktari <= i.KritikStok);

    /// <summary>Stok girişi için pozitif, çıkışı için negatif miktar verilir.</summary>
    public void StokHareketi(int ilacId, int miktar)
    {
        Ilac ilac = AktifKaydiGetir(ilacId);

        if (ilac.StokMiktari + miktar < 0)
            throw new YetersizStokException(ilac.Ad, ilac.StokMiktari, ilac.Birim);

        ilac.StokMiktari += miktar;
        Guncelle(ilac);
    }
}
