using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace LudwigJobHub.Services;

public sealed class OpenAiService(IHttpClientFactory factory, ILogger<OpenAiService> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    public bool IsConfigured => !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("OPENAI_API_KEY"));

    public async Task<string> GenerateTextAsync(string instruction, string input, CancellationToken ct)
    {
        var key = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        if (string.IsNullOrWhiteSpace(key)) throw new InvalidOperationException("OPENAI_API_KEY saknas. Kontrollera .env.local.");

        var model = Environment.GetEnvironmentVariable("OPENAI_MODEL") ?? "gpt-6.3-astra";
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/responses");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
        request.Content = new StringContent(JsonSerializer.Serialize(new
        {
            model,
            instructions = instruction,
            input,
            store = false
        }, JsonOptions), Encoding.UTF8, "application/json");

        using var response = await factory.CreateClient("openai").SendAsync(request, ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
        {
            logger.LogWarning("OpenAI Responses API returned {StatusCode}", (int)response.StatusCode);
            throw new InvalidOperationException($"OpenAI API-fel ({(int)response.StatusCode}). Kontrollera API-nyckel, modellåtkomst och projektets API-billing.");
        }

        using var document = JsonDocument.Parse(body);
        if (document.RootElement.TryGetProperty("output_text", out var outputText)) return outputText.GetString() ?? "";
        var pieces = new List<string>();
        if (document.RootElement.TryGetProperty("output", out var output))
            foreach (var item in output.EnumerateArray())
                if (item.TryGetProperty("content", out var content))
                    foreach (var part in content.EnumerateArray())
                        if (part.TryGetProperty("text", out var text)) pieces.Add(text.GetString() ?? "");
        return string.Join("\n", pieces);
    }

    public async Task<string> ExtractPdfTextAsync(string fileName, byte[] bytes, CancellationToken ct)
    {
        var key = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        if (string.IsNullOrWhiteSpace(key)) throw new InvalidOperationException("PDF-extraktion kräver att OpenAI API är konfigurerat.");
        var model = Environment.GetEnvironmentVariable("OPENAI_MODEL") ?? "gpt-6.3-astra";
        var data = Convert.ToBase64String(bytes);
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/responses");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
        request.Content = new StringContent(JsonSerializer.Serialize(new
        {
            model,
            store = false,
            input = new object[] { new { role = "user", content = new object[] {
                new { type = "input_text", text = "Extract the complete readable job advertisement text from this PDF. Return only the text, preserve facts and do not infer missing details." },
                new { type = "input_file", filename = fileName, file_data = $"data:application/pdf;base64,{data}" }
            } } }
        }, JsonOptions), Encoding.UTF8, "application/json");
        using var response = await factory.CreateClient("openai").SendAsync(request, ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException($"PDF kunde inte läsas av OpenAI API ({(int)response.StatusCode}).");
        using var document = JsonDocument.Parse(body);
        return document.RootElement.TryGetProperty("output_text", out var outputText) ? outputText.GetString() ?? "" : "";
    }
}
