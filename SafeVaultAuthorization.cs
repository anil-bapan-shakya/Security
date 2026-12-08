public static class SafeVaultAuthorization
{
    public static bool CanViewAdminDashboard(AuthenticatedUser? user) =>
        user is not null &&
        string.Equals(user.Role, UserRoles.Admin, StringComparison.Ordinal);

    public static void RequireAdminDashboardAccess(AuthenticatedUser? user)
    {
        if (!CanViewAdminDashboard(user))
            throw new UnauthorizedAccessException("Admin role is required.");
    }
}
