using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using VetKlinik.Business.Exceptions;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

public class MuayeneForm : KayitForm
{
    private readonly MuayeneServisi _servis;
    private readonly AiAsistanServisi _ai;
    private readonly Muayene _muayene;
    private readonly List<Hayvan> _hayvanlar;
    private readonly List<Ilac> _ilaclar;
    private readonly BindingList<ReceteKalemi> _recete;

    private readonly LookUpEdit _hayvan = Kontroller.Secim(("Ad", "Hayvan"), ("TurAdi", "Tür"), ("Sahip.AdSoyad", "Sahibi"));
    private readonly LookUpEdit _veteriner = Kontroller.Secim(("AdSoyad", "Veteriner"), ("Uzmanlik", "Uzmanlık"));
    private readonly DateEdit _tarih = Kontroller.Tarih(saatli: true);
    private readonly SpinEdit _ucret = Kontroller.Sayi(0, 10_000_000, 2);
    private readonly MemoEdit _sikayet = new();
    private readonly MemoEdit _bulgular = new();
    private readonly MemoEdit _teshis = new();
    private readonly MemoEdit _notlar = new();
    private readonly MemoEdit _aiOzet = new();
    private readonly GridView _receteView;

    public MuayeneForm(
        MuayeneServisi servis, HayvanServisi hayvanlar, VeterinerServisi veterinerler, IlacServisi ilaclar,
        AiAsistanServisi ai, Muayene muayene)
        : base(muayene.Id == 0 ? "Yeni Muayene" : "Muayene Düzenle", new Size(900, 680))
    {
        _servis = servis;
        _ai = ai;
        _muayene = muayene;
        _hayvanlar = hayvanlar.Listele();
        _ilaclar = ilaclar.Listele();
        _recete = new BindingList<ReceteKalemi>(muayene.ReceteKalemleri.ToList());

        _hayvan.Properties.DataSource = _hayvanlar;
        _veteriner.Properties.DataSource = veterinerler.Listele();
        _receteView = ReceteGridi(out GridControl receteGrid);

        LayoutControlItem hayvanAlani = Alan("Hayvan", _hayvan);
        Duzen.Root.AddItem("Veteriner", _veteriner, hayvanAlani, InsertType.Right);
        LayoutControlItem tarihAlani = Alan("Tarih", _tarih);
        Duzen.Root.AddItem("Ücret (TL)", _ucret, tarihAlani, InsertType.Right);

        LayoutControlItem sikayetAlani = MetinAlani("Şikayet", _sikayet);
        YanaEkle("Bulgular", _bulgular, sikayetAlani);
        LayoutControlItem teshisAlani = MetinAlani("Teşhis", _teshis);
        YanaEkle("Notlar", _notlar, teshisAlani);

        UstEtiketliAlan("Reçete", receteGrid, 170);
        UstEtiketliAlan("Yapay zeka özeti (veteriner onaylı)", _aiOzet, 90);

        SimpleButton aiButonu = Kontroller.Buton("AI ile Özetle", Simgeler.Yapay, async (_, _) => await OzetleAsync());
        KaydetButonu.Parent!.Controls.Add(aiButonu);
        SimpleButton satirSil = Kontroller.Buton("Reçete Satırını Sil", Simgeler.Sil, (_, _) => _receteView.DeleteSelectedRows());
        KaydetButonu.Parent.Controls.Add(satirSil);

        AlanlariDoldur();
    }

    protected override void Kaydet()
    {
        AlanlariOku();

        if (_muayene.Id == 0)
            _servis.Ekle(_muayene);
        else
            _servis.Guncelle(_muayene);
    }

    private void YanaEkle(string etiket, Control kontrol, LayoutControlItem komsu)
    {
        LayoutControlItem oge = Duzen.Root.AddItem(etiket, kontrol, komsu, InsertType.Right);
        oge.SizeConstraintsType = SizeConstraintsType.Custom;
        oge.MinSize = komsu.MinSize;
        oge.MaxSize = komsu.MaxSize;
    }

    /// <summary>Kalan yükseklik reçeteye kalsın diye metin alanlarının boyu sabittir.</summary>
    private LayoutControlItem MetinAlani(string etiket, Control kontrol)
    {
        LayoutControlItem oge = UzunAlan(etiket, kontrol, 85);
        oge.MaxSize = new Size(0, 85);
        return oge;
    }

