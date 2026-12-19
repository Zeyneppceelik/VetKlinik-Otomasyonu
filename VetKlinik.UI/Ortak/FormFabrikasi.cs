using Microsoft.Extensions.DependencyInjection;

namespace VetKlinik.UI.Ortak;

/// <summary>Formları servisleriyle birlikte oluşturur.</summary>
public class FormFabrikasi
{
    private readonly IServiceProvider _servisler;

    public FormFabrikasi(IServiceProvider servisler)
    {
        _servisler = servisler;
    }

    public T Olustur<T>(params object[] parametreler) where T : Form =>
        ActivatorUtilities.CreateInstance<T>(_servisler, parametreler);

    public Form Olustur(Type formTipi) => (Form)ActivatorUtilities.CreateInstance(_servisler, formTipi);

    /// <returns>Form onaylanarak kapatıldıysa true.</returns>
    public bool DialogAc<T>(IWin32Window sahip, params object[] parametreler) where T : Form
    {
        using T form = Olustur<T>(parametreler);
        return form.ShowDialog(sahip) == DialogResult.OK;
    }
}
