using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AiDocumentProcessor.Api.Configuration;
using AiDocumentProcessor.Api.Models;
using Microsoft.Extensions.Options;

namespace AiDocumentProcessor.Api.Services;

public class OpenAiExtractor : IAiExtractor
{
    private readonly HttpClient _http;
    private readonly OpenAiOptions _options;

    public string ProviderName => "OpenAI";

    public OpenAiExtractor(HttpClient http, IOptions<AiOptions> options)
    {
        _http = http;
        _options = options.Value.OpenAi;
    }

    public async Task<ExtractedDocument> ExtractFromTextAsync(string documentText, CancellationToken ct = default)
    {
        var payload = new
        {
            model = _options.Model,
            max_tokens = _options.MaxTokens,
            response_format = new { type = "json_object" },
            messages = new object[]
            {
                new { role = "system", content = ExtractionPrompt.System },
                new { role = "user", content = $"{ExtractionPrompt.UserInstruction}\n\n---\n{documentText}" }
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
            response_format = new { type = "json_object" },
            messages = new object[]
            {
                new { role = "system", content = ExtractionPrompt.System },
                new
                {
                    role = "user",
                    content = new object[]
                    {
                        new { type = "text", text = ExtractionPrompt.UserInstruction },
                        new
                        {
                            type = "image_url",
                            image_url = new { url = $"data:{mediaType};base64,{base64}" }
                        }
                    }
                }
            }
        };

        return await SendAsync(payload, ct);
    }

    private async Task<ExtractedDocument> SendAsync(object payload, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, _options.BaseUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);
        request.Content = new StringContent(
            JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        using var response = await _http.SendAsync(request, ct);
        var body = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"OpenAI API error ({(int)response.StatusCode}): {body}");

        using var doc = JsonDocument.Parse(body);
        var text = doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? string.Empty;

        return JsonExtractionHelper.Parse(text);
    }
}
