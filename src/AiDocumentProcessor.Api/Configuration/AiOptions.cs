namespace AiDocumentProcessor.Api.Configuration;

/// <summary>
/// Binds the "Ai" section of appsettings.json / environment variables.
/// </summary>
public class AiOptions
{
    public const string SectionName = "Ai";

    /// <summary>Active provider: "Claude", "OpenAI", or "Gemini".</summary>
    public string Provider { get; set; } = "Claude";

    public ClaudeOptions Claude { get; set; } = new();
    public OpenAiOptions OpenAi { get; set; } = new();
    public GeminiOptions Gemini { get; set; } = new();
}

public class GeminiOptions
{
    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "gemini-2.5-flash";
    public string BaseUrl { get; set; } = "https://generativelanguage.googleapis.com/v1beta/models";
    public int MaxTokens { get; set; } = 2000;
}

public class ClaudeOptions
{
    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "claude-sonnet-4-6";
    public string BaseUrl { get; set; } = "https://api.anthropic.com/v1/messages";
    public int MaxTokens { get; set; } = 2000;
}

public class OpenAiOptions
{
    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "gpt-4o";
    public string BaseUrl { get; set; } = "https://api.openai.com/v1/chat/completions";
    public int MaxTokens { get; set; } = 2000;
}
