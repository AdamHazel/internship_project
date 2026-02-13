using System.Security.Cryptography;
using System.Text;

namespace cy_api.Api.Services.Helpers;

public static class UsernameUtil
{
    private const int MaxUsernameLength = 15;
    private const int HashLength = 4; // short but still useful

    public static string GenerateUsername(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be null or empty", nameof(email));

        var localPart = email.Split('@')[0]
            .ToLowerInvariant();

        // Leave room for "_" + hash
        var maxLocalPartLength = MaxUsernameLength - (HashLength + 1);

        if (maxLocalPartLength <= 0)
            throw new InvalidOperationException("Invalid username length configuration.");

        if (localPart.Length > maxLocalPartLength)
            localPart = localPart.Substring(0, maxLocalPartLength);

        return $"{localPart}_{HashEmail(email, HashLength)}";
    }

    private static string HashEmail(string email, int length)
    {
        var normalized = email.Trim().ToLowerInvariant();

        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(normalized));

        var hex = Convert.ToHexString(hashBytes).ToLowerInvariant();
        return hex.Substring(0, length);
    }
}