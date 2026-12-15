namespace LeakeyBid.AdminApi.Contracts;

public sealed record CreateConsignorRequest(string Name, string Type, string? ContactName, string? Phone, string? StatementEmail, Guid ActorId);
public sealed record CreateListingRequest(Guid VehicleId, Guid ConsignorId, Guid YardId, string? ConsignorReference, string SaleReason, string? Runs, decimal? PriceGuideMin, decimal? PriceGuideMax, Guid ActorId);
