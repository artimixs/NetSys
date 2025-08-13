using MongoDB.Driver;
using MongoDB.Bson;
using ServerApp.Domain.Accounts;
using ServerApp.Application.Security;

namespace ServerApp.Application.Auth;

public sealed class AuthServiceLite
{
    private readonly IMongoCollection<UserAccount> _users;
    private readonly IMongoCollection<UserSession> _sessions;

    public AuthServiceLite(IMongoDatabase db)
    {
        _users = db.GetCollection<UserAccount>("users");
        _sessions = db.GetCollection<UserSession>("sessions");
    }

    public async Task<(bool ok, string? error)> RegisterAsync(string login, string password, string? email, CancellationToken ct)
    {
        login = login.Trim();
        if (login.Length < 3 || password.Length < 6)
            return (false, "Логин ≥3, пароль ≥6");

        var exists = await _users.Find(x => x.Login == login).AnyAsync(ct);
        if (exists) return (false, "Логин занят");

        var (hash, salt) = PasswordHasherLite.Hash(password);
        var acc = new UserAccount { Login = login, Email = email, PasswordHashHex = hash, PasswordSaltHex = salt };
        await _users.InsertOneAsync(acc, cancellationToken: ct);
        return (true, null);
    }

    public async Task<(bool ok, string? error, string? token, DateTime? expires)> LoginAsync(string login, string password, CancellationToken ct)
    {
        var acc = await _users.Find(x => x.Login == login).FirstOrDefaultAsync(ct);
        if (acc == null) return (false, "Нет такого пользователя", null, null);

        if (!PasswordHasherLite.Verify(password, acc.PasswordHashHex, acc.PasswordSaltHex))
            return (false, "Неверный пароль", null, null);

        var token = Guid.NewGuid().ToString("N");
        var sess = new UserSession
        {
            UserId = acc.Id,
            Token = token,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
            Revoked = false
        };
        await _sessions.InsertOneAsync(sess, cancellationToken: ct);
        return (true, null, token, sess.ExpiresAtUtc);
    }
}
