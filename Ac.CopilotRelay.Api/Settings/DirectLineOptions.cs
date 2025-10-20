namespace Ac.CopilotRelay.Api.Settings;

public sealed class DirectLineOptions
{
    public string? Endpoint { get; set; }
    public string? Secret { get; set; }
    public string UserIdPrefix { get; set; } = "svc-";
}


