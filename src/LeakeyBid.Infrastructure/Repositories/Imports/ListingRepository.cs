using Dapper;
using LeakeyBid.Application.Listings;
using Npgsql;

namespace LeakeyBid.Infrastructure.Repositories.Imports;

public sealed class ListingRepository(NpgsqlDataSource dataSource) : IListingRepository
{
    public async Task<Guid> CreateConsignorAsync(ConsignorDraft draft, Guid actor, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await SetActorAsync(connection, transaction, actor, cancellationToken);
        var id = await connection.ExecuteScalarAsync<Guid>(new CommandDefinition("insert into lb.consignors(name, type, contact_name, phone, statement_email, status) values (@Name, @Type, @ContactName, @Phone, @StatementEmail, 'active') returning id", draft, transaction, cancellationToken: cancellationToken));
        await transaction.CommitAsync(cancellationToken);
        return id;
    }

    public async Task<Guid> CreateDraftAsync(ListingDraft draft, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await SetActorAsync(connection, transaction, draft.ActorId, cancellationToken);
        var id = await connection.ExecuteScalarAsync<Guid>(new CommandDefinition("insert into lb.listings(vehicle_id, consignor_id, yard_id, consignor_reference, status, sale_reason, runs, price_guide_min, price_guide_max) values (@VehicleId, @ConsignorId, @YardId, @ConsignorReference, 'draft', @SaleReason, @Runs, @PriceGuideMin, @PriceGuideMax) returning id", draft, transaction, cancellationToken: cancellationToken));
        await transaction.CommitAsync(cancellationToken);
        return id;
    }

    private static async Task SetActorAsync(NpgsqlConnection connection, NpgsqlTransaction transaction, Guid actor, CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("select set_config('app.actor_id', @actor, true)", connection, transaction);
        command.Parameters.AddWithValue(actor.ToString());
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
