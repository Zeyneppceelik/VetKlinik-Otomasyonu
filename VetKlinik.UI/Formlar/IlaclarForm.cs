using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

public class IlaclarForm : ListeForm<Ilac>
{
    private readonly FormFabrikasi _formlar;

    public IlaclarForm(IlacServisi servis, FormFabrikasi formlar) : base(servis, "İlaç Stok")
    {
        _formlar = formlar;

        View.Kolon(nameof(Ilac.Ad), "İlaç", 220);
        View.Kolon(nameof(Ilac.Birim), "Birim", 80);
        View.Kolon(nameof(Ilac.StokMiktari), "Stok", 80);
        View.Kolon(nameof(Ilac.KritikStok), "Kritik Stok", 80);
        View.Kolon(nameof(Ilac.BirimFiyat), "Birim Fiyat", 100, Kontroller.ParaBicimi);

        // Koşullu biçimlendirme: stoğu kritik seviyeye inen ilaçlar kırmızı görünür.
        var kural = new FormatConditionRuleExpression
        {
            Expression = $"[{nameof(Ilac.StokMiktari)}] <= [{nameof(Ilac.KritikStok)}]"
        };
        kural.Appearance.BackColor = Color.FromArgb(250, 215, 215);
        kural.Appearance.ForeColor = Color.FromArgb(160, 20, 20);
        View.FormatRules.Add(new GridFormatRule { Name = "KritikStok", ApplyToRow = true, Rule = kural });

        ButonEkle("Stok Hareketi", Simgeler.Ilac, () => SeciliyleCalis(ilac =>
        {
            if (_formlar.DialogAc<StokHareketiForm>(this, ilac))
                VerileriYukle();
        }));
    }

    protected override string KayitMetni(Ilac ilac) => ilac.Ad;

    protected override bool KayitFormuAc(Ilac? ilac) => _formlar.DialogAc<IlacForm>(this, ilac ?? new Ilac());
}
