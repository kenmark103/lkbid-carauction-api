using Dapper;
using LeakeyBid.Application.Payments;
using Npgsql;

namespace LeakeyBid.Infrastructure.Repositories.Payments;

public sealed class PaymentRepository(NpgsqlDataSource dataSource) : IPaymentRepository
{
    public async Task<DepositCreated> CreateDepositAsync(CreateDepositCommand command, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var tx = await connection.BeginTransactionAsync(cancellationToken);
        await using var actor = new NpgsqlCommand("select set_config('app.actor_id', @actor, true)", connection, tx); actor.Parameters.AddWithValue(command.BidderId.ToString()); await actor.ExecuteNonQueryAsync(cancellationToken);
        const string sql = "with d as (insert into lb.deposits(bidder_id, auction_id, tier_id, amount, lots_covered, method, status) values(@BidderId, @AuctionId, @TierId, @Amount, @LotsCovered, @Method, 'pending') returning id, amount), i as (insert into lb.payment_intents(bidder_id, purpose, deposit_id, amount, method, reference, status, idempotency_key) select @BidderId, 'deposit', id, amount, case when @Method = 'mpesa' then 'mpesa_stk' else 'bank' end, 'DEP-' || id::text, 'created', @IdempotencyKey from d returning id, amount, status) select d.id as DepositId, i.id as PaymentIntentId, i.amount, i.status from d cross join i";
        var result = await connection.QuerySingleAsync<DepositCreated>(new CommandDefinition(sql, new { command.BidderId, command.AuctionId, command.TierId, command.Amount, command.LotsCovered, command.Method, command.IdempotencyKey }, tx, cancellationToken: cancellationToken));
        await tx.CommitAsync(cancellationToken); return result;
    }

    public async Task<Guid> ConfirmMpesaAsync(MpesaCallback callback, Guid actor, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var tx = await connection.BeginTransactionAsync(cancellationToken);
        await using var actorCommand = new NpgsqlCommand("select set_config('app.actor_id', @actor, true)", connection, tx); actorCommand.Parameters.AddWithValue(actor.ToString()); await actorCommand.ExecuteNonQueryAsync(cancellationToken);
        var result = await connection.ExecuteScalarAsync<Guid>(new CommandDefinition("select lb.confirm_mpesa(@PaymentIntentId, @Receipt, @CheckoutRequestId, @Msisdn, @Amount, cast(@RawJson as jsonb))", callback, tx, cancellationToken: cancellationToken));
        await tx.CommitAsync(cancellationToken); return result;
    }

    public async Task<decimal> DepositAvailableAsync(Guid depositId, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        return await connection.ExecuteScalarAsync<decimal>(new CommandDefinition("select lb.deposit_available(@depositId)", new { depositId }, cancellationToken: cancellationToken));
    }
}
