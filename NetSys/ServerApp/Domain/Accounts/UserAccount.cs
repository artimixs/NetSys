using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ServerApp.Domain.Accounts;

public sealed class UserAccount
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("login")]
    public string Login { get; set; } = default!;

    [BsonElement("email")]
    public string? Email { get; set; }

    [BsonElement("pwdHash")]
    public string PasswordHashHex { get; set; } = default!;

    [BsonElement("pwdSalt")]
    public string PasswordSaltHex { get; set; } = default!;

    [BsonElement("created")]
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
