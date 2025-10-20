using Ac.CopilotRelay.Api.Transport;

namespace Ac.CopilotRelay.Api.Services;

public interface IDirectLineClient
{
    Task<DirectLineSendResult> SendMessageAsync(DirectLineSendRequest request, CancellationToken cancellationToken = default);
}


