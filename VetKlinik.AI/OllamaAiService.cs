using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace VetKlinik.AI;

public class OllamaAiService : AiServisBase
{
    public OllamaAiService(HttpClient httpClient, AiAyarlari ayarlar) : base(httpClient, ayarlar.Ollama)
    {
    }

    protected override HttpRequestMessage IstekOlustur(string sistem, string mesaj, bool json)
    {
        var govde = new JsonObject
        {
            ["model"] = Ayar.Model,
            ["stream"] = false,
            ["messages"] = new JsonArray(
                new JsonObject { ["role"] = "system", ["content"] = sistem },
                new JsonObject { ["role"] = "user", ["content"] = mesaj })
        };

        if (json)
            govde["format"] = "json";

        return new HttpRequestMessage(HttpMethod.Post, AdresOlustur("api/chat"))
        {
            Content = JsonContent.Create(govde)
        };
    }

    protected override string? MetniOku(JsonElement cevap) =>
        cevap.GetProperty("message").GetProperty("content").GetString();
}
