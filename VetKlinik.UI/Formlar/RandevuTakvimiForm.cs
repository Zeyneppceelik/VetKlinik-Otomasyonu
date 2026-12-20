using DevExpress.XtraEditors;
using DevExpress.XtraScheduler;
using VetKlinik.Business;
using VetKlinik.Business.Servisler;
using VetKlinik.Entities;
using VetKlinik.Entities.Enums;
using VetKlinik.UI.Ortak;

namespace VetKlinik.UI.Formlar;

/// <summary>Randevuları takvimde gösterir; sürükleyerek saat değiştirme destekler.</summary>
public class RandevuTakvimiForm : BaseForm
{
    private static readonly Color[] VeterinerRenkleri =
    {
        Color.FromArgb(168, 206, 241), Color.FromArgb(184, 224, 184), Color.FromArgb(250, 214, 160),
        Color.FromArgb(221, 194, 237), Color.FromArgb(247, 190, 190), Color.FromArgb(172, 224, 221)
    };

    private readonly RandevuServisi _randevular;
    private readonly VeterinerServisi _veterinerler;
    private readonly FormFabrikasi _formlar;
    private readonly SchedulerControl _takvim;
    private readonly SchedulerDataStorage _depo = new();
    private bool _yukleniyor;

    public RandevuTakvimiForm(
        RandevuServisi randevular, VeterinerServisi veterinerler, Oturum oturum, FormFabrikasi formlar)
    {
        _randevular = randevular;
        _veterinerler = veterinerler;
        _formlar = formlar;
        Text = "Randevu Takvimi";

        _takvim = new SchedulerControl { Dock = DockStyle.Fill, DataStorage = _depo };
        TakvimiAyarla();

        FlowLayoutPanel cubuk = Kontroller.AracCubugu(
            Kontroller.Buton("Yeni Randevu", Simgeler.Ekle, (_, _) => YeniRandevu()),
            Kontroller.Buton("Düzenle", Simgeler.Duzenle, (_, _) => SeciliyleCalis(Duzenle)),
            Kontroller.Buton("Sil", Simgeler.Sil, (_, _) => SeciliyleCalis(Sil)));

        if (oturum.MuayeneYazabilirMi)
            cubuk.Controls.Add(Kontroller.Buton("Muayene Aç", Simgeler.Muayene, (_, _) => SeciliyleCalis(MuayeneAc)));

        cubuk.Controls.Add(GorunumSecimi());

        Controls.Add(_takvim);
        Controls.Add(cubuk);
    }

    public override void VerileriYukle() => Calistir(() =>
    {
        if (_yukleniyor)
            return;

        _yukleniyor = true;
        _takvim.BeginUpdate();
        try
        {
            _depo.Appointments.Clear();
            VeterinerRenkleriniAyarla();

            TimeIntervalCollection gorunen = _takvim.ActiveView.GetVisibleIntervals();
            foreach (Randevu randevu in _randevular.TarihAraligindaListele(gorunen.Start, gorunen.End))
                _depo.Appointments.Add(TakvimKaydi(randevu));
        }
        finally
        {
            _takvim.EndUpdate();
            _yukleniyor = false;
        }
    });

    private void TakvimiAyarla()
    {
        _takvim.Start = DateTime.Today;
        _takvim.ActiveViewType = SchedulerViewType.FullWeek;
        _takvim.GoToToday();
        _takvim.OptionsCustomization.AllowAppointmentDelete = UsedAppointmentType.None;
        _takvim.OptionsCustomization.AllowAppointmentCopy = UsedAppointmentType.None;
        _takvim.OptionsCustomization.AllowInplaceEditor = UsedAppointmentType.None;
        _takvim.OptionsCustomization.AllowAppointmentMultiSelect = false;

        foreach (DayView gorunum in new[] { _takvim.DayView, _takvim.WorkWeekView, _takvim.FullWeekView })
        {
            gorunum.WorkTime = new TimeOfDayInterval(TimeSpan.FromHours(9), TimeSpan.FromHours(19));
            gorunum.ShowWorkTimeOnly = true;
            gorunum.ShowAllDayArea = false;
        }

        _takvim.PopupMenuShowing += (_, e) => e.Menu = null;
        _takvim.VisibleIntervalChanged += (_, _) =>
        {
            if (IsHandleCreated)
                VerileriYukle();
        };

        // Hazır DevExpress penceresi yerine kendi randevu formumuz açılır.
        _takvim.EditAppointmentFormShowing += (_, e) =>
        {
            e.Handled = true;
            if (RandevuId(e.Appointment) is int id)
                Calistir(() => Duzenle(id));
            else
                YeniRandevu();
        };

        _takvim.AppointmentDrop += (_, e) => e.Allow = ZamanDegistir(e.SourceAppointment, e.EditedAppointment);
        _takvim.AppointmentResized += (_, e) =>
        {
            e.Allow = ZamanDegistir(e.SourceAppointment, e.EditedAppointment);
            e.Handled = true;
        };
    }

