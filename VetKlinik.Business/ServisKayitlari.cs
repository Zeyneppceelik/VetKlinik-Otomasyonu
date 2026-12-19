using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VetKlinik.AI;
using VetKlinik.Business.Dogrulama;
using VetKlinik.Business.Servisler;
using VetKlinik.DataAccess;
using VetKlinik.DataAccess.Repositories;
using VetKlinik.Entities;

namespace VetKlinik.Business;

public static class ServisKayitlari
{
    /// <summary>Katmanların bütün sınıflarını tek yerden kaydeder; arayüz yalnızca servisleri görür.</summary>
    public static IServiceCollection VetKlinikEkle(
        this IServiceCollection services, string baglantiDizesi, AiAyarlari aiAyarlari)
    {
        services.AddSingleton<IDbContextFactory<VetKlinikDbContext>>(new VetKlinikDbContextFactory(baglantiDizesi));
        services.AddSingleton<OrnekVeriYukleyici>();

        services.AddSingleton(typeof(IRepository<>), typeof(Repository<>));
        services.AddSingleton<HayvanRepository>();
        services.AddSingleton<RandevuRepository>();
        services.AddSingleton<MuayeneRepository>();
        services.AddSingleton<AsiKaydiRepository>();

        services.AddSingleton<IValidator<Sahip>, SahipValidator>();
        services.AddSingleton<IValidator<Veteriner>, VeterinerValidator>();
        services.AddSingleton<IValidator<Hayvan>, HayvanValidator>();
        services.AddSingleton<IValidator<Randevu>, RandevuValidator>();
        services.AddSingleton<IValidator<Muayene>, MuayeneValidator>();
        services.AddSingleton<IValidator<Odeme>, OdemeValidator>();
        services.AddSingleton<IValidator<Ilac>, IlacValidator>();
        services.AddSingleton<IValidator<Asi>, AsiValidator>();
        services.AddSingleton<IValidator<AsiKaydi>, AsiKaydiValidator>();
        services.AddSingleton<IValidator<Kullanici>, KullaniciValidator>();

        services.AddSingleton<SahipServisi>();
        services.AddSingleton<VeterinerServisi>();
        services.AddSingleton<HayvanServisi>();
        services.AddSingleton<RandevuServisi>();
        services.AddSingleton<MuayeneServisi>();
        services.AddSingleton<AsiServisi>();
        services.AddSingleton<IlacServisi>();
        services.AddSingleton<RaporServisi>();
        services.AddSingleton<KullaniciServisi>();
        services.AddSingleton<VeritabaniServisi>();
        services.AddSingleton<AkilliAramaServisi>();
        services.AddSingleton<AiAsistanServisi>();
        services.AddSingleton<Oturum>();

        services.AddSingleton(aiAyarlari);
        services.AddSingleton(_ => AiServisFabrikasi.Olustur(
            aiAyarlari, new HttpClient { Timeout = TimeSpan.FromSeconds(60) }));

        return services;
    }
}
