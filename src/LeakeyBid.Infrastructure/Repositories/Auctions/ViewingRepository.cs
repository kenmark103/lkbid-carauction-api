using Dapper;
using LeakeyBid.Application.Auctions;
using Npgsql;

namespace LeakeyBid.Infrastructure.Repositories.Auctions;

public sealed class ViewingRepository(NpgsqlDataSource dataSource) : IViewingRepository
{
    public async Task<ViewingBookingResult> BookAsync(ViewingBookingCommand command, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using var actor = new NpgsqlCommand("select set_config('app.actor_id', @actor, true)", connection, transaction);
        actor.Parameters.AddWithValue(command.BidderId.ToString()); await actor.ExecuteNonQueryAsync(cancellationToken);
        var result = await connection.QuerySingleAsync<ViewingBookingResult>(new CommandDefinition("select booking_id as BookingId, booked as Booked, reason from lb.book_viewing(@BidderId, @YardId, @Kind, @StartsAt, @ListingIds, @Channel)", new { command.BidderId, command.YardId, command.Kind, command.StartsAt, ListingIds = command.ListingIds.ToArray(), command.Channel }, transaction, cancellationToken: cancellationToken));
        await transaction.CommitAsync(cancellationToken);
        return result;
    }
}
