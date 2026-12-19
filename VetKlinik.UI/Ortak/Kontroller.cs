using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using VetKlinik.Business;
using VetKlinik.Entities.Enums;

namespace VetKlinik.UI.Ortak;

/// <summary>Formlarda tekrar eden kontrol ayarları.</summary>
public static class Kontroller
{
    public const string TarihBicimi = "dd.MM.yyyy";
    public const string TarihSaatBicimi = "dd.MM.yyyy HH:mm";
    public const string ParaBicimi = "#,##0.00 TL";

    public static SimpleButton Buton(string metin, string simge, EventHandler tiklandi)
    {
        var buton = new SimpleButton { Text = metin, Margin = new Padding(0, 0, 6, 0) };
        buton.ImageOptions.SvgImage = Simgeler.Getir(simge);
        buton.ImageOptions.SvgImageSize = new Size(18, 18);
        buton.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        buton.Size = new Size(buton.CalcBestSize().Width + 16, 32);
        buton.Click += tiklandi;
        return buton;
    }

    /// <summary>Formun üstündeki düğme satırı.</summary>
    public static FlowLayoutPanel AracCubugu(params Control[] dugmeler)
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top, Height = 48, Padding = new Padding(8), WrapContents = false
        };
        panel.Controls.AddRange(dugmeler);
        return panel;
    }

    public static GridView GridOlustur(out GridControl grid, bool arama = true)
    {
        grid = new GridControl { Dock = DockStyle.Fill };
        var view = new GridView(grid);
        grid.MainView = view;
        GridAyarla(view, arama);
        return view;
    }

    public static void GridAyarla(GridView view, bool arama)
    {
        view.OptionsBehavior.AutoPopulateColumns = false;
        view.OptionsBehavior.Editable = false;
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ShowIndicator = false;
        view.OptionsView.EnableAppearanceEvenRow = true;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.OptionsDetail.ShowDetailTabs = false;
        view.OptionsMenu.EnableColumnMenu = false;
        view.FocusRectStyle = DrawFocusRectStyle.RowFocus;

        if (arama)
        {
            view.OptionsFind.AlwaysVisible = true;
            view.OptionsFind.FindNullPrompt = "Listede ara...";
            view.OptionsFind.ShowFindButton = false;
            view.OptionsFind.ShowClearButton = false;
            view.OptionsFind.ShowCloseButton = false;
        }

        view.CustomColumnDisplayText += (_, e) => e.DisplayText = e.Value switch
        {
            RandevuDurumu d => d.Metin(),
            Cinsiyet c => c.Metin(),
            HayvanTuru t => t.Metin(),
            _ => e.DisplayText
        };
    }

    public static GridColumn Kolon(
        this ColumnView view, string alan, string baslik, int genislik = 100, string? bicim = null)
    {
        GridColumn kolon = view.Columns.AddVisible(alan, baslik);
        kolon.Width = genislik;

        if (bicim is not null)
        {
            kolon.DisplayFormat.FormatType = FormatType.Custom;
            kolon.DisplayFormat.FormatString = bicim;
        }

        return kolon;
    }

    /// <summary>İçinde arama yapılabilen seçim kutusu. İlk kolon seçilince görünen metindir.</summary>
    public static LookUpEdit Secim(params (string Alan, string Baslik)[] kolonlar)
    {
        var secim = new LookUpEdit();
        secim.Properties.ValueMember = "Id";
        secim.Properties.DisplayMember = kolonlar[0].Alan;
        secim.Properties.NullText = "Seçiniz";
        secim.Properties.ShowFooter = false;
        secim.Properties.BestFitMode = BestFitMode.BestFitResizePopup;
        foreach ((string alan, string baslik) in kolonlar)
            secim.Properties.Columns.Add(new LookUpColumnInfo(alan, baslik));
        return secim;
    }

    public static int SeciliId(this LookUpEdit secim) => secim.EditValue is int id ? id : 0;

    public static ImageComboBoxEdit EnumSecimi<T>(Func<T, string> metin) where T : struct, Enum
    {
        var secim = new ImageComboBoxEdit();
        foreach (T deger in Enum.GetValues<T>())
            secim.Properties.Items.Add(new ImageComboBoxItem(metin(deger), deger, -1));
        secim.SelectedIndex = 0;
        return secim;
    }

    public static SpinEdit Sayi(decimal enAz, decimal enCok, int ondalik = 0)
    {
        var sayi = new SpinEdit();
        sayi.Properties.MinValue = enAz;
        sayi.Properties.MaxValue = enCok;
        sayi.Properties.IsFloatValue = ondalik > 0;
        sayi.Properties.MaskSettings.Set("mask", "N" + ondalik);
        sayi.Properties.UseMaskAsDisplayFormat = true;
        return sayi;
    }

    public static DateEdit Tarih(bool saatli = false)
    {
        var tarih = new DateEdit();
        tarih.Properties.MaskSettings.Set("mask", saatli ? TarihSaatBicimi : TarihBicimi);
        tarih.Properties.UseMaskAsDisplayFormat = true;

        if (saatli)
        {
            tarih.Properties.CalendarTimeEditing = DefaultBoolean.True;
            tarih.Properties.CalendarTimeProperties.MaskSettings.Set("mask", "HH:mm");
        }

        return tarih;
    }

    public static string? BosIseNull(this BaseEdit kontrol) =>
        string.IsNullOrWhiteSpace(kontrol.Text) ? null : kontrol.Text.Trim();
}
