using AiDocumentProcessor.Api.Models;
using AiDocumentProcessor.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AiDocumentProcessor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentProcessingService _processor;

    // 10 MB upload ceiling — adjust to taste.
    private const long MaxFileSizeBytes = 10 * 1024 * 1024;

    private static readonly string[] AllowedExtensions =
        { ".pdf", ".png", ".jpg", ".jpeg", ".webp", ".gif", ".txt", ".csv" };

    public DocumentsController(IDocumentProcessingService processor)
    {
        _processor = processor;
    }

    /// <summary>
    /// Upload an invoice, receipt, or PDF and receive structured JSON extracted by AI.
    /// </summary>
    /// <param name="file">The document file (pdf, image, txt, or csv).</param>
    [HttpPost("process")]
    [RequestSizeLimit(MaxFileSizeBytes)]
    [ProducesResponseType(typeof(ProcessDocumentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProcessDocumentResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Process(IFormFile file, CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new ProcessDocumentResponse { Success = false, Error = "No file was uploaded." });

        if (file.Length > MaxFileSizeBytes)
            return BadRequest(new ProcessDocumentResponse { Success = false, Error = "File exceeds the 10 MB limit." });

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            return BadRequest(new ProcessDocumentResponse
            {
                Success = false,
                Error = $"Unsupported file type '{ext}'. Allowed: {string.Join(", ", AllowedExtensions)}"
            });

        await using var stream = file.OpenReadStream();
        var result = await _processor.ProcessAsync(stream, file.FileName, ct);

        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>Simple liveness probe.</summary>
    [HttpGet("/health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Health() => Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
}
