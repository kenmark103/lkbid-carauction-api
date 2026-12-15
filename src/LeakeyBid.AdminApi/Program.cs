using LeakeyBid.Infrastructure.Http;
using LeakeyBid.Application.Approvals;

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
app.MapPost("/api/v1/admin/approvals", async (CreateApprovalCommand command, ApprovalService service, CancellationToken ct) => Results.Ok(new { id = await service.CreateAsync(command, ct) }));
app.MapPost("/api/v1/admin/approvals/{id:guid}/decide", async (Guid id, DecideApprovalRequest request, ApprovalService service, CancellationToken ct) => Results.Ok(await service.DecideAsync(new DecideApprovalCommand(id, request.ApproverId, request.Decision, request.Note), request.RequesterId, ct)));
app.Run();

internal sealed record DecideApprovalRequest(Guid ApproverId, Guid RequesterId, string Decision, string? Note);
