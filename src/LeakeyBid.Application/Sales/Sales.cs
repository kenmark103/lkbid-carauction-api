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
