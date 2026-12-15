using LeakeyBid.Infrastructure.Http;
using LeakeyBid.Application.Approvals;
using LeakeyBid.Application.Sales;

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
app.MapPost("/api/v1/admin/gate-passes", async (GatePassCommand command, ISalesRepository repository, CancellationToken ct) => Results.Ok(new { id = await repository.IssueGatePassAsync(command, command.YardId == Guid.Empty ? Guid.Empty : command.YardId, ct) }));
app.MapPost("/api/v1/admin/gate-scans", async (GateScanCommand command, ISalesRepository repository, CancellationToken ct) => Results.Ok(new { result = await repository.UseGatePassAsync(command, Guid.Empty, ct) }));
app.Run();

internal sealed record DecideApprovalRequest(Guid ApproverId, Guid RequesterId, string Decision, string? Note);
