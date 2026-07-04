using Domain.Cards;
using Domain.Decks;
using Xunit;

namespace IntegrationTests.ContentDecks;

public class CardMappingTests : IClassFixture<LocalDbFixture>
{
    private readonly LocalDbFixture _fixture;

    public CardMappingTests(LocalDbFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Round_trips_phrase_and_qa_cards_via_table_per_hierarchy()
    {
        var deck = new Deck(Guid.NewGuid(), Guid.NewGuid(), DeckCategory.Coding, "Sorting", DateTimeOffset.UtcNow);
        var phraseCard = new PhraseCard(Guid.NewGuid(), deck.Id, "break the ice", "start a conversation", ["She broke the ice."], DateTimeOffset.UtcNow);
        var qaCard = new QACard(Guid.NewGuid(), deck.Id, "Tell me about yourself.", "Answer.", QATag.Hr, ["confidence"], DateTimeOffset.UtcNow);

        await using (var db = _fixture.CreateContext())
        {
            await db.Decks.AddAsync(deck);
            await db.Cards.AddAsync(phraseCard);
            await db.Cards.AddAsync(qaCard);
            await db.SaveChangesAsync();
        }

        await using (var db = _fixture.CreateContext())
        {
            var loadedPhrase = Assert.IsType<PhraseCard>(await db.Cards.FindAsync(phraseCard.Id));
            Assert.Equal("break the ice", loadedPhrase.Chunk);
            Assert.Equal(["She broke the ice."], loadedPhrase.ExampleSentences);

            var loadedQa = Assert.IsType<QACard>(await db.Cards.FindAsync(qaCard.Id));
            Assert.Equal(QATag.Hr, loadedQa.Tag);
            Assert.Equal(["confidence"], loadedQa.KeyPhrases);
        }
    }

    [Fact]
    public async Task Global_query_filter_excludes_soft_deleted_rows()
    {
        var deck = new Deck(Guid.NewGuid(), Guid.NewGuid(), DeckCategory.Behavioral, "Leadership", DateTimeOffset.UtcNow);
        var card = new PhraseCard(Guid.NewGuid(), deck.Id, "team player", "works well with others", ["He is a team player."], DateTimeOffset.UtcNow);

        await using (var db = _fixture.CreateContext())
        {
            await db.Decks.AddAsync(deck);
            await db.Cards.AddAsync(card);
            await db.SaveChangesAsync();
        }

        await using (var db = _fixture.CreateContext())
        {
            var trackedDeck = await db.Decks.FindAsync(deck.Id);
            var trackedCard = await db.Cards.FindAsync(card.Id);
            trackedDeck!.SoftDelete(DateTimeOffset.UtcNow);
            trackedCard!.SoftDelete(DateTimeOffset.UtcNow);
            await db.SaveChangesAsync();
        }

        await using (var db = _fixture.CreateContext())
        {
            Assert.Null(await db.Decks.FindAsync(deck.Id));
            Assert.Null(await db.Cards.FindAsync(card.Id));
        }
    }
}
