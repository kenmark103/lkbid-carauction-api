using Npgsql;

var connectionString = args.Length > 0 ? args[0] : Environment.GetEnvironmentVariable("ConnectionStrings__Database");
if (string.IsNullOrWhiteSpace(connectionString)) throw new InvalidOperationException("A PostgreSQL connection string is required.");

await using var dataSource = NpgsqlDataSource.Create(connectionString);
await using var connection = await dataSource.OpenConnectionAsync();
await using (var create = new NpgsqlCommand("create table if not exists public.schema_migrations (filename text primary key, applied_at timestamptz not null default now())", connection))
    await create.ExecuteNonQueryAsync();

foreach (var directory in new[] { "db/baseline", "db/migrations", "db/seed" })
{
    foreach (var file in Directory.EnumerateFiles(directory, "*.sql").OrderBy(Path.GetFileName, StringComparer.Ordinal))
    {
        var name = Path.GetFileName(file);
        await using var check = new NpgsqlCommand("select exists(select 1 from public.schema_migrations where filename = $1)", connection);
        check.Parameters.AddWithValue(name);
        if ((bool)(await check.ExecuteScalarAsync() ?? false)) continue;
        await using var transaction = await connection.BeginTransactionAsync();
        await using var command = new NpgsqlCommand(await File.ReadAllTextAsync(file), connection, transaction);
        await command.ExecuteNonQueryAsync();
        await using var record = new NpgsqlCommand("insert into public.schema_migrations(filename) values ($1)", connection, transaction);
        record.Parameters.AddWithValue(name);
        await record.ExecuteNonQueryAsync();
        await transaction.CommitAsync();
    }
}
