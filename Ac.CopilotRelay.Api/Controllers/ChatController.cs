using Ac.CopilotRelay.Api.Services;
using Ac.CopilotRelay.Api.Transport;
using Microsoft.AspNetCore.Mvc;

namespace Ac.CopilotRelay.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ChatController : ControllerBase
{
    private readonly IDirectLineClient _client;
    private readonly ILogger<ChatController> _logger;

    public ChatController(IDirectLineClient client, ILogger<ChatController> logger)
    {
        _client = client;
        _logger = logger;
    }

    [HttpPost("messages")]
    public async Task<ActionResult<ChatResponse>> PostMessage([FromBody] ChatRequest req, CancellationToken ct)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.Text))
        {
            return BadRequest("text is required");
        }
        if (req.Text.Length > 4000)
        {
            return BadRequest("text too long");
        }

        var result = await _client.SendMessageAsync(new DirectLineSendRequest
        {
            Text = req.Text!,
            UserId = req.UserId,
            Locale = req.Locale
        }, ct);

        _logger.LogInformation("Conversation {ConversationId} responded {Length} chars", result.ConversationId, result.Text?.Length ?? 0);

        return Ok(new ChatResponse
        {
            ConversationId = result.ConversationId,
            Text = result.Text,
            Watermark = result.Watermark
        });
    }
}


