using System.Text.Json;
using AiDocumentProcessor.Api.Models;

namespace AiDocumentProcessor.Api.Services;

public static class JsonExtractionHelper
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
    };

    /// <summary>
    /// Models occasionally wrap JSON in ```json fences or add stray text.
    /// This strips fences and isolates the outermost JSON object before parsing.
    /// </summary>
    public static ExtractedDocument Parse(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            throw new InvalidOperationException("AI returned an empty response.");

        var cleaned = raw.Trim();

        // Remove markdown code fences if present.
        if (cleaned.StartsWith("```"))
        {
            var firstNewline = cleaned.IndexOf('\n');
            if (firstNewline >= 0) cleaned = cleaned[(firstNewline + 1)..];
            if (cleaned.EndsWith("```")) cleaned = cleaned[..^3];
            cleaned = cleaned.Trim();
        }

        // Isolate the outermost JSON object.
        var start = cleaned.IndexOf('{');
        var end = cleaned.LastIndexOf('}');
        if (start >= 0 && end > start)
            cleaned = cleaned[start..(end + 1)];

        var result = JsonSerializer.Deserialize<ExtractedDocument>(cleaned, Options);
        return result ?? throw new InvalidOperationException("Failed to deserialize AI response into ExtractedDocument.");
    }
}
