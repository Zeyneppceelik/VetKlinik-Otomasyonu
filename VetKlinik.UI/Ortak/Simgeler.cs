using DevExpress.Images;
using DevExpress.Utils.Svg;

namespace VetKlinik.UI.Ortak;

/// <summary>DevExpress simge kütüphanesinden kullanılan simgeler.</summary>
public static class Simgeler
{
    private const string Genel = "svgimages/icon%20builder/";
    private const string Outlook = "svgimages/outlook%20inspired/";

    public const string Ekle = Genel + "actions_addcircled.svg";
    public const string Duzenle = "svgimages/xaf/action_inline_edit.svg";
    public const string Sil = Genel + "actions_trash.svg";
    public const string Yenile = Genel + "actions_refresh.svg";
    public const string Excel = "svgimages/export/exporttoxlsx.svg";
    public const string Kaydet = "svgimages/xaf/action_save.svg";
    public const string Panel = Genel + "actions_home.svg";
    public const string Sahip = Outlook + "customers.svg";
    public const string Hayvan = Outlook + "customerprofilereport.svg";
    public const string Veteriner = "devav/view/employees.svg";
    public const string Takvim = "svgimages/scheduling/calendar.svg";
    public const string Muayene = Outlook + "employeetasklist.svg";
    public const string Asi = "svgimages/scheduling/appointmentreminder.svg";
    public const string Ilac = "svgimages/business%20objects/bo_product_group.svg";
    public const string Rapor = "svgimages/business%20objects/bo_report.svg";
    public const string Yapay = Genel + "actions_comment.svg";
    public const string Kullanici = Genel + "security_key.svg";
    public const string Odeme = Outlook + "payment.svg";
    public const string Ara = "svgimages/find/find.svg";
    public const string Onay = Genel + "actions_checkcircled.svg";
    public const string Kopyala = "svgimages/edit/copy.svg";
    public const string Yazdir = "svgimages/print/print.svg";

    public static SvgImage? Getir(string ad) => ImageResourceCache.Default.GetSvgImage(ad);
}
