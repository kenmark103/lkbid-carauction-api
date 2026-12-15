using Npgsql;
using Testcontainers.PostgreSql;
using Xunit;

public sealed class GrantMatrixFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder()
        .WithImage("postgres:16")
        .WithDatabase("leakeybid")
        .WithUsername("postgres")
        .WithPassword("test-postgres-password")
        .Build();

    public string ConnectionString => _container.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        await using (var baseline = new NpgsqlCommand(await File.ReadAllTextAsync(Path.Combine(FindRoot(), "db", "baseline", "0001_schema.sql")), connection)) await baseline.ExecuteNonQueryAsync();
        await using (var roles = new NpgsqlCommand(await File.ReadAllTextAsync(Path.Combine(FindRoot(), "db", "roles", "create_roles.sql")), connection)) await roles.ExecuteNonQueryAsync();
    }

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();

    private static string FindRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "LeakeyBid.sln"))) directory = directory.Parent;
        return directory?.FullName ?? throw new DirectoryNotFoundException("Repository root was not found.");
    }
}

[CollectionDefinition("grant-matrix")]
public sealed class GrantMatrixCollection : ICollectionFixture<GrantMatrixFixture>
{
}
