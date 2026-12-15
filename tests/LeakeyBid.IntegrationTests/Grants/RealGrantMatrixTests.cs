using Npgsql;
using Xunit;

[Collection("grant-matrix")]
public sealed class RealGrantMatrixTests(GrantMatrixFixture fixture)
{
    [Fact]
    public async Task App_can_execute_bid_but_not_worker_payment_callback()
    {
        Assert.True(await HasPrivilegeAsync("leakeybid_app", "lb.place_bid(uuid, uuid, numeric, text, timestamp with time zone, inet, text, uuid, boolean)"));
        Assert.False(await HasPrivilegeAsync("leakeybid_app", "lb.confirm_mpesa(uuid, text, text, text, numeric, jsonb)"));
    }

    [Fact]
    public async Task Nobody_can_execute_internal_money_allocator()
    {
        foreach (var role in new[] { "leakeybid_app", "leakeybid_backoffice", "leakeybid_worker", "leakeybid_reporting", "leakeybid_auditor" })
            Assert.False(await HasPrivilegeAsync(role, "lb.allocate(text, text, uuid, uuid, text, uuid, text, uuid, uuid, numeric)"));
    }

    private async Task<bool> HasPrivilegeAsync(string role, string signature)
    {
        var builder = new NpgsqlConnectionStringBuilder(fixture.ConnectionString) { Username = role, Password = $"dev-{role}-password" };
        await using var connection = new NpgsqlConnection(builder.ConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand("select has_function_privilege(current_user, @signature, 'execute')", connection);
        command.Parameters.AddWithValue("signature", signature);
        return (bool)(await command.ExecuteScalarAsync() ?? false);
    }
}
