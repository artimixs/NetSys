using MongoDB.Driver;
using ServerApp.Domain.Accounts;

namespace ServerApp.Infrastructure.Mongo;

public static class MongoIndexes
{
    public static async Task EnsureAsync(IMongoDatabase db, CancellationToken ct)
    {
        var users = db.GetCollection<UserAccount>("users");
        var sessions = db.GetCollection<UserSession>("sessions");

        var loginIndex = Builders<UserAccount>.IndexKeys.Ascending(x => x.Login);
        await users.Indexes.CreateOneAsync(
            new CreateIndexModel<UserAccount>(loginIndex, new CreateIndexOptions { Unique = true }), ct);

        var ttlIndex = Builders<UserSession>.IndexKeys.Ascending(x => x.ExpiresAtUtc);
        await sessions.Indexes.CreateOneAsync(
            new CreateIndexModel<UserSession>(ttlIndex, new CreateIndexOptions { ExpireAfter = TimeSpan.Zero }), ct);
    }
}
