public sealed record UserAccount(
    int UserId,
    string Username,
    string Email,
    string PasswordHash,
    string Role);

public sealed class AuthenticatedUser
{
    internal AuthenticatedUser(int userId, string username, string role)
    {
        UserId = userId;
        Username = username;
        Role = role;
    }

    public int UserId { get; }
    public string Username { get; }
    public string Role { get; }
}

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string User = "User";
}

public interface IUserStore
{
    Task<UserAccount?> FindByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default);
}
