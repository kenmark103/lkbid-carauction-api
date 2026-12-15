using LeakeyBid.Infrastructure.Http;
using LeakeyBid.Application.Catalogue;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
builder.Services.AddLeakeyBidHttpInfrastructure(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
var app = builder.Build();
app.UseMiddleware<ProblemDetailsMiddleware>();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapHealthChecks("/health");
app.MapGet("/api/v1/makes", async (IPublicCatalogueRepository repository, CancellationToken ct) => Results.Ok(await repository.GetMakesAsync(ct)));
app.MapGet("/api/v1/models", async (short makeId, IPublicCatalogueRepository repository, CancellationToken ct) => Results.Ok(await repository.GetModelsAsync(makeId, ct)));
app.MapGet("/api/v1/search/listings", async (HttpRequest request, IPublicCatalogueRepository repository, CancellationToken ct) =>
{
    var query = new PublicSearchQuery(
        Parse<short>(request.Query["makeId"].ToString()), Parse<int>(request.Query["modelId"].ToString()), Parse<short>(request.Query["yearFrom"].ToString()), Parse<short>(request.Query["yearTo"].ToString()),
        Parse<decimal>(request.Query["priceFrom"].ToString()), Parse<decimal>(request.Query["priceTo"].ToString()), request.Query["yardCode"].ToString(), request.Query["runs"].ToString(), request.Query["transmission"].ToString(), request.Query["sort"].ToString(), Parse<int>(request.Query["limit"].ToString()) ?? 24);
    return Results.Ok(await repository.SearchAsync(query, ct));
});
app.Run();

static T? Parse<T>(string? value) where T : struct => T.TryParse(value, out var result) ? result : null;
