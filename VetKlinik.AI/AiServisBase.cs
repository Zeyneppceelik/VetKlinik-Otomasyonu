using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using VetKlinik.AI.Modeller;

namespace VetKlinik.AI;

/// <summary>
/// Sağlayıcılardan bağımsız kısım: istemler, JSON çözümleme ve hata yönetimi.
/// Alt sınıflar yalnızca kendi API biçimlerini bilir.
/// </summary>
public abstract class AiServisBase : IAiService
{
    private const string UlasilamadiMesaji = "Yapay zeka servisine ulaşılamadı.";

    private static readonly JsonSerializerOptions JsonSecenekleri = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter(null, allowIntegerValues: false) }
    };

    private readonly HttpClient _httpClient;

    protected SaglayiciAyari Ayar { get; }

    protected AiServisBase(HttpClient httpClient, SaglayiciAyari ayar)
    {
        _httpClient = httpClient;
        Ayar = ayar;
    }

    public Task<string> OzetleAsync(MuayeneBilgisi muayene, CancellationToken iptal = default) =>
        MetinUretAsync(
            "Bir veteriner kliniğinde kayıt asistanısın. Verilen muayeneyi klinik kaydı için Türkçe, " +
            "en fazla 4 cümleyle özetle. Verilmeyen hiçbir bilgiyi, teşhisi veya ilacı ekleme. " +
            "Düz metin yaz, biçimlendirme kullanma.",
            MuayeneMetni(muayene), false, iptal);

    public Task<string> SahipBilgilendirmesiUretAsync(MuayeneBilgisi muayene, CancellationToken iptal = default) =>
        MetinUretAsync(
            "Bir veteriner kliniği adına hayvan sahibine bilgilendirme metni yazıyorsun. Türkçe, sade ve " +
            "nazik bir dil kullan, tıbbi terimleri açıkla, en fazla 8 cümle yaz. Yalnızca verilen teşhis ve " +
            "reçeteye dayan; yeni ilaç, doz veya teşhis önerme. Düz metin yaz, biçimlendirme kullanma.",
            MuayeneMetni(muayene), false, iptal);

    public Task<string> SoruCevapAsync(string hayvanGecmisi, string soru, CancellationToken iptal = default) =>
        MetinUretAsync(
            "Veterinere yardımcı olan bir asistansın. Soruyu yalnızca verilen hayvan geçmişine dayanarak " +
            "Türkçe ve kısa cevapla. Geçmişte bilgi yoksa bunu açıkça söyle, tahmin yürütme. " +
            "Düz metin yaz, biçimlendirme kullanma.",
            $"HAYVAN GEÇMİŞİ\n{hayvanGecmisi}\n\nSORU\n{soru}", false, iptal);

    public async Task<AramaFiltresi> AramaFiltresiCikarAsync(string cumle, CancellationToken iptal = default)
    {
        string cevap = await MetinUretAsync(AramaIstemi(DateTime.Today), cumle, true, iptal);

        try
        {
            return JsonSerializer.Deserialize<AramaFiltresi>(JsonKismi(cevap), JsonSecenekleri)
                ?? throw new JsonException("Boş filtre");
        }
        catch (JsonException hata)
        {
            throw new AiServisException("Arama cümlesi anlaşılamadı. Daha açık bir ifadeyle tekrar deneyin.", hata);
        }
    }

    /// <summary>Sağlayıcıya özel HTTP isteğini hazırlar.</summary>
    protected abstract HttpRequestMessage IstekOlustur(string sistem, string mesaj, bool json);

    /// <summary>Sağlayıcının cevabından üretilen metni çıkarır.</summary>
    protected abstract string? MetniOku(JsonElement cevap);

    protected virtual void AyarlariDenetle()
    {
        if (string.IsNullOrWhiteSpace(Ayar.Model) || !Uri.TryCreate(Ayar.ApiAdresi, UriKind.Absolute, out _))
            throw new AiServisException("Yapay zeka ayarları eksik. appsettings.json dosyasında model adını ve API adresini doldurun.");
    }

    protected Uri AdresOlustur(string yol) => new(Ayar.ApiAdresi.TrimEnd('/') + "/" + yol);

    private async Task<string> MetinUretAsync(string sistem, string mesaj, bool json, CancellationToken iptal)
    {
        AyarlariDenetle();

        try
        {
            using HttpRequestMessage istek = IstekOlustur(sistem, mesaj, json);
            using HttpResponseMessage yanit = await _httpClient.SendAsync(istek, iptal);

            if (!yanit.IsSuccessStatusCode)
                throw new AiServisException($"{UlasilamadiMesaji} {DurumAciklamasi((int)yanit.StatusCode)}");

            JsonElement govde = await yanit.Content.ReadFromJsonAsync<JsonElement>(iptal);
            string? metin = MetniOku(govde);

            return string.IsNullOrWhiteSpace(metin)
                ? throw new AiServisException("Yapay zeka boş cevap döndürdü. Tekrar deneyin.")
                : metin.Trim();
        }
        catch (HttpRequestException hata)
        {
            throw new AiServisException($"{UlasilamadiMesaji} İnternet bağlantınızı ve API adresini kontrol edin.", hata);
        }
        catch (OperationCanceledException hata) when (!iptal.IsCancellationRequested)
        {
            throw new AiServisException($"{UlasilamadiMesaji} Cevap zamanında gelmedi.", hata);
        }
        catch (Exception hata) when (hata is JsonException or KeyNotFoundException
            or InvalidOperationException or IndexOutOfRangeException)
        {
            throw new AiServisException("Yapay zekadan beklenmeyen bir cevap geldi.", hata);
        }
    }

    private static string DurumAciklamasi(int kod) => kod switch
    {
        400 or 401 or 403 => "API anahtarını kontrol edin.",
        404 => "Model adını kontrol edin.",
        429 => "Kullanım kotası doldu, biraz sonra tekrar deneyin.",
        _ => $"Servis {kod} hatası verdi."
    };

    private static string JsonKismi(string cevap)
    {
        // Bazı modeller JSON'u ``` blokları içinde döndürür.
        int bas = cevap.IndexOf('{');
        int son = cevap.LastIndexOf('}');
        return bas >= 0 && son > bas ? cevap[bas..(son + 1)] : cevap;
    }

    private static string MuayeneMetni(MuayeneBilgisi m)
    {
        var metin = new StringBuilder()
            .AppendLine($"Hasta: {m.HayvanTuru}, ırk: {m.Irk ?? "belirtilmedi"}, {m.Yas} yaş, {m.Kilo} kg")
            .AppendLine($"Şikayet: {m.Sikayet}")
            .AppendLine($"Bulgular: {m.Bulgular ?? "-"}")
            .AppendLine($"Teşhis: {m.Teshis ?? "-"}")
            .AppendLine($"Notlar: {m.Notlar ?? "-"}")
            .AppendLine("Reçete:");

        foreach (string kalem in m.Recete.DefaultIfEmpty("ilaç yazılmadı"))
            metin.AppendLine($"- {kalem}");

        return metin.ToString();
    }

    private static string AramaIstemi(DateTime bugun) => $$"""
        Veteriner kliniği programında yazılan Türkçe arama cümlesini JSON filtreye çevir.
        Bugünün tarihi {{bugun:yyyy-MM-dd}} ({{bugun.DayOfWeek}}). Haftalar pazartesi başlar.
        Yalnızca şu alanları içeren tek bir JSON nesnesi döndür, cümlede geçmeyen alanlara null yaz:
        {
          "hedef": "Hayvan" | "Randevu" | "Muayene" | "Asi",
          "hayvanTuru": "Kedi" | "Kopek" | "Kus" | "Diger" | null,
          "hayvanAdi": string | null,
          "sahipAdi": string | null,
          "veterinerAdi": string | null,
          "baslangicTarihi": "yyyy-MM-dd" | null,
          "bitisTarihi": "yyyy-MM-dd" | null,
          "randevuDurumu": "Planlandi" | "Geldi" | "Gelmedi" | "Iptal" | null,
          "asiDurumu": "Geciken" | "Yaklasan" | null
        }
        bitisTarihi aralığa dahildir. İsimlerden "Hoca", "Bey", "Hanım" gibi unvanları ve ekleri çıkar.
        Örnek: "Ahmet Hoca'nın yarınki randevuları" için hedef Randevu, veterinerAdi "Ahmet",
        baslangicTarihi ve bitisTarihi {{bugun.AddDays(1):yyyy-MM-dd}} olur.
        """;
}
