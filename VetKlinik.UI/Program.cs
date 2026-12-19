using System.Globalization;
using System.IO;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraSplashScreen;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VetKlinik.AI;
using VetKlinik.Business;
using VetKlinik.Business.Servisler;
using VetKlinik.UI.Formlar;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI;

internal static class Program
{
    private const string AyarDosyasi = "appsettings.json";

    [STAThread]
    private static void Main()
    {
        ArayuzuHazirla();

        try
        {
            using ServiceProvider servisler = ServisleriOlustur();

            SplashScreenManager.ShowFluentSplashScreen(
                title: "VetKlinik", subtitle: "Veteriner Kliniği Otomasyonu",
                leftFooter: "", rightFooter: "Veritabanı hazırlanıyor...");
            try
            {
                servisler.GetRequiredService<VeritabaniServisi>().Hazirla();
            }
            finally
            {
                SplashScreenManager.CloseForm(false);
            }

            if (OturumAc(servisler))
                Application.Run(servisler.GetRequiredService<FormFabrikasi>().Olustur<AnaForm>());
        }
        catch (Exception hata)
        {
            Mesaj.Hata(null, hata);
        }
    }

    private static void ArayuzuHazirla()
    {
        CultureInfo turkce = CultureInfo.GetCultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = turkce;
        CultureInfo.DefaultThreadCurrentUICulture = turkce;
        Thread.CurrentThread.CurrentCulture = turkce;
        Thread.CurrentThread.CurrentUICulture = turkce;

        ApplicationConfiguration.Initialize();
        Application.ThreadException += (_, e) => Mesaj.Hata(null, e.Exception);

        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.5F);
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
        Localizer.Active = new TurkceMetinler();
    }

    private static ServiceProvider ServisleriOlustur()
    {
        if (!File.Exists(Path.Combine(AppContext.BaseDirectory, AyarDosyasi)))
            throw new ArgumentException(
                $"{AyarDosyasi} bulunamadı. appsettings.example.json dosyasını bu adla kopyalayıp doldurun.");

        IConfiguration ayarlar = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile(AyarDosyasi)
            .Build();

        string baglanti = ayarlar.GetConnectionString("VetKlinik")
            ?? throw new ArgumentException($"{AyarDosyasi} içinde VetKlinik bağlantı dizesi yok.");
        AiAyarlari ai = ayarlar.GetSection(nameof(AiAyarlari)).Get<AiAyarlari>() ?? new AiAyarlari();

        return new ServiceCollection()
            .VetKlinikEkle(baglanti, ai)
            .AddSingleton<FormFabrikasi>()
            .BuildServiceProvider();
    }

    private static bool OturumAc(IServiceProvider servisler)
    {
        var formlar = servisler.GetRequiredService<FormFabrikasi>();

        using Form form = servisler.GetRequiredService<KullaniciServisi>().IlkKurulumMu()
            ? formlar.Olustur<IlkKurulumForm>()
            : formlar.Olustur<GirisForm>();

        return form.ShowDialog() == DialogResult.OK;
    }
}
