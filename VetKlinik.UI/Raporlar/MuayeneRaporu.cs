using DevExpress.XtraReports.UI;
using VetKlinik.Entities;

namespace VetKlinik.UI.Raporlar;

/// <summary>Muayene raporu ve ücret dökümü. Mali fatura yerine geçmez, klinik içi belgedir.</summary>
public class MuayeneRaporu : RaporBase
{
    public MuayeneRaporu(Muayene m) : base("Muayene Raporu / Fatura", $"No: {m.Id}   {m.Tarih:dd.MM.yyyy HH:mm}")
    {
        Hayvan? hayvan = m.Hayvan;
        var muayene = new DetailBand { HeightF = 100 };
        muayene.Controls.Add(BilgiTablosu(0,
            ("Hasta", $"{hayvan?.Ad} ({hayvan?.TurAdi}, {hayvan?.Irk}, {hayvan?.Yas} yaş, {hayvan?.Kilo:0.##} kg)"),
            ("Sahibi", $"{hayvan?.Sahip?.AdSoyad}, {hayvan?.Sahip?.Telefon}"),
            ("Veteriner", m.Veteriner?.AdSoyad),
            ("Şikayet", m.Sikayet),
            ("Bulgular", m.Bulgular),
            ("Teşhis", m.Teshis),
            ("Notlar", m.Notlar),
            ("Özet", m.AiOzet)));
        Bands.Add(muayene);

        if (m.ReceteKalemleri.Count > 0)
        {
            var recete = new SubBand { HeightF = 60 };
            recete.Controls.Add(BolumBasligi("Reçete", 10));
            recete.Controls.Add(ListeTablosu(38, new[] { 3F, 1F, 3F, 1F },
                new[] { "İlaç", "Miktar", "Doz", "Süre" },
                m.ReceteKalemleri.Select(k => new[]
                {
                    k.Ilac?.Ad ?? "", $"{k.Miktar} {k.Ilac?.Birim}", k.Doz ?? "",
                    k.KullanimSuresi > 0 ? $"{k.KullanimSuresi} gün" : "-"
                })));
            muayene.SubBands.Add(recete);
        }

        var ucret = new ReportFooterBand { HeightF = 110 };
        ucret.Controls.Add(BolumBasligi("Ücret", 10));
        ucret.Controls.Add(BilgiTablosu(38,
            ("Toplam ücret", $"{m.Ucret:N2} TL"),
            ("Ödenen", $"{m.OdenenTutar:N2} TL"),
            ("Kalan", $"{m.KalanTutar:N2} TL")));
        Bands.Add(ucret);
    }
}
