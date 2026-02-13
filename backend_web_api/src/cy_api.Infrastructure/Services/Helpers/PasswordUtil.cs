namespace cy_api.Infrastructure.Services.Helpers;

using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

public static class PasswordUtil
{
    // Characters grouped by type
    private const string Uppercase = "ABCDEFGHJKLMNPQRSTUVWXYZ";
    private const string Lowercase = "abcdefghijkmnopqrstuvwxyz";
    private const string Digits = "23456789";
    private const string Special = "!@#$%^&*()-_=+[]{}<>?";

    /// <summary>
    /// Generates a strong random password suitable for Auth0 database connections.
    /// </summary>
    /// <param name="length">Total password length (minimum 12 recommended)</param>
    public static string GenerateStrongPassword(int length = 16)
    {
        if (length < 12)
            throw new ArgumentException("Password length must be at least 12 characters.", nameof(length));

        // Ensure required character categories
        var requiredChars = new[]
        {
            GetRandomChar(Uppercase),
            GetRandomChar(Lowercase),
            GetRandomChar(Digits),
            GetRandomChar(Special)
        };

        var allChars = Uppercase + Lowercase + Digits + Special;
        var remainingLength = length - requiredChars.Length;

        var passwordChars = new char[length];

        // Fill remaining characters
        for (int i = 0; i < remainingLength; i++)
        {
            passwordChars[i] = GetRandomChar(allChars);
        }

        // Add required characters
        for (int i = 0; i < requiredChars.Length; i++)
        {
            passwordChars[remainingLength + i] = requiredChars[i];
        }

        // Shuffle to avoid predictable placement
        Shuffle(passwordChars);

        return new string(passwordChars);
    }

    private static char GetRandomChar(string chars)
    {
        var index = RandomNumberGenerator.GetInt32(chars.Length);
        return chars[index];
    }

    private static void Shuffle(char[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = RandomNumberGenerator.GetInt32(i + 1);
            (array[i], array[j]) = (array[j], array[i]);
        }
    }
}
