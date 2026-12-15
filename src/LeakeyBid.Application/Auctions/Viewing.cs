namespace LeakeyBid.Application.Auctions;

public sealed record ViewingBookingCommand(Guid BidderId, Guid YardId, string Kind, DateTimeOffset StartsAt, IReadOnlyList<Guid> ListingIds, string Channel);
public sealed record ViewingBookingResult(Guid? BookingId, bool Booked, string? Reason);
public interface IViewingRepository
{
    Task<ViewingBookingResult> BookAsync(ViewingBookingCommand command, CancellationToken cancellationToken);
}

public sealed class ViewingService(IViewingRepository repository)
{
    public Task<ViewingBookingResult> BookAsync(ViewingBookingCommand command, CancellationToken cancellationToken) => repository.BookAsync(command, cancellationToken);
}
