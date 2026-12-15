namespace LeakeyBid.Application.Sales;

public sealed record GateScanCommand(string TokenHash, Guid YardId, string Device, string CollectorIdHash, string PlateSeen);
public sealed record GatePassCommand(Guid SaleId, string Code, string TokenHash, string Collector, string IdLast4, string IdHash, Guid YardId, int Days = 3);
public interface ISalesRepository
{
    Task<decimal> OutstandingAsync(Guid saleId, CancellationToken cancellationToken);
    Task<Guid> IssueGatePassAsync(GatePassCommand command, Guid actor, CancellationToken cancellationToken);
    Task<string> UseGatePassAsync(GateScanCommand command, Guid actor, CancellationToken cancellationToken);
    Task<Guid?> CloseLotAsync(Guid lotId, Guid actor, CancellationToken cancellationToken);
    Task<string> FinishAuctionAsync(Guid auctionId, Guid actor, CancellationToken cancellationToken);
}

public sealed class SalesService(ISalesRepository repository)
{
    public Task<decimal> OutstandingAsync(Guid saleId, CancellationToken cancellationToken) => repository.OutstandingAsync(saleId, cancellationToken);
    public Task<Guid> IssueGatePassAsync(GatePassCommand command, Guid actor, CancellationToken cancellationToken) => repository.IssueGatePassAsync(command, actor, cancellationToken);
    public Task<string> UseGatePassAsync(GateScanCommand command, Guid actor, CancellationToken cancellationToken) => repository.UseGatePassAsync(command, actor, cancellationToken);
    public Task<Guid?> CloseLotAsync(Guid lotId, Guid actor, CancellationToken cancellationToken) => repository.CloseLotAsync(lotId, actor, cancellationToken);
    public Task<string> FinishAuctionAsync(Guid auctionId, Guid actor, CancellationToken cancellationToken) => repository.FinishAuctionAsync(auctionId, actor, cancellationToken);
}
