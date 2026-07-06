using AiDocumentProcessor.Api.Configuration;
using AiDocumentProcessor.Api.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// --- Configuration ---------------------------------------------------------
builder.Services.Configure<AiOptions>(builder.Configuration.GetSection(AiOptions.SectionName));

// --- Services --------------------------------------------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AI Document Processor API",
        Version = "v1",
        Description = "Upload an invoice, receipt, or PDF and get clean structured JSON " +
                      "(vendor, date, amounts, line items) extracted by an LLM. " +
                      "Built with .NET 8 + Claude / OpenAI."
    });
});

builder.Services.AddScoped<IDocumentTextExtractor, DocumentTextExtractor>();
builder.Services.AddScoped<IDocumentProcessingService, DocumentProcessingService>();

// Register the AI provider selected in configuration.
var provider = builder.Configuration
    .GetSection(AiOptions.SectionName)["Provider"] ?? "Claude";

if (provider.Equals("OpenAI", StringComparison.OrdinalIgnoreCase))
    builder.Services.AddHttpClient<IAiExtractor, OpenAiExtractor>();
else if (provider.Equals("Gemini", StringComparison.OrdinalIgnoreCase))
    builder.Services.AddHttpClient<IAiExtractor, GeminiExtractor>();
else
    builder.Services.AddHttpClient<IAiExtractor, ClaudeExtractor>();

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// --- Pipeline --------------------------------------------------------------
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "AI Document Processor v1");
    c.RoutePrefix = string.Empty; // Swagger UI at the root.
});

app.UseCors();
app.MapControllers();

app.Run();
