using System.Text;
using BCryptHasher = BCrypt.Net.BCrypt;

public static class PasswordCredentials
{
    private const int WorkFactor = 12;
    private const int MinimumPasswordLength = 12;
    private const int MaximumPasswordBytes = 72;
    private static readonly string DummyHash = BCryptHasher.HashPassword(
        "SafeVault dummy credential used only for timing equalization");

    public static string Hash(string password)
    {
        ArgumentNullException.ThrowIfNull(password);

        if (password.Length < MinimumPasswordLength ||
            Encoding.UTF8.GetByteCount(password) > MaximumPasswordBytes)
        {
            throw new ArgumentException(
                "Passwords must be at least 12 characters and no more than 72 UTF-8 bytes.",
                nameof(password));
        }

        return BCryptHasher.HashPassword(password, workFactor: WorkFactor);
    }

    internal static bool Verify(string password, string passwordHash) =>
        BCryptHasher.Verify(password, passwordHash);

    internal static void VerifyUnknownUser(string password) =>
        BCryptHasher.Verify(password, DummyHash);
}
