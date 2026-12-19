using System.Data.Common;
using DevExpress.XtraEditors;
using VetKlinik.AI;
using VetKlinik.Business.Exceptions;

namespace VetKlinik.UI.Ortak;

/// <summary>Kullanıcıya gösterilen mesajlar ve hata çevirileri.</summary>
public static class Mesaj
{
    private const string Baslik = "VetKlinik";

    public static void Bilgi(IWin32Window? sahip, string metin) =>
        XtraMessageBox.Show(sahip, metin, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool Onay(IWin32Window? sahip, string soru) =>
        XtraMessageBox.Show(sahip, soru, Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    public static void Hata(IWin32Window? sahip, Exception hata) =>
        XtraMessageBox.Show(sahip, Metin(hata), Baslik, MessageBoxButtons.OK,
            BeklenenMi(hata) ? MessageBoxIcon.Warning : MessageBoxIcon.Error);

    public static string Metin(Exception hata)
    {
        if (BeklenenMi(hata))
            return hata.Message;

        for (Exception? h = hata; h is not null; h = h.InnerException)
        {
            if (h is DbException)
                return "Veritabanı işlemi tamamlanamadı. PostgreSQL'in çalıştığından emin olun." +
                    $"{Environment.NewLine}{Environment.NewLine}Ayrıntı: {h.Message}";
        }

        return $"Beklenmeyen bir hata oluştu: {hata.Message}";
    }

    private static bool BeklenenMi(Exception hata) =>
        hata is VetKlinikException or AiServisException or ArgumentException;
}
