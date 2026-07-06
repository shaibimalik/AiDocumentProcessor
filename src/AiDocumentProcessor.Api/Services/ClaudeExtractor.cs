using System.Text;
using System.Text.Json;
using AiDocumentProcessor.Api.Configuration;
using AiDocumentProcessor.Api.Models;
using Microsoft.Extensions.Options;

namespace AiDocumentProcessor.Api.Services;

public class ClaudeExtractor : IAiExtractor
{
    private readonly HttpClient _http;
    private readonly ClaudeOptions _options;

    public string ProviderName => "Claude";

    public ClaudeExtractor(HttpClient http, IOptions<AiOptions> options)
    {
        _http = http;
        _options = options.Value.Claude;
    }

    public async Task<ExtractedDocument> ExtractFromTextAsync(string documentText, CancellationToken ct = default)
    {
        var payload = new
        {
            model = _options.Model,
            max_tokens = _options.MaxTokens,
            system = ExtractionPrompt.System,
            messages = new object[]
            {
                new
                {
                    role = "user",
                    content = $"{ExtractionPrompt.UserInstruction}\n\n---\n{documentText}"
                }
            }
        };

        return await SendAsync(payload, ct);
    }

    public async Task<ExtractedDocument> ExtractFromImageAsync(byte[] imageBytes, string mediaType, CancellationToken ct = default)
    {
        var base64 = Convert.ToBase64String(imageBytes);
        var payload = new
        {
            model = _options.Model,
            max_tokens = _options.MaxTokens,
            system = ExtractionPrompt.System,
            messages = new object[]
            {
                new
                {
                    role = "user",
                    content = new object[]
                    {
                        new
                        {
                            type = "image",
                            source = new { type = "base64", media_type = mediaType, data = base64 }
                        },
                        new { type = "text", text = ExtractionPrompt.UserInstruction }
                    }
                }
            }
        };

        return await SendAsync(payload, ct);
    }

    private async Task<ExtractedDocument> SendAsync(object payload, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, _options.BaseUrl);
        request.Headers.Add("x-api-key", _options.ApiKey);
        request.Headers.Add("anthropic-version", "2023-06-01");
        request.Content = new StringContent(
            JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        using var response = await _http.SendAsync(request, ct);
        var body = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"Claude API error ({(int)response.StatusCode}): {body}");

        using var doc = JsonDocument.Parse(body);
        var text = doc.RootElement
            .GetProperty("content")[0]
            .GetProperty("text")
            .GetString() ?? string.Empty;

        return JsonExtractionHelper.Parse(text);
    }
}
