using Dapper;
using LeakeyBid.Application.Approvals;
using Npgsql;

namespace LeakeyBid.Infrastructure.Repositories.Approvals;

public sealed class PublicSettingsRepository(NpgsqlDataSource dataSource) : IPublicSettingsRepository
{
    public async Task<PublicSettings?> CurrentSettingsAsync(CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<PublicSettings>(new CommandDefinition("select version_no as VersionNo, status, effective_from as EffectiveFrom, lots_per_deposit as LotsPerDeposit, mpesa_limit as MpesaLimit, premium_rate as PremiumRate, vat_rate as VatRate, first_payment_pct as FirstPaymentPct, first_payment_hours as FirstPaymentHours, balance_days as BalanceDays from lb.settings_versions where status = 'in_force' order by version_no desc limit 1", cancellationToken: cancellationToken));
    }

    public async Task<PublicTerms?> CurrentTermsAsync(CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<PublicTerms>(new CommandDefinition("select version_no as VersionNo, summary_for_bidders as SummaryForBidders, effective_from as EffectiveFrom, must_accept_before_bid as MustAcceptBeforeBid, published_at as PublishedAt from lb.terms_versions where status = 'published' order by version_no desc limit 1", cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<PublicFaq>> PublishedFaqsAsync(CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        var rows = await connection.QueryAsync<PublicFaq>(new CommandDefinition("select topic, question, answer, sort_order as SortOrder from lb.faqs where status = 'published' order by sort_order nulls last, id", cancellationToken: cancellationToken));
        return rows.AsList();
    }
}
