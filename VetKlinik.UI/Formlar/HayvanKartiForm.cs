using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using VetKlinik.Business;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

/// <summary>Hayvanın bilgileri, geçmiş muayeneleri ve aşıları.</summary>
public class HayvanKartiForm : BaseForm
{
    public HayvanKartiForm(AsiServisi asilar, Hayvan hayvan)
    {
        Text = $"Hayvan Kartı - {hayvan.Ad}";
        ClientSize = new Size(820, 560);
        ShowIcon = false;
        MinimizeBox = false;

        List<string> eksikler = asilar.EksikAsilar(hayvan.Id);
        var bilgi = new LabelControl
        {
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Padding = new Padding(12),
            Text = string.Join(Environment.NewLine,
                $"{hayvan.Ad} - {hayvan.TurAdi}, {hayvan.Irk ?? "ırkı belirtilmedi"}",
                $"{hayvan.Cinsiyet.Metin()}, {hayvan.Yas} yaş, {hayvan.Kilo:0.##} kg, " +
                    (hayvan.KisirlastirildiMi ? "kısırlaştırıldı" : "kısırlaştırılmadı"),
                $"Sahibi: {hayvan.Sahip?.AdSoyad} ({hayvan.Sahip?.Telefon})",
                $"Eksik aşılar: {(eksikler.Count > 0 ? string.Join(", ", eksikler) : "yok")}",
                hayvan.BakimHatirlatmasi())
        };

        GridView muayeneView = Kontroller.GridOlustur(out GridControl muayeneGrid, arama: false);
        muayeneView.Kolon(nameof(Muayene.Tarih), "Tarih", 110, Kontroller.TarihSaatBicimi);
        muayeneView.Kolon("Veteriner.AdSoyad", "Veteriner", 120);
        muayeneView.Kolon(nameof(Muayene.Sikayet), "Şikayet", 200);
        muayeneView.Kolon(nameof(Muayene.Teshis), "Teşhis", 200);
        muayeneGrid.DataSource = hayvan.Muayeneler.ToList();

        GridView asiView = Kontroller.GridOlustur(out GridControl asiGrid, arama: false);
        asiView.Kolon("Asi.Ad", "Aşı", 160);
        asiView.Kolon(nameof(AsiKaydi.UygulamaTarihi), "Uygulama", 100, Kontroller.TarihBicimi);
        asiView.Kolon(nameof(AsiKaydi.SonrakiTarih), "Sonraki Doz", 100, Kontroller.TarihBicimi);
        asiGrid.DataSource = hayvan.AsiKayitlari.ToList();

        var muayeneGrubu = new GroupControl { Text = "Geçmiş muayeneler", Dock = DockStyle.Fill };
        muayeneGrubu.Controls.Add(muayeneGrid);
        var asiGrubu = new GroupControl { Text = "Aşılar", Dock = DockStyle.Bottom, Height = 190 };
        asiGrubu.Controls.Add(asiGrid);

        Controls.Add(muayeneGrubu);
        Controls.Add(asiGrubu);
        Controls.Add(bilgi);
    }
}
