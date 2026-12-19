using Microsoft.EntityFrameworkCore;
using VetKlinik.DataAccess;

namespace VetKlinik.Business.Servisler;

/// <summary>Arayüzün DbContext'e dokunmadan veritabanını hazırlamasını sağlar.</summary>
public class VeritabaniServisi
{
    private readonly IDbContextFactory<VetKlinikDbContext> _contextFactory;
    private readonly OrnekVeriYukleyici _ornekVeri;

    public VeritabaniServisi(IDbContextFactory<VetKlinikDbContext> contextFactory, OrnekVeriYukleyici ornekVeri)
    {
        _contextFactory = contextFactory;
        _ornekVeri = ornekVeri;
    }

    /// <summary>Eksik migration'ları uygular; tablolar günceldeyse bir şey yapmaz.</summary>
    public void Hazirla()
    {
        using VetKlinikDbContext context = _contextFactory.CreateDbContext();
        context.Database.Migrate();
    }

    public bool OrnekVeriYukle() => _ornekVeri.Yukle();
}
