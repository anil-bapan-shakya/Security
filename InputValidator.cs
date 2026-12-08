using System.Net.Mail;
using System.Text.RegularExpressions;

public static class InputValidator
{
    private static readonly Regex UsernamePattern =
        new(@"^[A-Za-z0-9_]{3,32}$", RegexOptions.Compiled);

    public static bool IsValidUsername(string? value) =>
        value is not null && UsernamePattern.IsMatch(value);

    public static bool IsValidEmail(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 100)
            return false;

        try
        {
            var parsed = new MailAddress(value);
            return string.Equals(parsed.Address, value, StringComparison.OrdinalIgnoreCase);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