    private GridView ReceteGridi(out GridControl grid)
    {
        GridView view = Kontroller.GridOlustur(out grid, arama: false);
        view.OptionsBehavior.Editable = true;
        view.OptionsView.NewItemRowPosition = NewItemRowPosition.Bottom;
        view.NewItemRowText = "İlaç eklemek için tıklayın";

        var ilacSecimi = new RepositoryItemLookUpEdit
        {
            DataSource = _ilaclar, ValueMember = nameof(Ilac.Id), DisplayMember = nameof(Ilac.Ad),
            NullText = "Seçiniz", ShowFooter = false
        };
        ilacSecimi.Columns.Add(new LookUpColumnInfo(nameof(Ilac.Ad), "İlaç", 200));
        ilacSecimi.Columns.Add(new LookUpColumnInfo(nameof(Ilac.StokMiktari), "Stok", 50));
        ilacSecimi.Columns.Add(new LookUpColumnInfo(nameof(Ilac.Birim), "Birim", 60));

        var miktar = new RepositoryItemSpinEdit { MinValue = 1, MaxValue = 10_000, IsFloatValue = false };
        var sure = new RepositoryItemSpinEdit { MinValue = 0, MaxValue = 3650, IsFloatValue = false };
        grid.RepositoryItems.AddRange(new RepositoryItem[] { ilacSecimi, miktar, sure });

        view.Kolon(nameof(ReceteKalemi.IlacId), "İlaç", 230).ColumnEdit = ilacSecimi;
        view.Kolon(nameof(ReceteKalemi.Miktar), "Miktar", 70).ColumnEdit = miktar;
        view.Kolon(nameof(ReceteKalemi.Doz), "Doz", 220);
        view.Kolon(nameof(ReceteKalemi.KullanimSuresi), "Süre (gün)", 80).ColumnEdit = sure;

        grid.DataSource = _recete;
        return view;
    }

    private void AlanlariDoldur()
    {
        if (_muayene.HayvanId > 0)
            _hayvan.EditValue = _muayene.HayvanId;
        if (_muayene.VeterinerId > 0)
            _veteriner.EditValue = _muayene.VeterinerId;

        // Randevudan açılan veya kayıtlı muayenenin hastası değiştirilemez.
        _hayvan.Enabled = _muayene.Id == 0 && _muayene.RandevuId is null;

        _tarih.DateTime = _muayene.Tarih;
        _ucret.Value = _muayene.Ucret;
        _sikayet.Text = _muayene.Sikayet;
        _bulgular.Text = _muayene.Bulgular;
        _teshis.Text = _muayene.Teshis;
        _notlar.Text = _muayene.Notlar;
        _aiOzet.Text = _muayene.AiOzet;
    }

    private void AlanlariOku()
    {
        // Grid'de yazımı süren hücre ve satır kaydedilmeden okunmaz.
        _receteView.CloseEditor();
        _receteView.UpdateCurrentRow();

        _muayene.HayvanId = _hayvan.SeciliId();
        _muayene.VeterinerId = _veteriner.SeciliId();
        _muayene.Tarih = _tarih.DateTime;
        _muayene.Ucret = _ucret.Value;
        _muayene.Sikayet = _sikayet.Text.Trim();
        _muayene.Bulgular = _bulgular.BosIseNull();
        _muayene.Teshis = _teshis.BosIseNull();
        _muayene.Notlar = _notlar.BosIseNull();
        _muayene.AiOzet = _aiOzet.BosIseNull();
        _muayene.ReceteKalemleri = _recete.ToList();
    }

    private async Task OzetleAsync()
    {
        (string Ozet, string Bilgilendirme) taslak = (string.Empty, string.Empty);

        bool basarili = await CalistirAsync(async () =>
        {
            AlanlariOku();
            Hayvan hayvan = _hayvanlar.Find(h => h.Id == _muayene.HayvanId)
                ?? throw new DogrulamaException("Özet için önce hayvanı seçin.");

            List<string> recete = _recete
                .Select(k => $"{_ilaclar.Find(i => i.Id == k.IlacId)?.Ad}, {k.Miktar} adet, {k.Doz}, {k.KullanimSuresi} gün")
                .ToList();

            taslak = await _ai.MuayeneTaslagiAsync(_muayene, hayvan, recete);
        });

        if (!basarili)
            return;

        using var form = new AiTaslakForm(taslak.Ozet, taslak.Bilgilendirme);
        if (form.ShowDialog(this) == DialogResult.OK)
            _aiOzet.Text = form.OnaylananOzet;
    }
}
