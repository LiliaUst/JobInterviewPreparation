using Application.ContentDecks.RateLimiting;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IWriteRateLimitGuard, SlidingWindowWriteRateLimitGuard>();

        return services;
    }
}
