namespace Common.Transport;

public sealed class Envelope
{
    public string Command { get; init; } = default!;
    public string PayloadJson { get; init; } = default!;
    public string? Token { get; init; }
}
