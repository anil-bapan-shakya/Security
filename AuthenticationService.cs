using System.Text;

public sealed class AuthenticationService
{
    private readonly IUserStore _userStore;

    public AuthenticationService(IUserStore userStore) =>
        _userStore = userStore ?? throw new ArgumentNullException(nameof(userStore));

    public async Task<AuthenticatedUser?> AuthenticateAsync(
        string? username,
        string? password,
        CancellationToken cancellationToken = default)
    {
        if (username is null ||
            !InputValidator.IsValidUsername(username) ||
            string.IsNullOrEmpty(password) ||
            Encoding.UTF8.GetByteCount(password) > 72)
        {
            return null;
        }

        var account = await _userStore.FindByUsernameAsync(username, cancellationToken);
        if (account is null)
        {
            PasswordCredentials.VerifyUnknownUser(password);
            return null;
        }

        if (!PasswordCredentials.Verify(password, account.PasswordHash))
            return null;

        return new AuthenticatedUser(account.UserId, account.Username, account.Role);
    }
}
