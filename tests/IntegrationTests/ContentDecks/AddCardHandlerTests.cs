using Application.ContentDecks.AddCard;
using Application.ContentDecks.RateLimiting;
using Domain;
using Domain.Cards;
using Domain.Decks;
using Infrastructure.ContentDecks;
using Infrastructure.Persistence;
using Xunit;

namespace IntegrationTests.ContentDecks;

public class AddCardHandlerTests : IClassFixture<LocalDbFixture>
{
    private readonly LocalDbFixture _fixture;

    public AddCardHandlerTests(LocalDbFixture fixture)
    {
        _fixture = fixture;
    }

    private async Task<Deck> SeedOwnedDeckAsync(Guid ownerId)
    {
        var deck = new Deck(Guid.NewGuid(), ownerId, DeckCategory.Behavioral, "Behavioral Prep", DateTimeOffset.UtcNow);

        await using var db = _fixture.CreateContext();
        await db.Decks.AddAsync(deck);
        await db.SaveChangesAsync();

        return deck;
    }

    [Fact]
    public async Task Saves_a_qa_card_with_question_answer_and_tag()
    {
        var ownerId = Guid.NewGuid();
        var deck = await SeedOwnedDeckAsync(ownerId);

        await using var db = _fixture.CreateContext();
        var handler = new AddQACardHandler(new DeckRepository(db), new CardRepository(db), new SlidingWindowWriteRateLimitGuard(), new EfUnitOfWork(db), TimeProvider.System);

        var result = await handler.Handle(
            new AddQACardCommand(ownerId, deck.Id, "Tell me about a conflict you resolved.", "Model answer.", QATag.Hr, ["STAR method"]),
            CancellationToken.None);

        Assert.NotEqual(Guid.Empty, result.CardId);
    }

    [Fact]
    public async Task Rejects_a_phrase_card_without_an_example_sentence()
    {
        var ownerId = Guid.NewGuid();
        var deck = await SeedOwnedDeckAsync(ownerId);

        await using var db = _fixture.CreateContext();
        var handler = new AddPhraseCardHandler(new DeckRepository(db), new CardRepository(db), new SlidingWindowWriteRateLimitGuard(), new EfUnitOfWork(db), TimeProvider.System);

        var ex = await Assert.ThrowsAsync<DomainValidationException>(() => handler.Handle(
            new AddPhraseCardCommand(ownerId, deck.Id, "break the ice", "start a conversation", []),
            CancellationToken.None));

        Assert.Equal("card.missing_example_sentence", ex.Code);
    }

    [Fact]
    public async Task Rejects_a_qa_card_without_a_technical_or_hr_tag()
    {
        var ownerId = Guid.NewGuid();
        var deck = await SeedOwnedDeckAsync(ownerId);

        await using var db = _fixture.CreateContext();
        var handler = new AddQACardHandler(new DeckRepository(db), new CardRepository(db), new SlidingWindowWriteRateLimitGuard(), new EfUnitOfWork(db), TimeProvider.System);

        var ex = await Assert.ThrowsAsync<DomainValidationException>(() => handler.Handle(
            new AddQACardCommand(ownerId, deck.Id, "Tell me about yourself.", "Model answer.", null, null),
            CancellationToken.None));

        Assert.Equal("card.missing_tag", ex.Code);
    }
}
