using Domain;
using Domain.Cards;
using Xunit;

namespace UnitTests.Domain;

public class PhraseCardTests
{
    [Fact]
    public void Rejects_zero_example_sentences()
    {
        var ex = Assert.Throws<DomainValidationException>(() =>
            new PhraseCard(Guid.NewGuid(), Guid.NewGuid(), "break the ice", "to start a conversation", [], DateTimeOffset.UtcNow));

        Assert.Equal("card.missing_example_sentence", ex.Code);
    }

    [Fact]
    public void Accepts_at_least_one_example_sentence()
    {
        var card = new PhraseCard(Guid.NewGuid(), Guid.NewGuid(), "break the ice", "to start a conversation", ["She broke the ice with a joke."], DateTimeOffset.UtcNow);

        Assert.Single(card.ExampleSentences);
    }
}
