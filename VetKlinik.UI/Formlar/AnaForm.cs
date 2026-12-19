using DevExpress.XtraBars;
using DevExpress.XtraBars.Alerter;
using DevExpress.XtraBars.Docking2010;
using DevExpress.XtraBars.Docking2010.Views.Tabbed;
using DevExpress.XtraBars.Helpers;
using DevExpress.XtraBars.Ribbon;
using VetKlinik.Business;
using VetKlinik.Business.Servisler;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

/// <summary>Ribbon menülü ana pencere. Ekranlar sekme olarak açılır.</summary>
public class AnaForm : RibbonForm
{
    private readonly FormFabrikasi _formlar;
    private readonly AsiServisi _asilar;
    private readonly RibbonControl _ribbon = new();
    private readonly AlertControl _bildirim = new();

    public AnaForm(FormFabrikasi formlar, AsiServisi asilar, Oturum oturum)
    {
        _formlar = formlar;
        _asilar = asilar;

        Text = "VetKlinik - Veteriner Kliniği Otomasyonu";
        ClientSize = new Size(1280, 780);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        IsMdiContainer = true;

        RibbonuKur(oturum);

        var sekmeler = new TabbedView();
        sekmeler.DocumentProperties.AllowFloat = false;
        var yonetici = new DocumentManager { MdiParent = this, View = sekmeler, MenuManager = _ribbon };
        yonetici.ViewCollection.Add(sekmeler);

        // Sekme değişince başka ekranda yapılan değişiklikler de görünür.
        MdiChildActivate += (_, _) => (ActiveMdiChild as BaseForm)?.VerileriYukle();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        EkranAc(typeof(GostergePaneliForm));
        AsiBildirimiGoster();
    }

    private void RibbonuKur(Oturum oturum)
    {
        _ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
        _ribbon.ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden;
        _ribbon.ShowExpandCollapseButton = DevExpress.Utils.DefaultBoolean.False;

        var sayfa = new RibbonPage("Klinik");
        sayfa.Groups.Add(Grup("Genel",
            Dugme("Gösterge Paneli", Simgeler.Panel, typeof(GostergePaneliForm))));
        sayfa.Groups.Add(Grup("Kayıtlar",
            Dugme("Sahipler", Simgeler.Sahip, typeof(SahiplerForm)),
            Dugme("Hayvanlar", Simgeler.Hayvan, typeof(HayvanlarForm))));
        sayfa.Groups.Add(Grup("Klinik İşlemleri",
            Dugme("Randevu Takvimi", Simgeler.Takvim, typeof(RandevuTakvimiForm)),
            Dugme("Muayeneler", Simgeler.Muayene, typeof(MuayenelerForm)),
            Dugme("Aşı Takibi", Simgeler.Asi, typeof(AsiTakibiForm)),
            Dugme("İlaç Stok", Simgeler.Ilac, typeof(IlaclarForm))));
        sayfa.Groups.Add(Grup("Analiz",
            Dugme("Raporlar", Simgeler.Rapor, typeof(RaporlarForm)),
            Dugme("AI Asistan", Simgeler.Yapay, typeof(AiAsistanForm))));

        if (oturum.YoneticiMi)
        {
            sayfa.Groups.Add(Grup("Yönetim",
                Dugme("Veterinerler", Simgeler.Veteriner, typeof(VeterinerlerForm)),
                Dugme("Kullanıcılar", Simgeler.Kullanici, typeof(KullanicilarForm))));
        }

        var temalar = new SkinRibbonGalleryBarItem();
        _ribbon.Items.Add(temalar);
        SkinHelper.InitSkinGallery(temalar);
        var gorunum = new RibbonPage("Görünüm");
        gorunum.Groups.Add(Grup("Tema", temalar));

        _ribbon.Pages.Add(sayfa);
        _ribbon.Pages.Add(gorunum);

        var durum = new RibbonStatusBar { Ribbon = _ribbon };
        var kullanici = new BarStaticItem
        {
            Caption = $"Kullanıcı: {oturum.Kullanici?.KullaniciAdi} ({oturum.Kullanici?.Rol})"
        };
        _ribbon.Items.Add(kullanici);
        durum.ItemLinks.Add(kullanici);

        Controls.Add(_ribbon);
        Controls.Add(durum);
        Ribbon = _ribbon;
        StatusBar = durum;
    }

    private static RibbonPageGroup Grup(string baslik, params BarItem[] ogeler)
    {
        var grup = new RibbonPageGroup(baslik) { ShowCaptionButton = false };
        grup.ItemLinks.AddRange(ogeler);
        return grup;
    }

    private BarButtonItem Dugme(string metin, string simge, Type ekran)
    {
        var dugme = new BarButtonItem { Caption = metin, RibbonStyle = RibbonItemStyles.Large };
        dugme.ImageOptions.SvgImage = Simgeler.Getir(simge);
        dugme.ItemClick += (_, _) => EkranAc(ekran);
        _ribbon.Items.Add(dugme);
        return dugme;
    }

    /// <summary>Ekran açıksa öne getirir, değilse yeni sekmede açar.</summary>
    public void EkranAc(Type ekran)
    {
        try
        {
            Form? acik = MdiChildren.FirstOrDefault(f => f.GetType() == ekran);
            if (acik is not null)
            {
                acik.Activate();
                return;
            }

            Form form = _formlar.Olustur(ekran);
            form.MdiParent = this;
            if (form is GostergePaneliForm panel)
                panel.EkranIstendi += EkranAc;
            form.Show();
        }
        catch (Exception hata)
        {
            Mesaj.Hata(this, hata);
        }
    }

    private void AsiBildirimiGoster()
    {
        try
        {
            int geciken = _asilar.GecikenAsilar().Count;
            int yaklasan = _asilar.YaklasanAsilar().Count;
            if (geciken + yaklasan == 0)
                return;

            _bildirim.AutoFormDelay = 8000;
            _bildirim.AlertClick += (_, _) => EkranAc(typeof(AsiTakibiForm));
            _bildirim.Show(this, "Aşı hatırlatması", $"{geciken} aşı gecikti, {yaklasan} aşının zamanı yaklaşıyor.");
        }
        catch (Exception hata)
        {
            Mesaj.Hata(this, hata);
        }
    }
}
