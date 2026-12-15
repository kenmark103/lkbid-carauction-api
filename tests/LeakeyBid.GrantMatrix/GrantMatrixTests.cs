using Xunit;

public sealed class GrantMatrixTests
{
    [Fact]
    public void Baseline_contains_all_five_host_roles()
    {
        var sql = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "db", "baseline", "0001_schema.sql"));
        Assert.Contains("leakeybid_app", sql, StringComparison.Ordinal);
        Assert.Contains("leakeybid_backoffice", sql, StringComparison.Ordinal);
        Assert.Contains("leakeybid_worker", sql, StringComparison.Ordinal);
        Assert.Contains("leakeybid_reporting", sql, StringComparison.Ordinal);
        Assert.Contains("leakeybid_auditor", sql, StringComparison.Ordinal);
        Assert.Contains("lb.allocate", sql, StringComparison.Ordinal);
    }
}
