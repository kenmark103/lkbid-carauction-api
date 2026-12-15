using System.Data.Common;
using LeakeyBid.Application.Abstractions;
using Npgsql;

namespace LeakeyBid.Infrastructure.Persistence;

public sealed class NpgsqlDbSession : IDbSession
{
    private readonly NpgsqlConnection _connection;
    private readonly NpgsqlTransaction _transaction;
    private bool _completed;

    private NpgsqlDbSession(NpgsqlConnection connection, NpgsqlTransaction transaction)
    {
        _connection = connection;
        _transaction = transaction;
    }

    public DbConnection Connection => _connection;
    public DbTransaction Transaction => _transaction;

    public static async Task<NpgsqlDbSession> OpenAsync(NpgsqlDataSource dataSource, Guid actor, CancellationToken cancellationToken)
    {
        var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        try
        {
            var transaction = await connection.BeginTransactionAsync(cancellationToken);
            await using var actorCommand = new NpgsqlCommand("select set_config('app.actor_id', $1, true)", connection, transaction);
            actorCommand.Parameters.AddWithValue(actor.ToString());
            await actorCommand.ExecuteNonQueryAsync(cancellationToken);
            return new NpgsqlDbSession(connection, transaction);
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        await _transaction.CommitAsync(cancellationToken);
        _completed = true;
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        if (!_completed) await _transaction.RollbackAsync(cancellationToken);
        _completed = true;
    }

    public async ValueTask DisposeAsync()
    {
        if (!_completed) await _transaction.RollbackAsync();
        await _transaction.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
