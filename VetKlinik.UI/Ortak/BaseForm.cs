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

    /// <summary>Pencere boyutları %100 ölçeğe göre yazıldı; yüksek ölçekli ekranda büyütülür.</summary>
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (IsMdiChild || DeviceDpi <= 96)
            return;

        Rectangle alan = Screen.FromControl(this).WorkingArea;
        Size boyut = LogicalToDeviceUnits(ClientSize);
        ClientSize = new Size(Math.Min(boyut.Width, alan.Width - 40), Math.Min(boyut.Height, alan.Height - 80));
        Location = new Point(alan.X + (alan.Width - Width) / 2, alan.Y + (alan.Height - Height) / 2);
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
