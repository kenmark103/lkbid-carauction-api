namespace LeakeyBid.AdminApi.Contracts;

public sealed record CreateApprovalRequest(string Type, string SubjectType, Guid SubjectId, object? Before, object? After, string Reason, Guid RequestedBy);
public sealed record DecideApprovalRequest(Guid ApproverId, Guid RequesterId, string Decision, string? Note);
