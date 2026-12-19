using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using VetKlinik.AI.Modeller;
using VetKlinik.Business;
using VetKlinik.Business.Exceptions;
using VetKlinik.Business.Servisler;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

/// <summary>Doğal dille arama ve hayvan geçmişine dayalı soru-cevap.</summary>
public class AiAsistanForm : BaseForm
{
    private readonly AkilliAramaServisi _arama;
    private readonly AiAsistanServisi _asistan;
    private readonly HayvanServisi _hayvanlar;

    private readonly TextEdit _cumle = new() { Width = 520, Margin = new Padding(0, 1, 6, 0) };
    private readonly LabelControl _filtreMetni = new()
    {
        Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical, Padding = new Padding(12, 2, 12, 8),
        Text = "Örnek: aşısı yaklaşan köpekler, Ahmet Hoca'nın yarınki randevuları"
    };
    private readonly GridControl _sonucGrid;

    private readonly LookUpEdit _hayvan = Kontroller.Secim(("Ad", "Hayvan"), ("TurAdi", "Tür"), ("Sahip.AdSoyad", "Sahibi"));
    private readonly TextEdit _soru = new() { Width = 480, Margin = new Padding(0, 1, 6, 0) };
    private readonly MemoEdit _sohbet = new() { Dock = DockStyle.Fill };

    public AiAsistanForm(AkilliAramaServisi arama, AiAsistanServisi asistan, HayvanServisi hayvanlar)
    {
        _arama = arama;
        _asistan = asistan;
        _hayvanlar = hayvanlar;
        Text = "AI Asistan";

        GridView view = Kontroller.GridOlustur(out _sonucGrid, arama: false);
        view.Kolon(nameof(AramaSonucu.Tarih), "Tarih", 110, Kontroller.TarihSaatBicimi);
        view.Kolon(nameof(AramaSonucu.Hayvan), "Hayvan");
        view.Kolon(nameof(AramaSonucu.Tur), "Tür", 70);
        view.Kolon(nameof(AramaSonucu.Sahip), "Sahibi", 130);
        view.Kolon(nameof(AramaSonucu.Telefon), "Telefon");
        view.Kolon(nameof(AramaSonucu.Veteriner), "Veteriner", 130);
        view.Kolon(nameof(AramaSonucu.Aciklama), "Açıklama", 220);

        var sekmeler = new XtraTabControl { Dock = DockStyle.Fill };
        XtraTabPage aramaSayfasi = sekmeler.TabPages.Add("Akıllı Arama");
        aramaSayfasi.Controls.Add(_sonucGrid);
        aramaSayfasi.Controls.Add(_filtreMetni);
        aramaSayfasi.Controls.Add(Kontroller.AracCubugu(
            _cumle, Kontroller.Buton("Ara", Simgeler.Ara, async (_, _) => await AraAsync())));

        _sohbet.Properties.ReadOnly = true;
        _hayvan.Width = 180;
        _hayvan.Margin = new Padding(0, 1, 6, 0);
        XtraTabPage soruSayfasi = sekmeler.TabPages.Add("Soru-Cevap");
        soruSayfasi.Controls.Add(_sohbet);
        soruSayfasi.Controls.Add(Kontroller.AracCubugu(
            _hayvan, _soru, Kontroller.Buton("Sor", Simgeler.Yapay, async (_, _) => await SorAsync())));

        _cumle.Properties.NullValuePrompt = "Ne aradığınızı yazın";
        _soru.Properties.NullValuePrompt = "Seçili hayvan hakkında sorunuzu yazın";
        _cumle.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) await AraAsync(); };
        _soru.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) await SorAsync(); };

        Controls.Add(sekmeler);
    }

    public override void VerileriYukle() =>
        Calistir(() => _hayvan.Properties.DataSource = _hayvanlar.Listele());

    private Task AraAsync() => CalistirAsync(async () =>
    {
        AramaFiltresi filtre = await _arama.FiltreCikarAsync(_cumle.Text);
        List<AramaSonucu> sonuclar = _arama.Ara(filtre);
        _sonucGrid.DataSource = sonuclar;
        _filtreMetni.Text = $"Anlaşılan arama: {FiltreMetni(filtre)} ({sonuclar.Count} sonuç)";
    });

    private Task SorAsync() => CalistirAsync(async () =>
    {
        if (_hayvan.SeciliId() == 0)
            throw new DogrulamaException("Önce hayvanı seçin.");

        string soru = _soru.Text;
        string cevap = await _asistan.SoruSorAsync(_hayvan.SeciliId(), soru);
        _sohbet.Text += $"{_hayvan.Text} - Soru: {soru}{Environment.NewLine}" +
            $"Öneri (yapay zeka): {cevap.ReplaceLineEndings()}{Environment.NewLine}{Environment.NewLine}";
        _sohbet.SelectionStart = _sohbet.Text.Length;
        _sohbet.ScrollToCaret();
        _soru.Text = string.Empty;
    });

    private static string FiltreMetni(AramaFiltresi f)
    {
        string hedef = f.Hedef switch
        {
            AramaHedefi.Asi => "Aşı",
            _ => f.Hedef.ToString()
        };

        var parcalar = new[]
        {
            hedef,
            f.HayvanTuru is { } tur ? $"tür {tur.Metin()}" : null,
            f.HayvanAdi is { Length: > 0 } ? $"hayvan {f.HayvanAdi}" : null,
            f.SahipAdi is { Length: > 0 } ? $"sahip {f.SahipAdi}" : null,
            f.VeterinerAdi is { Length: > 0 } ? $"veteriner {f.VeterinerAdi}" : null,
            f.BaslangicTarihi is { } bas ? $"{bas:dd.MM.yyyy} tarihinden" : null,
            f.BitisTarihi is { } son ? $"{son:dd.MM.yyyy} tarihine kadar" : null,
            f.RandevuDurumu is { } durum ? durum.Metin() : null,
            f.AsiDurumu switch { AsiDurumu.Geciken => "geciken", AsiDurumu.Yaklasan => "yaklaşan", _ => null }
        };

        return string.Join(", ", parcalar.Where(p => p is not null));
    }
}
