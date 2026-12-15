using System.Text.Json;
using Dapper;
using LeakeyBid.Application.Approvals;
using Npgsql;

namespace LeakeyBid.Infrastructure.Repositories.Approvals;

public sealed class ApprovalRepository(NpgsqlDataSource dataSource) : IApprovalRepository
{
    public async Task<Guid> CreateAsync(CreateApprovalCommand command, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var tx = await connection.BeginTransactionAsync(cancellationToken);
        await using var actor = new NpgsqlCommand("select set_config('app.actor_id', @actor, true)", connection, tx);
        actor.Parameters.AddWithValue(command.RequestedBy.ToString()); await actor.ExecuteNonQueryAsync(cancellationToken);
        const string sql = "insert into lb.approval_requests(type, subject_type, subject_id, payload_before, payload_after, reason, requested_by, requested_at, required_approvals, status, expires_at) select @Type, @SubjectType, @SubjectId, cast(@Before as jsonb), cast(@After as jsonb), @Reason, @RequestedBy, now(), required_approvals, 'pending', now() + make_interval(hours => coalesce(max_age_hours, 24)) from lb.approval_types where code = @Type returning id";
        var id = await connection.ExecuteScalarAsync<Guid>(new CommandDefinition(sql, new { command.Type, command.SubjectType, command.SubjectId, Before = JsonSerializer.Serialize(command.Before), After = JsonSerializer.Serialize(command.After), command.Reason, command.RequestedBy }, tx, cancellationToken: cancellationToken));
        await tx.CommitAsync(cancellationToken); return id;
    }

    public async Task DecideAsync(DecideApprovalCommand command, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var tx = await connection.BeginTransactionAsync(cancellationToken);
        await using var actor = new NpgsqlCommand("select set_config('app.actor_id', @actor, true)", connection, tx);
        actor.Parameters.AddWithValue(command.ApproverId.ToString()); await actor.ExecuteNonQueryAsync(cancellationToken);
        const string sql = "insert into lb.approval_steps(request_id, step_no, approver_id, decision, note, decided_at) select @RequestId, coalesce(max(step_no), 0) + 1, @ApproverId, @Decision, @Note, now() from lb.approval_steps where request_id = @RequestId; update lb.approval_requests set status = @Decision where id = @RequestId and status = 'pending'";
        await connection.ExecuteAsync(new CommandDefinition(sql, new { command.RequestId, command.ApproverId, command.Decision, command.Note }, tx, cancellationToken: cancellationToken));
        await tx.CommitAsync(cancellationToken);
    }
}
