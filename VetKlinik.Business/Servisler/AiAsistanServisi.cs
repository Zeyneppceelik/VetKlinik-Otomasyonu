using System.Text;
using VetKlinik.AI;
using VetKlinik.AI.Modeller;
using VetKlinik.Business.Exceptions;
using VetKlinik.Entities;

namespace VetKlinik.Business.Servisler;

/// <summary>Klinik verisini yapay zekaya uygun hale getirir. Sonuçlar taslaktır, burada kaydedilmez.</summary>
public class AiAsistanServisi
{
    private const int EnFazlaKayit = 20;

    private readonly IAiService _ai;
    private readonly HayvanServisi _hayvanlar;

    public AiAsistanServisi(IAiService ai, HayvanServisi hayvanlar)
    {
        _ai = ai;
        _hayvanlar = hayvanlar;
    }

    public async Task<(string Ozet, string Bilgilendirme)> MuayeneTaslagiAsync(
        Muayene muayene, Hayvan hayvan, IReadOnlyList<string> recete, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(muayene.Sikayet))
            throw new DogrulamaException("Özet için önce şikayeti yazın.");

        var bilgi = new MuayeneBilgisi(
            hayvan.TurAdi, hayvan.Irk, hayvan.Yas, hayvan.Kilo,
            muayene.Sikayet, muayene.Bulgular, muayene.Teshis, muayene.Notlar, recete);

        Task<string> ozet = _ai.OzetleAsync(bilgi, iptal);
        Task<string> bilgilendirme = _ai.SahipBilgilendirmesiUretAsync(bilgi, iptal);
        await Task.WhenAll(ozet, bilgilendirme);

        return (ozet.Result, bilgilendirme.Result);
    }

    public Task<string> SoruSorAsync(int hayvanId, string soru, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(soru))
            throw new DogrulamaException("Sorunuzu yazın.");

        return _ai.SoruCevapAsync(GecmisMetni(_hayvanlar.GecmisiyleGetir(hayvanId)), soru.Trim(), iptal);
    }

    private static string GecmisMetni(Hayvan hayvan)
    {
        var metin = new StringBuilder()
            .AppendLine($"Bugün: {DateTime.Today:dd.MM.yyyy}")
            .AppendLine($"{hayvan.TurAdi}, {hayvan.Irk}, {hayvan.Yas} yaş, {hayvan.Kilo:0.##} kg, " +
                $"{hayvan.Cinsiyet.Metin()}, kısır: {(hayvan.KisirlastirildiMi ? "evet" : "hayır")}")
            .AppendLine("Muayeneler:");

        foreach (Muayene m in hayvan.Muayeneler.OrderByDescending(m => m.Tarih).Take(EnFazlaKayit))
        {
            string ilaclar = string.Join(", ", m.ReceteKalemleri.Select(k => k.Ilac?.Ad));
            metin.AppendLine($"- {m.Tarih:dd.MM.yyyy}: şikayet {m.Sikayet}; bulgu {m.Bulgular ?? "-"}; " +
                $"teşhis {m.Teshis ?? "-"}; not {m.Notlar ?? "-"}; ilaç {(ilaclar.Length > 0 ? ilaclar : "-")}");
        }

        metin.AppendLine("Aşılar:");
        foreach (AsiKaydi a in hayvan.AsiKayitlari.OrderByDescending(a => a.UygulamaTarihi).Take(EnFazlaKayit))
            metin.AppendLine($"- {a.UygulamaTarihi:dd.MM.yyyy}: {a.Asi?.Ad}, sonraki doz {a.SonrakiTarih?.ToString("dd.MM.yyyy") ?? "yok"}");

        return metin.ToString();
    }
}
