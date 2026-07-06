using System.Text;
using UglyToad.PdfPig;

namespace AiDocumentProcessor.Api.Services;

public interface IDocumentTextExtractor
{
    /// <summary>
    /// Extracts plain text from a supported document stream.
    /// PDFs are parsed page-by-page; text files are read directly.
    /// Returns null for image files (handled via vision instead).
    /// </summary>
    Task<string?> ExtractTextAsync(Stream fileStream, string fileName);

    bool IsImage(string fileName);
}

public class DocumentTextExtractor : IDocumentTextExtractor
{
    private static readonly string[] ImageExtensions = { ".png", ".jpg", ".jpeg", ".webp", ".gif" };

    public bool IsImage(string fileName) =>
        ImageExtensions.Contains(Path.GetExtension(fileName).ToLowerInvariant());

    public async Task<string?> ExtractTextAsync(Stream fileStream, string fileName)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();

        if (ext == ".pdf")
            return ExtractFromPdf(fileStream);

        if (ext is ".txt" or ".csv")
        {
            using var reader = new StreamReader(fileStream);
            return await reader.ReadToEndAsync();
        }

        // Images return null — the caller routes them to the vision path.
        if (IsImage(fileName))
            return null;

        throw new NotSupportedException($"Unsupported file type: {ext}");
    }

    private static string ExtractFromPdf(Stream stream)
    {
        // PdfPig needs a seekable stream.
        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        ms.Position = 0;

        var sb = new StringBuilder();
        using var document = PdfDocument.Open(ms);
        foreach (var page in document.GetPages())
        {
            sb.AppendLine(page.Text);
        }
        return sb.ToString();
    }
}
