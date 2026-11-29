// GeminiServisi.cs
using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;

namespace BiletSatis.Business;

public class GeminiServisi : IYapayZekaServisi
{
    private static readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(30) };
    private readonly string _model;

    // Model adı değişirse (bkz. aşağıdaki not) yalnızca buradan değiştir
    public GeminiServisi(string model = "gemini-4-hydrogen") => _model = model;
    public async Task<AramaIstegi> DogalDildenAramaAsync(string metin, IEnumerable<string> sehirler)
    {
        string? anahtar = AnahtarOku();
        if (string.IsNullOrWhiteSpace(anahtar))
            throw new InvalidOperationException(
                "Gemini API anahtarı bulunamadı. %APPDATA%\\BiletSatis\\gemini.key dosyasına anahtarı yazın.");

        string prompt = $$"""
            Bugünün tarihi: {{DateTime.Today:yyyy-MM-dd}}.
            Kullanıcının otobüs seferi arama cümlesini JSON'a çevir.
            Geçerli şehirler: {{string.Join(", ", sehirler)}}.
            Sadece şu alanları içeren bir JSON döndür:
            {"kalkis": "şehir adı veya null", "varis": "şehir adı veya null", "tarih": "yyyy-MM-dd veya null", "siralama": "ucuz veya erken veya null"}
            "yarın", "haftaya cuma" gibi ifadeleri bugünün tarihine göre hesapla.
            Şehir adlarını yalnızca yukarıdaki listedeki yazımıyla ver.
            Cümle: {{metin}}
            """;

        var govde = new
        {
            contents = new[] { new { parts = new[] { new { text = prompt } } } },
            generationConfig = new { responseMimeType = "application/json" }
        };

        using var istek = new HttpRequestMessage(HttpMethod.Post,
            $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent");
        istek.Headers.Add("x-goog-api-key", anahtar);
        istek.Content = JsonContent.Create(govde);

        using var yanit = await _http.SendAsync(istek);
        string icerik = await yanit.Content.ReadAsStringAsync();
        if (!yanit.IsSuccessStatusCode)
        {
            if ((int)yanit.StatusCode == 429)
                throw new InvalidOperationException(
                    "Yapay zeka kullanım kotası doldu (ücretsiz katmanda günlük sınır var). Biraz bekleyip tekrar deneyin.");

            throw new InvalidOperationException(
                $"Yapay zeka servisi hata döndürdü ({(int)yanit.StatusCode}). API anahtarını ve model adını kontrol edin.");
        }
        try
        {
            using var doc = JsonDocument.Parse(icerik);
            string json = doc.RootElement.GetProperty("candidates")[0]
                .GetProperty("content").GetProperty("parts")[0]
                .GetProperty("text").GetString() ?? "{}";

            using var sonuc = JsonDocument.Parse(json);
            var k = sonuc.RootElement;
            DateTime? tarih = DateTime.TryParse(Oku(k, "tarih"), CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var t) ? t : null;

            return new AramaIstegi(Oku(k, "kalkis"), Oku(k, "varis"), tarih, Oku(k, "siralama"));
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new InvalidOperationException("Yapay zekanın cevabı anlaşılamadı, cümleyi farklı yazıp tekrar deneyin.");
        }
    }

    private static string? Oku(JsonElement kok, string alan)
    {
        if (!kok.TryGetProperty(alan, out var e) || e.ValueKind != JsonValueKind.String) return null;
        string? deger = e.GetString();
        return string.IsNullOrWhiteSpace(deger) || deger.Equals("null", StringComparison.OrdinalIgnoreCase) ? null : deger;
    }
    private static string? AnahtarOku()
    {
        // 1) Ortam değişkeni varsa onu kullan
        string? env = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        if (!string.IsNullOrWhiteSpace(env)) return env.Trim();

        // 2) Yoksa kullanıcı klasöründeki dosyaya bak (repo dışında, GitHub'a gitmez)
        string klasor = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BiletSatis");

        foreach (string ad in new[] { "gemini.key", "gemini.key.txt" })
        {
            string yol = Path.Combine(klasor, ad);
            if (File.Exists(yol))
            {
                string icerik = File.ReadAllText(yol).Trim();
                if (!string.IsNullOrWhiteSpace(icerik)) return icerik;
            }
        }
        return null;
    }
}