using System.Text.Json;
using Common.Transport;

namespace ClientAppPC.Net;

public sealed class TcpNetworkClient : INetworkClient
{
    public async Task<string> SendAsync(string command, string payloadJson, string? token = null, CancellationToken ct = default)
    {
        // If token is provided, add it into the payload (flat, no envelope).
        if (!string.IsNullOrEmpty(token))
        {
            var dict = JsonSerializer.Deserialize<Dictionary<string, object?>>(payloadJson) ?? new();
            dict["Token"] = token;
            payloadJson = JsonSerializer.Serialize(dict);
        }
        // Wrap your existing NetworkService here.
        return await NetworkService.SendAsync(command, payloadJson);
    }
}
