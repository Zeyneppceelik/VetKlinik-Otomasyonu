using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;

namespace VetKlinik.UI.Ortak;

/// <summary>Yeni, düzenle, sil, yenile ve Excel'e aktarma düğmeleri olan liste ekranı.</summary>
public abstract class ListeForm<T> : BaseForm where T : BaseEntity
{
    private readonly FlowLayoutPanel _aracCubugu;

    protected GridControl Grid { get; }

    protected GridView View { get; }

    protected IServis<T> Servis { get; }

    protected SimpleButton EkleButonu { get; }

    protected SimpleButton DuzenleButonu { get; }

    protected SimpleButton SilButonu { get; }

    protected ListeForm(IServis<T> servis, string baslik)
    {
        Servis = servis;
        Text = baslik;

        EkleButonu = Kontroller.Buton("Yeni", Simgeler.Ekle, (_, _) => Ekle());
        DuzenleButonu = Kontroller.Buton("Düzenle", Simgeler.Duzenle, (_, _) => Duzenle());
        SilButonu = Kontroller.Buton("Sil", Simgeler.Sil, (_, _) => Sil());

        View = Kontroller.GridOlustur(out GridControl grid);
        Grid = grid;
        View.RowClick += (_, e) =>
        {
            if (e.Clicks == 2 && DuzenleButonu.Enabled)
                Duzenle();
        };

        _aracCubugu = Kontroller.AracCubugu(
            EkleButonu, DuzenleButonu, SilButonu,
            Kontroller.Buton("Yenile", Simgeler.Yenile, (_, _) => VerileriYukle()),
            Kontroller.Buton("Excel'e Aktar", Simgeler.Excel, (_, _) => ExceleAktar()));

        Controls.Add(Grid);
        Controls.Add(_aracCubugu);
    }

    protected T? Secili => View.GetFocusedRow() as T;

    /// <summary>Kaydı formda açar (null ise yeni kayıt); kaydedildiyse true döner.</summary>
    protected abstract bool KayitFormuAc(T? kayit);

    protected abstract string KayitMetni(T kayit);

    protected void ButonEkle(string metin, string simge, Action islem) =>
        _aracCubugu.Controls.Add(Kontroller.Buton(metin, simge, (_, _) => islem()));

    public override void VerileriYukle() => Calistir(() =>
    {
        int? seciliId = Secili?.Id;
        Grid.DataSource = Servis.Listele();

        if (seciliId is int id)
        {
            int satir = View.LocateByValue(nameof(BaseEntity.Id), id);
            if (View.IsValidRowHandle(satir))
                View.FocusedRowHandle = satir;
        }
    });

    /// <summary>Seçili satırla işlem yapar; satır yoksa kullanıcıyı uyarır.</summary>
    protected void SeciliyleCalis(Action<T> islem)
    {
        if (Secili is not T kayit)
        {
            Mesaj.Bilgi(this, "Önce listeden bir kayıt seçin.");
            return;
        }

        Calistir(() => islem(kayit));
    }

    private void Ekle() => Calistir(() =>
    {
        if (KayitFormuAc(null))
            VerileriYukle();
    });

    private void Duzenle() => SeciliyleCalis(kayit =>
    {
        // Güncel hali okunur; vazgeçilirse listedeki nesne değişmemiş olur.
        if (KayitFormuAc(Servis.GetirId(kayit.Id)))
            VerileriYukle();
    });

    private void Sil() => SeciliyleCalis(kayit =>
    {
        if (!Mesaj.Onay(this, $"{KayitMetni(kayit)} silinsin mi?"))
            return;

        Servis.Sil(kayit.Id);
        VerileriYukle();
    });

    private void ExceleAktar()
    {
        using var pencere = new SaveFileDialog
        {
            Filter = "Excel dosyası (*.xlsx)|*.xlsx", FileName = $"{Text} {DateTime.Today:yyyy-MM-dd}.xlsx"
        };

        if (pencere.ShowDialog(this) == DialogResult.OK && Calistir(() => Grid.ExportToXlsx(pencere.FileName)))
            Mesaj.Bilgi(this, "Liste Excel dosyasına aktarıldı.");
    }
}
