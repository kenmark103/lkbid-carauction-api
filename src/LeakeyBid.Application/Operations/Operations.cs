namespace LeakeyBid.Application.Operations;

public sealed record NotificationMessage(string Destination, string Body);
public interface INotificationSender { Task SendAsync(NotificationMessage message, CancellationToken cancellationToken); }
public sealed class NoopNotificationSender : INotificationSender { public Task SendAsync(NotificationMessage message, CancellationToken cancellationToken) => Task.CompletedTask; }
public interface IAuditRepository
{
    Task<long?> SealBatchAsync(Guid actor, CancellationToken cancellationToken);
    Task<IReadOnlyList<(string Problem, long Ref)>> VerifyAsync(CancellationToken cancellationToken);
    Task AnonymiseBidderAsync(Guid bidderId, Guid actor, CancellationToken cancellationToken);
}