    private RadioGroup GorunumSecimi()
    {
        var secim = new RadioGroup { Width = LogicalToDeviceUnits(360), Height = 32, Margin = new Padding(16, 0, 0, 0) };
        secim.Properties.Columns = 4;
        secim.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[]
        {
            new(SchedulerViewType.Day, "Gün"), new(SchedulerViewType.WorkWeek, "İş haftası"),
            new(SchedulerViewType.FullWeek, "Hafta"), new(SchedulerViewType.Month, "Ay")
        });
        secim.EditValue = _takvim.ActiveViewType;
        secim.EditValueChanged += (_, _) => _takvim.ActiveViewType = (SchedulerViewType)secim.EditValue;
        return secim;
    }

    private void VeterinerRenkleriniAyarla()
    {
        IAppointmentLabelStorage etiketler = _depo.Appointments.Labels;
        etiketler.Clear();
        List<Veteriner> veterinerler = _veterinerler.Listele();

        for (int i = 0; i < veterinerler.Count; i++)
        {
            IAppointmentLabel etiket = etiketler.CreateNewLabel(
                veterinerler[i].Id, veterinerler[i].AdSoyad);
            etiket.SetColor(VeterinerRenkleri[i % VeterinerRenkleri.Length]);
            etiketler.Add(etiket);
        }
    }

    private Appointment TakvimKaydi(Randevu randevu)
    {
        Appointment kayit = _depo.CreateAppointment(
            AppointmentType.Normal, randevu.BaslangicZamani, randevu.BitisZamani);
        kayit.SetId(randevu.Id);
        kayit.Subject = $"{randevu.Hayvan?.Ad} ({randevu.Hayvan?.Sahip?.AdSoyad})";
        if (randevu.Durum != RandevuDurumu.Planlandi)
            kayit.Subject = $"[{randevu.Durum.Metin()}] {kayit.Subject}";
        kayit.Location = randevu.Veteriner?.AdSoyad;
        kayit.Description = randevu.Sebep;
        kayit.LabelKey = randevu.VeterinerId;
        return kayit;
    }

    private static int? RandevuId(Appointment kayit) => kayit.Id as int?;

    private bool ZamanDegistir(Appointment eski, Appointment yeni) => Calistir(() =>
    {
        Randevu randevu = _randevular.GetirId(RandevuId(eski)!.Value);
        randevu.BaslangicZamani = yeni.Start;
        randevu.BitisZamani = yeni.End;
        _randevular.Guncelle(randevu);
    });

    private void SeciliyleCalis(Action<int> islem)
    {
        if (_takvim.SelectedAppointments.Count == 0 || RandevuId(_takvim.SelectedAppointments[0]) is not int id)
        {
            Mesaj.Bilgi(this, "Önce takvimden bir randevu seçin.");
            return;
        }

        Calistir(() => islem(id));
    }

    private void YeniRandevu() => Calistir(() =>
    {
        DateTime baslangic = _takvim.SelectedInterval.Start;
        if (baslangic.TimeOfDay == TimeSpan.Zero)
            baslangic = baslangic.AddHours(9);

        var randevu = new Randevu { BaslangicZamani = baslangic, BitisZamani = baslangic.AddMinutes(30) };
        if (_formlar.DialogAc<RandevuForm>(this, randevu))
            VerileriYukle();
    });

    private void Duzenle(int id)
    {
        if (_formlar.DialogAc<RandevuForm>(this, _randevular.GetirId(id)))
            VerileriYukle();
    }

    private void Sil(int id)
    {
        if (!Mesaj.Onay(this, "Seçili randevu silinsin mi?"))
            return;

        _randevular.Sil(id);
        VerileriYukle();
    }

    private void MuayeneAc(int id)
    {
        Randevu randevu = _randevular.GetirId(id);
        var muayene = new Muayene
        {
            RandevuId = randevu.Id, HayvanId = randevu.HayvanId, VeterinerId = randevu.VeterinerId,
            Sikayet = randevu.Sebep ?? string.Empty
        };

        if (_formlar.DialogAc<MuayeneForm>(this, muayene))
            VerileriYukle();
    }
}
