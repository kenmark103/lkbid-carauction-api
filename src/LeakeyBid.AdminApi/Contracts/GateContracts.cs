namespace LeakeyBid.AdminApi.Contracts;

public sealed record IssueGatePassRequest(Guid SaleId, string Code, string TokenHash, string Collector, string IdLast4, string IdHash, Guid YardId, int Days, Guid ActorId);
public sealed record UseGatePassRequest(string TokenHash, Guid YardId, string Device, string CollectorIdHash, string PlateSeen, Guid ActorId);
