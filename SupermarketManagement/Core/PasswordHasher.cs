using System.Security.Cryptography;

namespace SupermarketManagement.Core;

/// <summary>Stocke un dérivé PBKDF2 du mot de passe plutôt que le mot de passe en clair.</summary>
public static class PasswordHasher
{
    private const int Iterations = 100_000;
    private const int HashSize = 32;

    public static (string Salt, string Hash) HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations,
            HashAlgorithmName.SHA256, HashSize);
        return (Convert.ToBase64String(salt), Convert.ToBase64String(hash));
    }

    public static bool VerifyPassword(string password, string saltBase64, string hashBase64)
    {
        byte[] salt = Convert.FromBase64String(saltBase64);
        byte[] expected = Convert.FromBase64String(hashBase64);
        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations,
            HashAlgorithmName.SHA256, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
