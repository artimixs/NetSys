using System.Threading;
using System.Threading.Tasks;

namespace Common.Transport;

public interface INetworkClient
{
    Task<string> SendAsync(string command, string payloadJson, string? token = null, CancellationToken ct = default);
}
