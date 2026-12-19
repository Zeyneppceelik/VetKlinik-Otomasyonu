using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;

namespace VetKlinik.UI.Ortak;

/// <summary>Formların ortak hata gösterme ve yükleniyor göstergesi davranışı.</summary>
public class BaseForm : XtraForm
{
    protected BaseForm()
    {
        StartPosition = FormStartPosition.CenterParent;
    }

    /// <summary>Form sekmesi her öne geldiğinde ana form tarafından çağrılır.</summary>
    public virtual void VerileriYukle()
    {
    }

    /// <summary>İşlemi çalıştırır; hata olursa anlamlı mesaj gösterir.</summary>
    /// <returns>İşlem başarılıysa true.</returns>
    protected bool Calistir(Action islem)
    {
        try
        {
            islem();
            return true;
        }
        catch (Exception hata)
        {
            Mesaj.Hata(this, hata);
            return false;
        }
    }

    /// <summary>Uzun süren işlemi formu dondurmadan, yükleniyor göstergesiyle çalıştırır.</summary>
    protected async Task<bool> CalistirAsync(Func<Task> islem)
    {
        Exception? hata = null;
        IOverlaySplashScreenHandle gosterge = SplashScreenManager.ShowOverlayForm(this);

        try
        {
            await islem();
        }
        catch (Exception h)
        {
            hata = h;
        }
        finally
        {
            SplashScreenManager.CloseOverlayForm(gosterge);
        }

        if (hata is not null && !IsDisposed)
            Mesaj.Hata(this, hata);

        return hata is null && !IsDisposed;
    }
}
