using Dapper;
using LeakeyBid.Application.Operations;
using Npgsql;

namespace LeakeyBid.Infrastructure.Repositories.Operations;

public sealed class AuditRepository(NpgsqlDataSource dataSource) : IAuditRepository
{
    public async Task<long?> SealBatchAsync(Guid actor, CancellationToken cancellationToken)
    { await using var c = await dataSource.OpenConnectionAsync(cancellationToken); await using var tx = await c.BeginTransactionAsync(cancellationToken); await using var a = new NpgsqlCommand("select set_config('app.actor_id', @actor, true)", c, tx); a.Parameters.AddWithValue(actor.ToString()); await a.ExecuteNonQueryAsync(cancellationToken); var id = await c.ExecuteScalarAsync<long?>(new CommandDefinition("select audit.seal_batch()", transaction: tx, cancellationToken: cancellationToken)); await tx.CommitAsync(cancellationToken); return id; }
    public async Task<IReadOnlyList<(string Problem, long Ref)>> VerifyAsync(CancellationToken cancellationToken)
    { await using var c = await dataSource.OpenConnectionAsync(cancellationToken); var rows = await c.QueryAsync<(string Problem, long Ref)>(new CommandDefinition("select problem, ref from audit.verify()", cancellationToken: cancellationToken)); return rows.ToList(); }
    public async Task AnonymiseBidderAsync(Guid bidderId, Guid actor, CancellationToken cancellationToken)
    { await using var c = await dataSource.OpenConnectionAsync(cancellationToken); await using var tx = await c.BeginTransactionAsync(cancellationToken); await using var a = new NpgsqlCommand("select set_config('app.actor_id', @actor, true)", c, tx); a.Parameters.AddWithValue(actor.ToString()); await a.ExecuteNonQueryAsync(cancellationToken); await c.ExecuteAsync(new CommandDefinition("select lb.anonymise_bidder(@bidderId)", new { bidderId }, tx, cancellationToken: cancellationToken)); await tx.CommitAsync(cancellationToken); }
}
