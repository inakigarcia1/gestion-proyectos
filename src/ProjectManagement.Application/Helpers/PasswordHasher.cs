namespace ProjectManagement.Application.Helpers;

public static class PasswordHasher
{
    public static string Hash(string plainText)
    {
        return BCrypt.Net.BCrypt.HashPassword(plainText);
    }

    public static bool Verify(string plainText, string hashedPassword)
    {
        return BCrypt.Net.BCrypt.Verify(plainText, hashedPassword);
    }
}
