namespace LeakeyBid.PublicApi.Contracts;

public sealed record BookViewingRequest(Guid BidderId, Guid YardId, string Kind, DateTimeOffset StartsAt, IReadOnlyList<Guid> ListingIds, string Channel);
public sealed record ViewingBookingResponse(Guid? BookingId, bool Booked, string? Reason);
