using AiDocumentProcessor.Api.Models;

namespace AiDocumentProcessor.Api.Services;

public interface IAiExtractor
{
    string ProviderName { get; }

    /// <summary>Extract structured data from already-extracted document text.</summary>
    Task<ExtractedDocument> ExtractFromTextAsync(string documentText, CancellationToken ct = default);

    /// <summary>Extract structured data directly from an image using the model's vision capability.</summary>
    Task<ExtractedDocument> ExtractFromImageAsync(byte[] imageBytes, string mediaType, CancellationToken ct = default);
}

public static class ExtractionPrompt
{
    /// <summary>
    /// Shared system instruction. Kept strict so the model returns only JSON,
    /// which we can parse deterministically regardless of provider.
    /// </summary>
    public const string System =
        "You are a precise document data extraction engine. " +
        "Extract structured data from the invoice, receipt, or financial document provided. " +
        "Respond with ONLY a raw JSON object — no markdown, no code fences, no commentary. " +
        "Use this exact schema:\n" +
        "{\n" +
        "  \"documentType\": string,\n" +
        "  \"vendor\": string,\n" +
        "  \"invoiceNumber\": string|null,\n" +
        "  \"date\": string|null (ISO yyyy-MM-dd),\n" +
        "  \"dueDate\": string|null (ISO yyyy-MM-dd),\n" +
        "  \"currency\": string|null (ISO 4217 code),\n" +
        "  \"subtotal\": number|null,\n" +
        "  \"tax\": number|null,\n" +
        "  \"total\": number|null,\n" +
        "  \"lineItems\": [ { \"description\": string, \"quantity\": number|null, \"unitPrice\": number|null, \"amount\": number|null } ]\n" +
        "}\n" +
        "If a field is not present in the document, use null. Never invent values. " +
        "Numbers must be plain numeric values without currency symbols or thousands separators.";

    public const string UserInstruction =
        "Extract the structured data from the following document text and return only the JSON object.";
}
