using System.Net.Http.Json;
using System.Text.Json;

namespace VetKlinik.AI;

public class GeminiAiService : AiServisBase
{
    public GeminiAiService(HttpClient httpClient, AiAyarlari ayarlar) : base(httpClient, ayarlar.Gemini)
    {
    }

    protected override void AyarlariDenetle()
    {
        base.AyarlariDenetle();

        if (string.IsNullOrWhiteSpace(Ayar.ApiAnahtari))
            throw new AiServisException("Gemini API anahtarı girilmemiş. appsettings.json dosyasındaki ApiAnahtari alanını doldurun.");
    }

    protected override HttpRequestMessage IstekOlustur(string sistem, string mesaj, bool json)
    {
        var govde = new
        {
            systemInstruction = new { parts = new[] { new { text = sistem } } },
            contents = new[] { new { role = "user", parts = new[] { new { text = mesaj } } } },
            generationConfig = new { responseMimeType = json ? "application/json" : "text/plain" }
        };

        var istek = new HttpRequestMessage(HttpMethod.Post, AdresOlustur($"models/{Ayar.Model}:generateContent"))
        {
            Content = JsonContent.Create(govde)
        };

        // Anahtar adres satırında değil başlıkta gönderilir; böylece günlüklere düşmez.
        istek.Headers.Add("x-goog-api-key", Ayar.ApiAnahtari.Trim());
        return istek;
    }

    protected override string? MetniOku(JsonElement cevap) =>
        string.Concat(cevap
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")
            .EnumerateArray()
            .Select(p => p.TryGetProperty("text", out JsonElement metin) ? metin.GetString() : null));
}
