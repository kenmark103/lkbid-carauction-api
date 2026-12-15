using Dapper;
using LeakeyBid.Application.Identity;
using Npgsql;

namespace LeakeyBid.Infrastructure.Repositories.Identity;

public sealed class IdentityRepository(NpgsqlDataSource dataSource) : IIdentityRepository
{
    public async Task<BidderProfile> RegisterBidderAsync(RegisterBidderCommand command, byte[] encryptedId, string idHash, string idLast4, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using (var actor = new NpgsqlCommand("select set_config('app.actor_id', '', true)", connection, transaction)) await actor.ExecuteNonQueryAsync(cancellationToken);
        const string sql = "insert into lb.bidders (bidder_number, kind, full_name, email, mobile_e164, id_type, id_number_enc, id_number_hash, id_last4, id_country, status) values ((select coalesce(max(bidder_number), 100000) + 1 from lb.bidders), 'individual', @FullName, @Email, @MobileE164, @IdType, @EncryptedId, @IdHash, @IdLast4, @IdCountry, 'active') returning id, bidder_number as BidderNumber, full_name as FullName, email, mobile_e164 as MobileE164, status";
        var result = await connection.QuerySingleAsync<BidderProfile>(new CommandDefinition(sql, new { command.FullName, command.Email, command.MobileE164, command.IdType, EncryptedId = encryptedId, IdHash = idHash, IdLast4 = idLast4, command.IdCountry }, transaction, cancellationToken: cancellationToken));
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public async Task<Guid> IssueOtpAsync(string mobile, string purpose, Guid? bidderId, string code, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using (var actor = new NpgsqlCommand("select set_config('app.actor_id', @actor, true)", connection, transaction)) { actor.Parameters.AddWithValue(bidderId?.ToString() ?? string.Empty); await actor.ExecuteNonQueryAsync(cancellationToken); }
        var result = await connection.ExecuteScalarAsync<Guid>(new CommandDefinition("select lb.issue_otp(@mobile, @purpose, @bidderId, @code, 5)", new { mobile, purpose, bidderId, code }, transaction, cancellationToken: cancellationToken));
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public async Task<string> VerifyOtpAsync(Guid challengeId, string code, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using (var actor = new NpgsqlCommand("select set_config('app.actor_id', '', true)", connection, transaction)) await actor.ExecuteNonQueryAsync(cancellationToken);
        var result = await connection.ExecuteScalarAsync<string>(new CommandDefinition("select lb.verify_otp(@challengeId, @code)", new { challengeId, code }, transaction, cancellationToken: cancellationToken));
        await transaction.CommitAsync(cancellationToken);
        return result;
    }
}
