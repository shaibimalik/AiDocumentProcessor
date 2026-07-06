using System.Text;
using System.Text.Json;
using AiDocumentProcessor.Api.Configuration;
using AiDocumentProcessor.Api.Models;
using Microsoft.Extensions.Options;

namespace AiDocumentProcessor.Api.Services;

/// <summary>
/// Extractor that talks to Google Gemini's native generateContent API.
/// Gemini is NOT fully OpenAI-compatible for JSON mode / images, so it needs
/// its own request shape rather than reusing OpenAiExtractor.
/// </summary>
public class GeminiExtractor : IAiExtractor
{
    private readonly HttpClient _http;
    private readonly GeminiOptions _options;

    public string ProviderName => "Gemini";

    public GeminiExtractor(HttpClient http, IOptions<AiOptions> options)
    {
        _http = http;
        _options = options.Value.Gemini;
    }

    public async Task<ExtractedDocument> ExtractFromTextAsync(string documentText, CancellationToken ct = default)
    {
        var payload = new
        {
            system_instruction = new
            {
                parts = new[] { new { text = ExtractionPrompt.System } }
            },
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new object[]
                    {
                        new { text = $"{ExtractionPrompt.UserInstruction}\n\n---\n{documentText}" }
                    }
                }
            },
            generationConfig = new
            {
                maxOutputTokens = _options.MaxTokens,
                // Ask Gemini to return raw JSON.
                responseMimeType = "application/json"
            }
        };

        return await SendAsync(payload, ct);
    }

    public async Task<ExtractedDocument> ExtractFromImageAsync(byte[] imageBytes, string mediaType, CancellationToken ct = default)
    {
        var base64 = Convert.ToBase64String(imageBytes);
        var payload = new
        {
            system_instruction = new
            {
                parts = new[] { new { text = ExtractionPrompt.System } }
            },
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new object[]
                    {
                        new { text = ExtractionPrompt.UserInstruction },
                        new { inline_data = new { mime_type = mediaType, data = base64 } }
                    }
                }
            },
            generationConfig = new
            {
                maxOutputTokens = _options.MaxTokens,
                responseMimeType = "application/json"
            }
        };

        return await SendAsync(payload, ct);
    }

    private async Task<ExtractedDocument> SendAsync(object payload, CancellationToken ct)
    {
        // Gemini takes the key as a query parameter (or x-goog-api-key header).
        var url = $"{_options.BaseUrl.TrimEnd('/')}/{_options.Model}:generateContent";

        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.Add("x-goog-api-key", _options.ApiKey);
        request.Content = new StringContent(
            JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        using var response = await _http.SendAsync(request, ct);
        var body = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"Gemini API error ({(int)response.StatusCode}): {body}");

        using var doc = JsonDocument.Parse(body);
        var text = doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString() ?? string.Empty;

        return JsonExtractionHelper.Parse(text);
    }
}
