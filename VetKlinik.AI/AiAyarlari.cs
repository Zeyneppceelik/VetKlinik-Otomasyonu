namespace VetKlinik.AI;

/// <summary>appsettings.json içindeki "AiAyarlari" bölümünün karşılığı.</summary>
public class AiAyarlari
{
    /// <summary>"Gemini" veya "Ollama".</summary>
    public string Saglayici { get; set; } = "Gemini";

    public SaglayiciAyari Gemini { get; set; } = new();

    public SaglayiciAyari Ollama { get; set; } = new();
}

public class SaglayiciAyari
{
    public string ApiAdresi { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public string ApiAnahtari { get; set; } = string.Empty;
}
