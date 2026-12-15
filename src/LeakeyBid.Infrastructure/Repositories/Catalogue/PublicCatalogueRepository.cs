using Dapper;
using LeakeyBid.Application.Catalogue;
using Npgsql;

namespace LeakeyBid.Infrastructure.Repositories.Catalogue;

public sealed class PublicCatalogueRepository(NpgsqlDataSource dataSource) : IPublicCatalogueRepository
{
    public async Task<IReadOnlyList<PublicMake>> GetMakesAsync(CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        var rows = await connection.QueryAsync<PublicMake>(new CommandDefinition("select id, name from lb.makes order by name", cancellationToken: cancellationToken));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<PublicModel>> GetModelsAsync(short makeId, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        var rows = await connection.QueryAsync<PublicModel>(new CommandDefinition("select id, make_id as MakeId, name from lb.models where make_id = @makeId order by name", new { makeId }, cancellationToken: cancellationToken));
        return rows.AsList();
    }

    public async Task<PublicSearchResponse> SearchAsync(PublicSearchQuery query, CancellationToken cancellationToken)
    {
        var where = BuildWhere(query);
        var order = query.Sort switch
        {
            "price_low" => "price_guide_min asc nulls last",
            "price_high" => "price_guide_max desc nulls last",
            "recent" => "published_at desc",
            _ => "current_close_at asc nulls last, listing_id"
        };
        var facets = $"select 'make:' || make_name as Key, count(*)::int as Count from lb.public_listing_cards {BuildWhere(query, \"make\")} group by make_name union all select 'model:' || model_name, count(*)::int from lb.public_listing_cards {BuildWhere(query, \"model\")} group by model_name union all select 'yard:' || yard_code, count(*)::int from lb.public_listing_cards {BuildWhere(query, \"yard\")} group by yard_code union all select 'runs:' || runs, count(*)::int from lb.public_listing_cards {BuildWhere(query, \"runs\")} group by runs union all select 'transmission:' || transmission, count(*)::int from lb.public_listing_cards {BuildWhere(query, \"transmission\")} group by transmission;";
        var sql = $"select listing_id as ListingId, make_name as Make, model_name as Model, year_of_manufacture as Year, price_guide_min as PriceGuideMin, price_guide_max as PriceGuideMax, yard_name as Yard, runs as Runs, transmission as Transmission, current_close_at as CloseAt from lb.public_listing_cards {where} order by {order} limit @Limit; select count(*) from lb.public_listing_cards {where}; {facets}";
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        using var multi = await connection.QueryMultipleAsync(new CommandDefinition(sql, new { query.MakeId, query.ModelId, query.YearFrom, query.YearTo, query.PriceFrom, query.PriceTo, query.YardCode, query.Runs, query.Transmission, query.Limit = Math.Clamp(query.Limit, 1, 100) }, cancellationToken: cancellationToken));
        var items = (await multi.ReadAsync<PublicListing>()).AsList();
        var total = await multi.ReadSingleAsync<int>();
        var facetRows = await multi.ReadAsync<FacetRow>();
        return new PublicSearchResponse(items, facetRows.ToDictionary(x => x.Key, x => x.Count), total);
    }

    private static string BuildWhere(PublicSearchQuery query, string? excluded = null)
    {
        var where = "where true";
        if (excluded != "make" && query.MakeId is not null) where += " and make_id = @MakeId";
        if (excluded != "model" && query.ModelId is not null) where += " and model_id = @ModelId";
        if (excluded != "year" && query.YearFrom is not null) where += " and year_of_manufacture >= @YearFrom";
        if (excluded != "year" && query.YearTo is not null) where += " and year_of_manufacture <= @YearTo";
        if (excluded != "price" && query.PriceFrom is not null) where += " and price_guide_max >= @PriceFrom";
        if (excluded != "price" && query.PriceTo is not null) where += " and price_guide_min <= @PriceTo";
        if (excluded != "yard" && !string.IsNullOrWhiteSpace(query.YardCode)) where += " and yard_code = @YardCode";
        if (excluded != "runs" && !string.IsNullOrWhiteSpace(query.Runs)) where += " and runs = @Runs";
        if (excluded != "transmission" && !string.IsNullOrWhiteSpace(query.Transmission)) where += " and transmission = @Transmission";
        return where;
    }

    private sealed record FacetRow(string Key, int Count);
}
