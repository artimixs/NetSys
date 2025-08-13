namespace Common.Transport;

public record RegisterRequest(string Login, string Password, string? Email);
public record RegisterResponse(bool Ok, string? Error);

public record LoginRequest(string Login, string Password);
public record LoginResponse(bool Ok, string? Error, string? Token, DateTime? ExpiresAtUtc);
