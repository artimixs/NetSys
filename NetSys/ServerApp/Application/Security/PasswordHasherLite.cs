using System.Security.Cryptography;
using System.Text;

namespace ServerApp.Application.Security;

public static class PasswordHasherLite
{
    public static (string hashHex, string saltHex) Hash(string password)
    {
        var salt = new byte[8];
        RandomNumberGenerator.Fill(salt);
        var hash = Sha256(salt, password);
        return (Convert.ToHexString(hash), Convert.ToHexString(salt));
    }

    public static bool Verify(string password, string hashHex, string saltHex)
    {
        var salt = Convert.FromHexString(saltHex);
        var expected = Convert.FromHexString(hashHex);
        var got = Sha256(salt, password);
        return CryptographicOperations.FixedTimeEquals(got, expected);
    }

    private static byte[] Sha256(byte[] salt, string password)
    {
        using var sha = SHA256.Create();
        var pwdBytes = Encoding.UTF8.GetBytes(password);
        var data = new byte[salt.Length + pwdBytes.Length];
        Buffer.BlockCopy(salt, 0, data, 0, salt.Length);
        Buffer.BlockCopy(pwdBytes, 0, data, salt.Length, pwdBytes.Length);
        return sha.ComputeHash(data);
    }
}
