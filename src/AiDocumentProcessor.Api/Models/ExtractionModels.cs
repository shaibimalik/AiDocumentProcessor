using System.Text.Json.Serialization;

namespace AiDocumentProcessor.Api.Models;

/// <summary>
/// Structured data extracted from a document by the AI model.
/// </summary>
public class ExtractedDocument
{
    /// <summary>Type of document detected (e.g. "invoice", "receipt").</summary>
    [JsonPropertyName("documentType")]
    public string? DocumentType { get; set; }

    /// <summary>Name of the vendor / merchant / supplier.</summary>
    [JsonPropertyName("vendor")]
    public string? Vendor { get; set; }

    /// <summary>Invoice or receipt number if present.</summary>
    [JsonPropertyName("invoiceNumber")]
    public string? InvoiceNumber { get; set; }

    /// <summary>Document date in ISO 8601 (yyyy-MM-dd) when possible.</summary>
    [JsonPropertyName("date")]
    public string? Date { get; set; }

    /// <summary>Due date in ISO 8601 (yyyy-MM-dd) when present.</summary>
    [JsonPropertyName("dueDate")]
    public string? DueDate { get; set; }

    /// <summary>Currency code (e.g. "USD", "PKR", "EUR").</summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>Subtotal before tax.</summary>
    [JsonPropertyName("subtotal")]
    public decimal? Subtotal { get; set; }

    /// <summary>Total tax amount.</summary>
    [JsonPropertyName("tax")]
    public decimal? Tax { get; set; }

    /// <summary>Grand total amount.</summary>
    [JsonPropertyName("total")]
    public decimal? Total { get; set; }

    /// <summary>Individual line items on the document.</summary>
    [JsonPropertyName("lineItems")]
    public List<LineItem> LineItems { get; set; } = new();
}

/// <summary>
/// A single line item on an invoice or receipt.
/// </summary>
public class LineItem
{
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("quantity")]
    public decimal? Quantity { get; set; }

    [JsonPropertyName("unitPrice")]
    public decimal? UnitPrice { get; set; }

    [JsonPropertyName("amount")]
    public decimal? Amount { get; set; }
}

/// <summary>
/// Full API response wrapping the extracted data plus processing metadata.
/// </summary>
public class ProcessDocumentResponse
{
    public bool Success { get; set; }
    public string? FileName { get; set; }
    public string? Provider { get; set; }
    public long ProcessingTimeMs { get; set; }
    public ExtractedDocument? Data { get; set; }
    public string? Error { get; set; }
}
