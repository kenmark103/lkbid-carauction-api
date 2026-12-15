namespace LeakeyBid.Application.Approvals;

public sealed record CreateApprovalCommand(string Type, string SubjectType, Guid SubjectId, object? Before, object? After, string Reason, Guid RequestedBy);
public sealed record DecideApprovalCommand(Guid RequestId, Guid ApproverId, string Decision, string? Note);
public interface IApprovalRepository
{
    Task<Guid> CreateAsync(CreateApprovalCommand command, CancellationToken cancellationToken);
    Task DecideAsync(DecideApprovalCommand command, CancellationToken cancellationToken);
}

public sealed class ApprovalService(IApprovalRepository repository)
{
    public Task<Guid> CreateAsync(CreateApprovalCommand command, CancellationToken cancellationToken) => repository.CreateAsync(command, cancellationToken);

    public Task DecideAsync(DecideApprovalCommand command, Guid requesterId, CancellationToken cancellationToken)
    {
        if (command.ApproverId == requesterId) throw new InvalidOperationException("requester_cannot_approve_own_request");
        if (command.Decision is not ("approved" or "rejected")) throw new InvalidOperationException("invalid_approval_decision");
        return repository.DecideAsync(command, cancellationToken);
    }
}
