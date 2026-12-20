using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

/// <summary>Yaklaşan ve geciken aşılar ile bütün aşı uygulamaları.</summary>
public class AsiTakibiForm : BaseForm
{
    private const int YaklasanGun = 30;

    private readonly AsiServisi _servis;
    private readonly FormFabrikasi _formlar;
    private readonly GridView _takipView;
    private readonly GridControl _takipGrid;
    private readonly GridView _kayitView;
    private readonly GridControl _kayitGrid;
    private readonly XtraTabControl _sekmeler = new() { Dock = DockStyle.Fill };

    public AsiTakibiForm(AsiServisi servis, FormFabrikasi formlar)
    {
        _servis = servis;
        _formlar = formlar;
        Text = "Aşı Takibi";

        _takipView = Kontroller.GridOlustur(out _takipGrid);
        _takipView.Kolon(nameof(AsiKaydi.SonrakiTarih), "Sonraki Doz", 100, Kontroller.TarihBicimi);
        KayitKolonlari(_takipView);
        _takipView.Kolon("Hayvan.Sahip.Telefon", "Telefon");

        var gecikenKurali = new FormatConditionRuleExpression
        {
            Expression = $"[{nameof(AsiKaydi.SonrakiTarih)}] < LocalDateTimeToday()"
        };
        gecikenKurali.Appearance.BackColor = Color.FromArgb(250, 215, 215);
        gecikenKurali.Appearance.ForeColor = Color.FromArgb(160, 20, 20);
        _takipView.FormatRules.Add(new GridFormatRule { Name = "Geciken", ApplyToRow = true, Rule = gecikenKurali });

        _kayitView = Kontroller.GridOlustur(out _kayitGrid);
        _kayitView.Kolon(nameof(AsiKaydi.UygulamaTarihi), "Uygulama", 100, Kontroller.TarihBicimi);
        KayitKolonlari(_kayitView);
        _kayitView.Kolon(nameof(AsiKaydi.SonrakiTarih), "Sonraki Doz", 100, Kontroller.TarihBicimi);

        SekmeEkle($"Geciken ve {YaklasanGun} gün içindeki aşılar", _takipGrid);
        SekmeEkle("Tüm uygulamalar", _kayitGrid);

        Controls.Add(_sekmeler);
        Controls.Add(Kontroller.AracCubugu(
            Kontroller.Buton("Aşı Uygula", Simgeler.Ekle, (_, _) => Uygula()),
            Kontroller.Buton("Düzenle", Simgeler.Duzenle, (_, _) => SeciliyleCalis(Duzenle)),
            Kontroller.Buton("Sil", Simgeler.Sil, (_, _) => SeciliyleCalis(Sil)),
            Kontroller.Buton("Yenile", Simgeler.Yenile, (_, _) => VerileriYukle()),
            Kontroller.Buton("Aşı Tanımları", Simgeler.Asi, (_, _) => TanimlariAc())));
    }

    private GridView AktifView => _sekmeler.SelectedTabPageIndex == 0 ? _takipView : _kayitView;

    public override void VerileriYukle() => Calistir(() =>
    {
        _takipGrid.DataSource = _servis.GecikenAsilar().Concat(_servis.YaklasanAsilar(YaklasanGun)).ToList();
        _kayitGrid.DataSource = _servis.KayitlariListele().OrderByDescending(k => k.UygulamaTarihi).ToList();
    });

    private static void KayitKolonlari(GridView view)
    {
        view.Kolon("Asi.Ad", "Aşı", 130);
        view.Kolon("Hayvan.Ad", "Hayvan");
        view.Kolon(nameof(AsiKaydi.HayvanTurAdi), "Tür", 70);
        view.Kolon("Hayvan.Sahip.AdSoyad", "Sahibi", 130);
        view.Kolon("Veteriner.AdSoyad", "Veteriner", 130);
    }

    private void SekmeEkle(string baslik, Control icerik)
    {
        XtraTabPage sayfa = _sekmeler.TabPages.Add(baslik);
        sayfa.Controls.Add(icerik);
    }

    /// <summary>Takip listesinde seçili kayıt varsa aynı aşının yeni dozu için form dolu açılır.</summary>
    private void Uygula() => Calistir(() =>
    {
        var yeni = new AsiKaydi();
        if (_sekmeler.SelectedTabPageIndex == 0 && _takipView.GetFocusedRow() is AsiKaydi onceki)
        {
            yeni.HayvanId = onceki.HayvanId;
            yeni.AsiId = onceki.AsiId;
            yeni.VeterinerId = onceki.VeterinerId;
        }

        if (_formlar.DialogAc<AsiKaydiForm>(this, yeni))
            VerileriYukle();
    });

    private void Duzenle(AsiKaydi kayit)
    {
        if (_formlar.DialogAc<AsiKaydiForm>(this, kayit))
            VerileriYukle();
    }

    private void Sil(AsiKaydi kayit)
    {
        if (!Mesaj.Onay(this, $"{kayit.Hayvan?.Ad} için {kayit.Asi?.Ad} uygulaması silinsin mi?"))
            return;

        _servis.KayitSil(kayit.Id);
        VerileriYukle();
    }

    private void TanimlariAc()
    {
        using var form = _formlar.Olustur<AsiTanimlariForm>();
        form.ShowDialog(this);
        VerileriYukle();
    }

    private void SeciliyleCalis(Action<AsiKaydi> islem)
    {
        if (AktifView.GetFocusedRow() is AsiKaydi kayit)
            Calistir(() => islem(kayit));
        else
            Mesaj.Bilgi(this, "Önce listeden bir kayıt seçin.");
    }
}
