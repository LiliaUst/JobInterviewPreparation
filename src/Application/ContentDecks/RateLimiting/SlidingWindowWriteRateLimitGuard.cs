using System.Collections.Concurrent;

namespace Application.ContentDecks.RateLimiting;

/// <summary>
/// Shared per-user sliding-window limiter covering deck-create + card-create + fork
/// (ADR-0005) — one counter per user across all three write operations.
/// </summary>
public sealed class SlidingWindowWriteRateLimitGuard : IWriteRateLimitGuard
{
    private const int LimitPerWindow = 60;
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    private readonly ConcurrentDictionary<Guid, Queue<DateTimeOffset>> _writesByUser = new();

    public bool TryConsume(Guid userId, DateTimeOffset now)
    {
        var writes = _writesByUser.GetOrAdd(userId, _ => new Queue<DateTimeOffset>());

        lock (writes)
        {
            while (writes.Count > 0 && now - writes.Peek() >= Window)
            {
                writes.Dequeue();
            }

            if (writes.Count >= LimitPerWindow)
            {
                return false;
            }

            writes.Enqueue(now);
            return true;
        }
    }
}
