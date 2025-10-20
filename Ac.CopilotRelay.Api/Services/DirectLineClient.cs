using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Ac.CopilotRelay.Api.Settings;
using Ac.CopilotRelay.Api.Transport;
using Microsoft.Extensions.Options;

namespace Ac.CopilotRelay.Api.Services;

public sealed class DirectLineClient : IDirectLineClient
{
    private readonly HttpClient _httpClient;
    private readonly DirectLineOptions _options;
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    public DirectLineClient(HttpClient httpClient, IOptions<DirectLineOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<DirectLineSendResult> SendMessageAsync(DirectLineSendRequest request, CancellationToken cancellationToken = default)
    {
        // 1) token generate
        var token = await GenerateTokenAsync(cancellationToken).ConfigureAwait(false);

        // 2) start conversation
        var conversation = await StartConversationAsync(token, cancellationToken).ConfigureAwait(false);

        // 3) post activity
        await PostActivityAsync(token, conversation.ConversationId, request, cancellationToken).ConfigureAwait(false);

        // 4) read activities (simple poll once or twice)
        var (reply, watermark) = await ReadOnceAsync(token, conversation.ConversationId, conversation.StreamUrl, cancellationToken).ConfigureAwait(false);

        return new DirectLineSendResult
        {
            ConversationId = conversation.ConversationId,
            Text = reply ?? string.Empty,
            Watermark = watermark
        };
    }

    private async Task<string> GenerateTokenAsync(CancellationToken ct)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, "/v3/directline/tokens/generate");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.Secret);
        req.Content = new StringContent("{}", Encoding.UTF8, "application/json");
        var res = await _httpClient.SendAsync(req, ct).ConfigureAwait(false);
        res.EnsureSuccessStatusCode();
        using var stream = await res.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
        var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct).ConfigureAwait(false);
        return doc.RootElement.GetProperty("token").GetString()!;
    }

    private sealed record StartConversationResponse(string ConversationId, string? StreamUrl);

    private async Task<StartConversationResponse> StartConversationAsync(string token, CancellationToken ct)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, "/v3/directline/conversations");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var res = await _httpClient.SendAsync(req, ct).ConfigureAwait(false);
        res.EnsureSuccessStatusCode();
        using var stream = await res.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
        var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct).ConfigureAwait(false);
        var convId = doc.RootElement.GetProperty("conversationId").GetString()!;
        var streamUrl = doc.RootElement.TryGetProperty("streamUrl", out var s) ? s.GetString() : null;
        return new StartConversationResponse(convId, streamUrl);
    }

    private async Task PostActivityAsync(string token, string conversationId, DirectLineSendRequest request, CancellationToken ct)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, $"/v3/directline/conversations/{conversationId}/activities");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var payload = new
        {
            type = "message",
            from = new { id = string.IsNullOrWhiteSpace(request.UserId) ? _options.UserIdPrefix + Guid.NewGuid().ToString("N") : request.UserId },
            text = request.Text,
            locale = string.IsNullOrWhiteSpace(request.Locale) ? "ko-KR" : request.Locale
        };
        var json = JsonSerializer.Serialize(payload, JsonOpts);
        req.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var res = await _httpClient.SendAsync(req, ct).ConfigureAwait(false);
        res.EnsureSuccessStatusCode();
    }

    private async Task<(string? reply, string? watermark)> ReadOnceAsync(string token, string conversationId, string? _streamUrl, CancellationToken ct)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, $"/v3/directline/conversations/{conversationId}/activities");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var res = await _httpClient.SendAsync(req, ct).ConfigureAwait(false);
        res.EnsureSuccessStatusCode();
        using var stream = await res.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct).ConfigureAwait(false);

        string? watermark = doc.RootElement.TryGetProperty("watermark", out var wm) ? wm.GetString() : null;
        if (!doc.RootElement.TryGetProperty("activities", out var acts) || acts.ValueKind != JsonValueKind.Array)
            return (null, watermark);

        // pick last bot message
        for (int i = acts.GetArrayLength() - 1; i >= 0; i--)
        {
            var a = acts[i];
            var fromRole = a.TryGetProperty("from", out var f) && f.TryGetProperty("id", out var _) ? "from" : null;
            if (a.TryGetProperty("type", out var t) && t.GetString() == "message")
            {
                if (a.TryGetProperty("text", out var textProp))
                {
                    return (textProp.GetString(), watermark);
                }
            }
        }
        return (null, watermark);
    }
}


