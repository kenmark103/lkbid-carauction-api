using LeakeyBid.Application.Catalogue;
using LeakeyBid.PublicApi.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace LeakeyBid.PublicApi.Controllers;

[ApiController]
[Route("api/v1")]
public sealed class CatalogueController(PublicCatalogueService service) : ControllerBase
{
    [HttpGet("makes")]
    public async Task<ActionResult<IReadOnlyList<MakeResponse>>> Makes(CancellationToken cancellationToken)
    {
        var makes = await service.GetMakesAsync(cancellationToken);
        return Ok(makes.Select(x => new MakeResponse(x.Id, x.Name)).ToList());
    }

    [HttpGet("models")]
    public async Task<ActionResult<IReadOnlyList<ModelResponse>>> Models([FromQuery] short makeId, CancellationToken cancellationToken)
    {
        var models = await service.GetModelsAsync(makeId, cancellationToken);
        return Ok(models.Select(x => new ModelResponse(x.Id, x.MakeId, x.Name)).ToList());
    }

    [HttpGet("search/listings")]
    public async Task<ActionResult<SearchResponse>> Search([FromQuery] CatalogueSearchRequest request, CancellationToken cancellationToken)
    {
        var result = await service.SearchAsync(request.ToQuery(), cancellationToken);
        var items = result.Items.Select(x => new ListingCardResponse(x.ListingId, x.Make, x.Model, x.Year, x.PriceGuideMin, x.PriceGuideMax, x.Yard, x.Runs, x.Transmission, x.CloseAt)).ToList();
        return Ok(new SearchResponse(items, result.Facets, result.Total));
    }
}
