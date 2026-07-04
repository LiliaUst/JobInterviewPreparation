namespace Application.ContentDecks.RateLimiting;

public interface IWriteRateLimitGuard
{
    bool TryConsume(Guid userId, DateTimeOffset now);
}
