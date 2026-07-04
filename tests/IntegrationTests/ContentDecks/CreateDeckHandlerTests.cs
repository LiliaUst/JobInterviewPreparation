using Application.ContentDecks.CreateDeck;
using Application.ContentDecks.RateLimiting;
using Domain.Decks;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace IntegrationTests.ContentDecks;

public class CreateDeckHandlerTests : IClassFixture<LocalDbFixture>
{
    private readonly LocalDbFixture _fixture;

    public CreateDeckHandlerTests(LocalDbFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Creates_a_deck_owned_by_the_caller()
    {
        var callerId = Guid.NewGuid();

        await using (var db = _fixture.CreateContext())
        {
            var handler = new CreateDeckHandler(
                new Infrastructure.ContentDecks.DeckRepository(db),
                new SlidingWindowWriteRateLimitGuard(),
                new EfUnitOfWork(db),
                TimeProvider.System);

            var result = await handler.Handle(new CreateDeckCommand(callerId, "System Design Basics", DeckCategory.SystemDesign), CancellationToken.None);

            Assert.NotEqual(Guid.Empty, result.DeckId);
        }

        await using (var verifyDb = _fixture.CreateContext())
        {
            var deck = await verifyDb.Decks.SingleAsync(d => d.OwnerId == callerId);

            Assert.Equal(callerId, deck.OwnerId);
            Assert.Equal("System Design Basics", deck.Name);
        }
    }
}
