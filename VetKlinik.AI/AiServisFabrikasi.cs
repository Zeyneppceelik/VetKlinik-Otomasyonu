namespace VetKlinik.AI;

public static class AiServisFabrikasi
{
    /// <summary>Ayardaki sağlayıcı adına göre uygun servisi seçer.</summary>
    public static IAiService Olustur(AiAyarlari ayarlar, HttpClient httpClient) =>
        ayarlar.Saglayici.Trim().ToLowerInvariant() switch
        {
            "ollama" => new OllamaAiService(httpClient, ayarlar),
            "gemini" => new GeminiAiService(httpClient, ayarlar),
            _ => throw new AiServisException($"Bilinmeyen yapay zeka sağlayıcısı: {ayarlar.Saglayici}. Gemini veya Ollama yazın.")
        };
}
