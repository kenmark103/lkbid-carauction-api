using System.Security.Cryptography;
using System.Text;
using LeakeyBid.Application.Payments;
using Microsoft.AspNetCore.Mvc;

namespace LeakeyBid.Worker.Callbacks;

public sealed record MpesaCallbackRequest(Guid PaymentIntentId, string Receipt, string CheckoutRequestId, string Msisdn, decimal Amount, string RawJson);

[ApiController]
[Route("callbacks/mpesa")]
public sealed class MpesaController(PaymentService service, IConfiguration configuration) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Receive(MpesaCallbackRequest request, CancellationToken cancellationToken)
    {
        var expected = configuration["Daraja:CallbackToken"] ?? throw new InvalidOperationException("Daraja:CallbackToken is required.");
        var supplied = Request.Headers["X-Callback-Token"].ToString();
        if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(supplied))) return Unauthorized();
        var paymentId = await service.ConfirmMpesaAsync(new MpesaCallback(request.PaymentIntentId, request.Receipt, request.CheckoutRequestId, request.Msisdn, request.Amount, request.RawJson), Guid.Empty, cancellationToken);
        return Ok(new { paymentId });
    }
}
