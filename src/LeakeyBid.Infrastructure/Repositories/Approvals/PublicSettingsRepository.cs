using Dapper;
using LeakeyBid.Application.Approvals;
using Npgsql;

namespace LeakeyBid.Infrastructure.Repositories.Approvals;

public sealed class PublicSettingsRepository(NpgsqlDataSource dataSource) : IPublicSettingsRepository
{
    public async Task<object?> CurrentSettingsAsync(CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync(new CommandDefinition("select version_no, status, effective_from, lots_per_deposit, mpesa_limit, premium_rate, vat_rate, first_payment_pct, first_payment_hours, balance_days from lb.settings_versions where status = 'in_force' order by version_no desc limit 1", cancellationToken: cancellationToken));
    }

    public async Task<object?> CurrentTermsAsync(CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync(new CommandDefinition("select version_no, summary_for_bidders, effective_from, must_accept_before_bid, published_at from lb.terms_versions where status = 'published' order by version_no desc limit 1", cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<object>> PublishedFaqsAsync(CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        var rows = await connection.QueryAsync(new CommandDefinition("select topic, question, answer, sort_order from lb.faqs where status = 'published' order by sort_order nulls last, id", cancellationToken: cancellationToken));
        return rows.Cast<object>().ToList();
    }
}
