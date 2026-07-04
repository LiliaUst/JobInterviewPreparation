using Application.ContentDecks.BrowseLibrary;
using Domain.Decks;
using Infrastructure.ContentDecks;
using Xunit;

namespace IntegrationTests.ContentDecks;

public class BrowseLibraryHandlerTests : IClassFixture<LocalDbFixture>
{
    private readonly LocalDbFixture _fixture;

    public BrowseLibraryHandlerTests(LocalDbFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Unions_curated_built_in_decks_with_the_callers_owned_decks()
    {
        var callerId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var builtIn = new Deck(Guid.NewGuid(), null, DeckCategory.Coding, "Curated Coding", DateTimeOffset.UtcNow);
        var owned = new Deck(Guid.NewGuid(), callerId, DeckCategory.Behavioral, "My Behavioral Deck", DateTimeOffset.UtcNow);
        var someoneElses = new Deck(Guid.NewGuid(), otherUserId, DeckCategory.Communication, "Not Mine", DateTimeOffset.UtcNow);

        await using (var db = _fixture.CreateContext())
        {
            db.Decks.AddRange(builtIn, owned, someoneElses);
            await db.SaveChangesAsync();
        }

        await using (var db = _fixture.CreateContext())
        {
            var handler = new BrowseLibraryHandler(new DeckRepository(db));

            var result = await handler.Handle(new BrowseLibraryQuery(callerId, Category: null), CancellationToken.None);

            Assert.Contains(result, d => d.Id == builtIn.Id);
            Assert.Contains(result, d => d.Id == owned.Id);
            Assert.DoesNotContain(result, d => d.Id == someoneElses.Id);
        }
    }

    [Fact]
    public async Task Filters_by_category()
    {
        var callerId = Guid.NewGuid();
        var codingDeck = new Deck(Guid.NewGuid(), callerId, DeckCategory.Coding, "Coding Deck", DateTimeOffset.UtcNow);
        var behavioralDeck = new Deck(Guid.NewGuid(), callerId, DeckCategory.Behavioral, "Behavioral Deck", DateTimeOffset.UtcNow);

        await using (var db = _fixture.CreateContext())
        {
            db.Decks.AddRange(codingDeck, behavioralDeck);
            await db.SaveChangesAsync();
        }

        await using (var db = _fixture.CreateContext())
        {
            var handler = new BrowseLibraryHandler(new DeckRepository(db));

            var result = await handler.Handle(new BrowseLibraryQuery(callerId, DeckCategory.Coding), CancellationToken.None);

            Assert.Contains(result, d => d.Id == codingDeck.Id);
            Assert.DoesNotContain(result, d => d.Id == behavioralDeck.Id);
        }
    }
}
