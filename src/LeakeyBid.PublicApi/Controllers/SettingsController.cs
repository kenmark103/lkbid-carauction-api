using LeakeyBid.Application.Approvals;
using LeakeyBid.PublicApi.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace LeakeyBid.PublicApi.Controllers;

[ApiController]
[Route("api/v1")]
public sealed class SettingsController(PublicSettingsService service) : ControllerBase
{
    [HttpGet("settings")]
    public async Task<ActionResult<PublicSettingsResponse>> Settings(CancellationToken cancellationToken)
    {
        var value = await service.CurrentSettingsAsync(cancellationToken);
        return value is null ? NotFound() : Ok(new PublicSettingsResponse(value.VersionNo, value.Status, value.EffectiveFrom, value.LotsPerDeposit, value.MpesaLimit, value.PremiumRate, value.VatRate, value.FirstPaymentPct, value.FirstPaymentHours, value.BalanceDays));
    }

    [HttpGet("terms/current")]
    public async Task<ActionResult<PublicTermsResponse>> Terms(CancellationToken cancellationToken)
    {
        var value = await service.CurrentTermsAsync(cancellationToken);
        return value is null ? NotFound() : Ok(new PublicTermsResponse(value.VersionNo, value.SummaryForBidders, value.EffectiveFrom, value.MustAcceptBeforeBid, value.PublishedAt));
    }

    [HttpGet("faqs")]
    public async Task<ActionResult<IReadOnlyList<PublicFaqResponse>>> Faqs(CancellationToken cancellationToken)
    {
        var values = await service.PublishedFaqsAsync(cancellationToken);
        return Ok(values.Select(value => new PublicFaqResponse(value.Topic, value.Question, value.Answer, value.SortOrder)).ToList());
    }
}
