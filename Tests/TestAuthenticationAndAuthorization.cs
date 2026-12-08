using NUnit.Framework;

[TestFixture]
public class TestAuthenticationAndAuthorization
{
    private const string ValidPassword = "correct horse battery staple";

    [Test]
    public async Task AuthenticateAsyncReturnsUserForValidCredentials()
    {
        var service = CreateService(UserRoles.Admin);

        var user = await service.AuthenticateAsync("safe_user", ValidPassword);

        Assert.That(user, Is.Not.Null);
        Assert.That(user!.Role, Is.EqualTo(UserRoles.Admin));
        Assert.That(SafeVaultAuthorization.CanViewAdminDashboard(user), Is.True);
    }

    [Test]
    public async Task AuthenticateAsyncRejectsIncorrectPassword()
    {
        var service = CreateService(UserRoles.User);

        var user = await service.AuthenticateAsync("safe_user", "incorrect password");

        Assert.That(user, Is.Null);
    }

    [Test]
    public async Task AuthenticateAsyncRejectsUnknownUsername()
    {
        var service = new AuthenticationService(new InMemoryUserStore(null));

        var user = await service.AuthenticateAsync("unknown_user", ValidPassword);

        Assert.That(user, Is.Null);
    }

    [Test]
    public async Task RegularUserCannotViewAdminDashboard()
    {
        var user = await CreateService(UserRoles.User)
            .AuthenticateAsync("safe_user", ValidPassword);

        Assert.That(SafeVaultAuthorization.CanViewAdminDashboard(user), Is.False);
        Assert.Throws<UnauthorizedAccessException>(
            () => SafeVaultAuthorization.RequireAdminDashboardAccess(user));
    }

    [Test]
    public void MissingUserCannotViewAdminDashboard()
    {
        Assert.That(SafeVaultAuthorization.CanViewAdminDashboard(null), Is.False);
        Assert.Throws<UnauthorizedAccessException>(
            () => SafeVaultAuthorization.RequireAdminDashboardAccess(null));
    }

    [Test]
    public void PasswordHashingRejectsPasswordsOverBcryptByteLimit()
    {
        var password = new string('é', 37);

        Assert.Throws<ArgumentException>(() => PasswordCredentials.Hash(password));
    }

    private static AuthenticationService CreateService(string role)
    {
        var account = new UserAccount(
            1,
            "safe_user",
            "safe@example.com",
            PasswordCredentials.Hash(ValidPassword),
            role);
        return new AuthenticationService(new InMemoryUserStore(account));
    }

    private sealed class InMemoryUserStore(UserAccount? account) : IUserStore
    {
        public Task<UserAccount?> FindByUsernameAsync(
            string username,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(
                account is not null &&
                string.Equals(account.Username, username, StringComparison.Ordinal)
                    ? account
                    : null);
    }
}
