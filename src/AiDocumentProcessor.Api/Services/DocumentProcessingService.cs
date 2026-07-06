using System.Diagnostics;
using AiDocumentProcessor.Api.Models;

namespace AiDocumentProcessor.Api.Services;

public interface IDocumentProcessingService
{
    Task<ProcessDocumentResponse> ProcessAsync(Stream fileStream, string fileName, CancellationToken ct = default);
}

public class DocumentProcessingService : IDocumentProcessingService
{
    private readonly IDocumentTextExtractor _textExtractor;
    private readonly IAiExtractor _aiExtractor;
    private readonly ILogger<DocumentProcessingService> _logger;

    public DocumentProcessingService(
        IDocumentTextExtractor textExtractor,
        IAiExtractor aiExtractor,
        ILogger<DocumentProcessingService> logger)
    {
        _textExtractor = textExtractor;
        _aiExtractor = aiExtractor;
        _logger = logger;
    }

    public async Task<ProcessDocumentResponse> ProcessAsync(Stream fileStream, string fileName, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        var response = new ProcessDocumentResponse
        {
            FileName = fileName,
            Provider = _aiExtractor.ProviderName
        };

        try
        {
            ExtractedDocument data;

            if (_textExtractor.IsImage(fileName))
            {
                _logger.LogInformation("Processing image {File} via vision path", fileName);
                using var ms = new MemoryStream();
                await fileStream.CopyToAsync(ms, ct);
                var mediaType = GetMediaType(fileName);
                data = await _aiExtractor.ExtractFromImageAsync(ms.ToArray(), mediaType, ct);
            }
            else
            {
                var text = await _textExtractor.ExtractTextAsync(fileStream, fileName);
                if (string.IsNullOrWhiteSpace(text))
                    throw new InvalidOperationException("No text could be extracted from the document.");

                _logger.LogInformation("Extracted {Chars} chars from {File}", text.Length, fileName);
                data = await _aiExtractor.ExtractFromTextAsync(text, ct);
            }

            response.Success = true;
            response.Data = data;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process {File}", fileName);
            response.Success = false;
            response.Error = ex.Message;
        }
        finally
        {
            sw.Stop();
            response.ProcessingTimeMs = sw.ElapsedMilliseconds;
        }

        return response;
    }

    private static string GetMediaType(string fileName) =>
        Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".webp" => "image/webp",
            ".gif" => "image/gif",
            _ => "image/jpeg"
        };
}
