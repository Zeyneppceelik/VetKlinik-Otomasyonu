using VetKlinik.AI.Modeller;

namespace VetKlinik.AI;

public interface IAiService
{
    /// <summary>Klinik kaydı için kısa özet.</summary>
    Task<string> OzetleAsync(MuayeneBilgisi muayene, CancellationToken iptal = default);

    /// <summary>Hayvan sahibi için sade dille bilgilendirme metni.</summary>
    Task<string> SahipBilgilendirmesiUretAsync(MuayeneBilgisi muayene, CancellationToken iptal = default);

    /// <summary>Doğal dildeki cümleyi arama filtresine çevirir.</summary>
    Task<AramaFiltresi> AramaFiltresiCikarAsync(string cumle, CancellationToken iptal = default);

    /// <summary>Soruyu yalnızca verilen hayvan geçmişine dayanarak cevaplar.</summary>
    Task<string> SoruCevapAsync(string hayvanGecmisi, string soru, CancellationToken iptal = default);
}
