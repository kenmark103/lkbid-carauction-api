using Dapper;
using LeakeyBid.Application.Refunds;
using Npgsql;

namespace LeakeyBid.Infrastructure.Repositories.Refunds;

public sealed class RefundRepository(NpgsqlDataSource dataSource) : IRefundRepository
{
    private async Task<(NpgsqlConnection Connection, NpgsqlTransaction Transaction)> OpenAsync(Guid actor, CancellationToken ct)
    { var connection = await dataSource.OpenConnectionAsync(ct); var tx = await connection.BeginTransactionAsync(ct); await using var command = new NpgsqlCommand("select set_config('app.actor_id', @actor, true)", connection, tx); command.Parameters.AddWithValue(actor.ToString()); await command.ExecuteNonQueryAsync(ct); return (connection, tx); }
    public async Task<Guid> CreateAsync(Guid depositId, string idempotencyKey, Guid actor, CancellationToken cancellationToken)
    { var (connection, tx) = await OpenAsync(actor, cancellationToken); await using (connection) await using (tx) { var id = await connection.ExecuteScalarAsync<Guid>(new CommandDefinition("select lb.create_refund(@depositId, @idempotencyKey)", new { depositId, idempotencyKey }, tx, cancellationToken: cancellationToken)); await tx.CommitAsync(cancellationToken); return id; } }
    public async Task<Guid> StartPayoutAsync(Guid refundId, Guid actor, CancellationToken cancellationToken)
    { var (connection, tx) = await OpenAsync(actor, cancellationToken); await using (connection) await using (tx) { var id = await connection.ExecuteScalarAsync<Guid>(new CommandDefinition("select lb.start_refund_payout(@refundId)", new { refundId }, tx, cancellationToken: cancellationToken)); await tx.CommitAsync(cancellationToken); return id; } }
    public async Task RecordResultAsync(PayoutResultCommand command, Guid actor, CancellationToken cancellationToken)
    { var (connection, tx) = await OpenAsync(actor, cancellationToken); await using (connection) await using (tx) { await connection.ExecuteAsync(new CommandDefinition("select lb.record_payout_result(@AttemptId, @Result, @Code, @Confirmed)", command, tx, cancellationToken: cancellationToken)); await tx.CommitAsync(cancellationToken); } }
}
