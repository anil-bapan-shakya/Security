using MySqlConnector;

public sealed class UsersRepository : IUserStore
{
    private readonly string _connectionString;

    public UsersRepository(string connectionString) =>
        _connectionString = connectionString;

    public async Task<UserAccount?> FindByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT UserID, Username, Email, PasswordHash, Role
            FROM Users
            WHERE Username = @username
            LIMIT 1
            """;

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.Add("@username", MySqlDbType.VarChar, 100).Value = username;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            return null;

        return new UserAccount(
            reader.GetInt32("UserID"),
            reader.GetString("Username"),
            reader.GetString("Email"),
            reader.GetString("PasswordHash"),
            reader.GetString("Role"));
    }
}
