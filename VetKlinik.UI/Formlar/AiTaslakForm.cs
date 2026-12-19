using DevExpress.XtraEditors;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

/// <summary>Yapay zekanın ürettiği taslağı gösterir. Veteriner onaylamadan muayeneye geçmez.</summary>
public class AiTaslakForm : KayitForm
{
    private readonly MemoEdit _ozet = new();
    private readonly MemoEdit _bilgilendirme = new();

    public AiTaslakForm(string ozet, string bilgilendirme) : base("Yapay Zeka Taslağı", new Size(640, 520))
    {
        var uyari = new LabelControl
        {
            Dock = DockStyle.Top, Padding = new Padding(12, 10, 12, 4), AutoSizeMode = LabelAutoSizeMode.Vertical,
            Text = "Bu metinler yapay zekanın hazırladığı taslaktır. Kontrol edip gerekirse düzeltin."
        };
        Controls.Add(uyari);

        _ozet.Text = ozet.ReplaceLineEndings();
        _bilgilendirme.Text = bilgilendirme.ReplaceLineEndings();

        UstEtiketliAlan("Klinik özeti", _ozet, 120);
        UstEtiketliAlan("Sahip için bilgilendirme", _bilgilendirme, 160);

        KaydetButonu.Text = "Özeti Onayla";
        KaydetButonu.ImageOptions.SvgImage = Simgeler.Getir(Simgeler.Onay);
        KaydetButonu.Width = 130;
        KaydetButonu.Parent!.Controls.Add(Kontroller.Buton(
            "Bilgilendirmeyi Kopyala", Simgeler.Kopyala, (_, _) => Kopyala()));
    }

    public string OnaylananOzet => _ozet.Text.Trim();

    protected override void Kaydet()
    {
        // Onaylanan özet muayene formuna aktarılır; veritabanına oradaki Kaydet ile yazılır.
    }

    private void Kopyala()
    {
        if (!string.IsNullOrWhiteSpace(_bilgilendirme.Text))
            Calistir(() => Clipboard.SetText(_bilgilendirme.Text));
    }
}
