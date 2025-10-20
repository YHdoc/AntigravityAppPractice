namespace Ac.CopilotRelay.Api.Transport;

public sealed class ChatRequest
{
    public string? Text { get; set; }
    public string? UserId { get; set; }
    public string? Locale { get; set; }
}

public sealed class ChatResponse
{
    public string ConversationId { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string? Watermark { get; set; }
}

public sealed class DirectLineSendRequest
{
    public required string Text { get; set; }
    public string? UserId { get; set; }
    public string? Locale { get; set; }
}

public sealed class DirectLineSendResult
{
    public required string ConversationId { get; set; }
    public required string Text { get; set; }
    public string? Watermark { get; set; }
}


