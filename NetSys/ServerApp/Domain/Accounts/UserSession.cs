using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ServerApp.Domain.Accounts;

public sealed class UserSession
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("userId")]
    public ObjectId UserId { get; set; }

    [BsonElement("token")]
    public string Token { get; set; } = default!;

    [BsonElement("exp")]
    public DateTime ExpiresAtUtc { get; set; }

    [BsonElement("revoked")]
    public bool Revoked { get; set; }
}
