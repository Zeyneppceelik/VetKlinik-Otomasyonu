using DevExpress.XtraEditors;
using DevExpress.XtraLayout;

namespace VetKlinik.UI.Ortak;

/// <summary>LayoutControl ile alanları alt alta dizen, Kaydet ve Vazgeç düğmeli form.</summary>
public abstract class KayitForm : BaseForm
{
    protected LayoutControl Duzen { get; }

    protected SimpleButton KaydetButonu { get; }

    protected KayitForm(string baslik, Size boyut)
    {
        Text = baslik;
        ClientSize = boyut;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ShowIcon = false;

        Duzen = new LayoutControl { Dock = DockStyle.Fill, AllowCustomization = false };
        Duzen.Root.GroupBordersVisible = false;

        KaydetButonu = Kontroller.Buton("Kaydet", Simgeler.Kaydet, (_, _) => KaydetVeKapat());
        var vazgec = new SimpleButton
        {
            Text = "Vazgeç", DialogResult = DialogResult.Cancel, Size = new Size(90, 32), Margin = new Padding(0, 0, 6, 0)
        };

        var altPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom, Height = 50, Padding = new Padding(8), FlowDirection = FlowDirection.RightToLeft
        };
        altPanel.Controls.Add(vazgec);
        altPanel.Controls.Add(KaydetButonu);

        Controls.Add(Duzen);
        Controls.Add(altPanel);
        CancelButton = vazgec;
    }

    /// <summary>Düğme yazıları ekran ölçeği ne olursa olsun sığar.</summary>
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        foreach (SimpleButton buton in KaydetButonu.Parent!.Controls.OfType<SimpleButton>())
            buton.Size = new Size(
                Math.Max(buton.Width, buton.CalcBestSize().Width + 16),
                Math.Max(buton.Height, buton.CalcBestSize().Height));
    }

    /// <summary>Alanları varlığa yazar ve servise gönderir.</summary>
    protected abstract void Kaydet();

    protected LayoutControlItem Alan(string etiket, Control kontrol)
    {
        LayoutControlItem oge = Duzen.Root.AddItem(etiket, kontrol);
        oge.TextVisible = true;
        return oge;
    }

    /// <summary>Yüksekliği formla birlikte büyüyen alan.</summary>
    protected LayoutControlItem UzunAlan(string etiket, Control kontrol, int enAzYukseklik = 60)
    {
        LayoutControlItem oge = Alan(etiket, kontrol);
        oge.SizeConstraintsType = SizeConstraintsType.Custom;
        oge.MinSize = new Size(200, enAzYukseklik);
        oge.MaxSize = Size.Empty;
        return oge;
    }

    /// <summary>Etiketi üstte duran uzun alan; diğer etiketlerin genişliğini etkilemez.</summary>
    protected LayoutControlItem UstEtiketliAlan(string etiket, Control kontrol, int enAzYukseklik)
    {
        LayoutControlItem oge = UzunAlan(etiket, kontrol, enAzYukseklik);
        oge.TextLocation = DevExpress.Utils.Locations.Top;
        oge.TextAlignMode = TextAlignModeItem.AutoSize;
        return oge;
    }

    private void KaydetVeKapat()
    {
        if (Calistir(Kaydet))
            DialogResult = DialogResult.OK;
    }
}
