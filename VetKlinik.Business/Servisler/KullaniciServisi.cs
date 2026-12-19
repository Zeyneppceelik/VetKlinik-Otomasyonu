using VetKlinik.Business.Dogrulama;
using VetKlinik.Business.Exceptions;
using VetKlinik.DataAccess.Repositories;
using VetKlinik.Entities;
using VetKlinik.Entities.Enums;

namespace VetKlinik.Business.Servisler;

public class KullaniciServisi : ServisBase<Kullanici>
{
    private const int EnKisaSifre = 8;

    public KullaniciServisi(IRepository<Kullanici> repository, IValidator<Kullanici> validator)
        : base(repository, validator)
    {
    }

    protected override string KayitAdi => "Kullanıcı";

    /// <summary>Hiç kullanıcı yoksa ilk açılışta yönetici hesabı oluşturulması gerekir.</summary>
    public bool IlkKurulumMu() => Repository.Listele().Count == 0;

    public Kullanici Olustur(string kullaniciAdi, string sifre, KullaniciRolu rol)
    {
        var kullanici = new Kullanici
        {
            KullaniciAdi = kullaniciAdi.Trim(),
            SifreHash = SifreyiHashle(sifre),
            Rol = rol
        };

        Ekle(kullanici);
        return kullanici;
    }

    /// <param name="yeniSifre">Null ise şifre değişmez.</param>
    public void BilgileriGuncelle(int kullaniciId, string kullaniciAdi, KullaniciRolu rol, string? yeniSifre)
    {
        Kullanici kullanici = AktifKaydiGetir(kullaniciId);
        kullanici.KullaniciAdi = kullaniciAdi.Trim();
        kullanici.Rol = rol;

        if (yeniSifre is not null)
            kullanici.SifreHash = SifreyiHashle(yeniSifre);

        Guncelle(kullanici);
    }

    public Kullanici GirisYap(string kullaniciAdi, string sifre)
    {
        string ad = kullaniciAdi.Trim();
        Kullanici? kullanici = Repository.Listele(k => k.KullaniciAdi == ad).FirstOrDefault();

        // Hangi bilginin yanlış olduğu söylenmez.
        if (kullanici is null || !SifreHashleyici.Dogrula(sifre, kullanici.SifreHash))
            throw new DogrulamaException("Kullanıcı adı veya şifre hatalı.");

        return kullanici;
    }

    protected override void KayitKurallari(Kullanici kullanici)
    {
        if (Repository.Listele(k => k.KullaniciAdi == kullanici.KullaniciAdi && k.Id != kullanici.Id).Count > 0)
            throw new DogrulamaException("Bu kullanıcı adı zaten kullanılıyor.");

        if (kullanici.Rol != KullaniciRolu.Admin)
            SonYoneticiKontrolu(kullanici);
    }

    protected override void SilmeKurallari(Kullanici kullanici) => SonYoneticiKontrolu(kullanici);

    private void SonYoneticiKontrolu(Kullanici kullanici)
    {
        List<Kullanici> yoneticiler = Repository.Listele(k => k.Rol == KullaniciRolu.Admin);
        if (yoneticiler.Count == 1 && yoneticiler[0].Id == kullanici.Id)
            throw new DogrulamaException("Sistemde en az bir yönetici kalmalıdır.");
    }

    private static string SifreyiHashle(string sifre)
    {
        if (string.IsNullOrWhiteSpace(sifre) || sifre.Length < EnKisaSifre)
            throw new DogrulamaException($"Şifre en az {EnKisaSifre} karakter olmalıdır.");

        return SifreHashleyici.Hashle(sifre);
    }
}
