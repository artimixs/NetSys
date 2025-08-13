using System.Text.Json;
using Common.Transport;

namespace ClientAppPC.Auth;

public sealed class AuthApi
{
    private readonly INetworkClient _net;
    public AuthApi(INetworkClient net) => _net = net;

    public async Task<RegisterResponse?> RegisterAsync(string login, string password, string? email = null, CancellationToken ct = default)
    {
        var req = new RegisterRequest(login, password, email);
        var respJson = await _net.SendAsync(Commands.REGISTER, JsonSerializer.Serialize(req), null, ct);
        return JsonSerializer.Deserialize<RegisterResponse>(respJson);
    }

    public async Task<LoginResponse?> LoginAsync(string login, string password, CancellationToken ct = default)
    {
        var req = new LoginRequest(login, password);
        var respJson = await _net.SendAsync(Commands.LOGIN, JsonSerializer.Serialize(req), null, ct);
        return JsonSerializer.Deserialize<LoginResponse>(respJson);
    }
}
