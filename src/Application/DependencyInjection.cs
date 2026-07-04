using Application.ContentDecks.AddCard;
using Application.ContentDecks.BrowseLibrary;
using Application.ContentDecks.CreateDeck;
using Application.ContentDecks.RateLimiting;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IWriteRateLimitGuard, SlidingWindowWriteRateLimitGuard>();

        services.AddScoped<CreateDeckHandler>();
        services.AddScoped<BrowseLibraryHandler>();
        services.AddScoped<AddPhraseCardHandler>();
        services.AddScoped<AddQACardHandler>();

        return services;
    }
}
