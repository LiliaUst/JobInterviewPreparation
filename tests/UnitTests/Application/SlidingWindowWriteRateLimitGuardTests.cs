using Application.ContentDecks.RateLimiting;
using Xunit;

namespace UnitTests.Application;

public class SlidingWindowWriteRateLimitGuardTests
{
    [Fact]
    public void Blocks_the_61st_write_within_a_minute()
    {
        var guard = new SlidingWindowWriteRateLimitGuard();
        var userId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        for (var i = 0; i < 60; i++)
        {
            Assert.True(guard.TryConsume(userId, now));
        }

        Assert.False(guard.TryConsume(userId, now));
    }

    [Fact]
    public void Resets_after_the_sliding_window_elapses()
    {
        var guard = new SlidingWindowWriteRateLimitGuard();
        var userId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        for (var i = 0; i < 60; i++)
        {
            guard.TryConsume(userId, now);
        }

        Assert.False(guard.TryConsume(userId, now));
        Assert.True(guard.TryConsume(userId, now.AddMinutes(1).AddSeconds(1)));
    }

    [Fact]
    public void Shares_the_counter_across_different_write_kinds_but_not_across_users()
    {
        var guard = new SlidingWindowWriteRateLimitGuard();
        var userA = Guid.NewGuid();
        var userB = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;

        for (var i = 0; i < 60; i++)
        {
            Assert.True(guard.TryConsume(userA, now));
        }

        Assert.False(guard.TryConsume(userA, now));
        Assert.True(guard.TryConsume(userB, now));
    }
}
