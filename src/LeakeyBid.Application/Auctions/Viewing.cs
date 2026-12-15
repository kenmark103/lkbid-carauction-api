namespace LeakeyBid.Application.Auctions;

public sealed record ViewingBookingCommand(Guid BidderId, Guid YardId, string Kind, DateTimeOffset StartsAt, IReadOnlyList<Guid> ListingIds, string Channel);
public sealed record ViewingBookingResult(Guid? BookingId, bool Booked, string? Reason);
public interface IViewingRepository
{
    Task<ViewingBookingResult> BookAsync(ViewingBookingCommand command, CancellationToken cancellationToken);
}
