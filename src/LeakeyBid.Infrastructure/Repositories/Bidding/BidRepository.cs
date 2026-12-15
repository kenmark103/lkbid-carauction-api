using Dapper;
using LeakeyBid.Application.Bidding;
using Npgsql;

namespace LeakeyBid.Infrastructure.Repositories.Bidding;

public sealed class BidRepository(NpgsqlDataSource dataSource) : IBidRepository
{
    public async Task<BidOutcome> PlaceAsync(PlaceBidCommand command, string? ip, Guid actor, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var tx = await connection.BeginTransactionAsync(cancellationToken);
        await using var actorCommand = new NpgsqlCommand("select set_config('app.actor_id', @actor, true)", connection, tx); actorCommand.Parameters.AddWithValue(actor.ToString()); await actorCommand.ExecuteNonQueryAsync(cancellationToken);
        var result = await connection.QuerySingleAsync<BidOutcome>(new CommandDefinition("select bid_id as BidId, accepted as Accepted, reason as Reason, high_amount as HighAmount, close_at as CloseAt from lb.place_bid(@LotId, @BidderId, @Amount, @IdempotencyKey, @ClientSentAt, cast(@Ip as inet), @UserAgent, @DeviceId, @Fast)", new { command.LotId, command.BidderId, command.Amount, command.IdempotencyKey, command.ClientSentAt, Ip = ip, command.UserAgent, command.DeviceId, command.Fast }, tx, cancellationToken: cancellationToken));
        await tx.CommitAsync(cancellationToken); return result;
    }
}
