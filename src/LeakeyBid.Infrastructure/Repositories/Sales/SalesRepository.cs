using Dapper;
using LeakeyBid.Application.Sales;
using Npgsql;

namespace LeakeyBid.Infrastructure.Repositories.Sales;

public sealed class SalesRepository(NpgsqlDataSource dataSource) : ISalesRepository
{
    private async Task<(NpgsqlConnection Connection, NpgsqlTransaction Transaction)> OpenAsync(Guid actor, CancellationToken ct)
    {
        var connection = await dataSource.OpenConnectionAsync(ct); var transaction = await connection.BeginTransactionAsync(ct);
        await using var command = new NpgsqlCommand("select set_config('app.actor_id', @actor, true)", connection, transaction); command.Parameters.AddWithValue(actor.ToString()); await command.ExecuteNonQueryAsync(ct);
        return (connection, transaction);
    }

    public async Task<decimal> OutstandingAsync(Guid saleId, CancellationToken cancellationToken)
    { await using var connection = await dataSource.OpenConnectionAsync(cancellationToken); return await connection.ExecuteScalarAsync<decimal>(new CommandDefinition("select lb.sale_outstanding(@saleId)", new { saleId }, cancellationToken: cancellationToken)); }

    public async Task<Guid> IssueGatePassAsync(GatePassCommand command, Guid actor, CancellationToken cancellationToken)
    { var (connection, tx) = await OpenAsync(actor, cancellationToken); await using (connection) await using (tx) { var id = await connection.ExecuteScalarAsync<Guid>(new CommandDefinition("select lb.issue_gate_pass(@SaleId, @Code, @TokenHash, @Collector, @IdLast4, @IdHash, @YardId, @Days)", command, tx, cancellationToken: cancellationToken)); await tx.CommitAsync(cancellationToken); return id; } }

    public async Task<string> UseGatePassAsync(GateScanCommand command, Guid actor, CancellationToken cancellationToken)
    { var (connection, tx) = await OpenAsync(actor, cancellationToken); await using (connection) await using (tx) { var result = await connection.ExecuteScalarAsync<string>(new CommandDefinition("select lb.use_gate_pass(@TokenHash, @YardId, @Device, @CollectorIdHash, @PlateSeen)", command, tx, cancellationToken: cancellationToken)); await tx.CommitAsync(cancellationToken); return result; } }

    public async Task<Guid?> CloseLotAsync(Guid lotId, Guid actor, CancellationToken cancellationToken)
    { var (connection, tx) = await OpenAsync(actor, cancellationToken); await using (connection) await using (tx) { var id = await connection.ExecuteScalarAsync<Guid?>(new CommandDefinition("select lb.close_lot(@lotId)", new { lotId }, tx, cancellationToken: cancellationToken)); await tx.CommitAsync(cancellationToken); return id; } }

    public async Task<string> FinishAuctionAsync(Guid auctionId, Guid actor, CancellationToken cancellationToken)
    { var (connection, tx) = await OpenAsync(actor, cancellationToken); await using (connection) await using (tx) { var result = await connection.ExecuteScalarAsync<string>(new CommandDefinition("select lb.finish_auction(@auctionId)", new { auctionId }, tx, cancellationToken: cancellationToken)); await tx.CommitAsync(cancellationToken); return result; } }
}
