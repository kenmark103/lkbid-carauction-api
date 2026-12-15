using LeakeyBid.Application.Infrastructure;
using Xunit;

public sealed class InfrastructureTests
{
    [Fact]
    public void If_match_round_trips_row_version()
    {
        var version = Concurrency.ParseIfMatch(ApiRequestExtensions.ToEtag(7));
        Assert.Equal(7, version);
        Assert.True(Concurrency.Matches(version, 7));
    }

    [Fact]
    public void If_match_rejects_missing_or_invalid_values()
    {
        Assert.Throws<InvalidOperationException>(() => Concurrency.ParseIfMatch(null));
        Assert.Throws<InvalidOperationException>(() => Concurrency.ParseIfMatch("not-a-version"));
    }
}
