// Fragment to integrate into your command router on the server.
// using Common.Transport;
// private readonly AuthServiceLite _auth;

case Commands.REGISTER:
{
    var req = JsonSerializer.Deserialize<RegisterRequest>(payloadJson);
    var (ok, err) = await _auth.RegisterAsync(req!.Login, req.Password, req.Email, ct);
    await SendJsonAsync(stream, new RegisterResponse(ok, err), ct);
    break;
}
case Commands.LOGIN:
{
    var req = JsonSerializer.Deserialize<LoginRequest>(payloadJson);
    var (ok, err, token, exp) = await _auth.LoginAsync(req!.Login, req.Password, ct);
    await SendJsonAsync(stream, new LoginResponse(ok, err, token, exp), ct);
    break;
}
