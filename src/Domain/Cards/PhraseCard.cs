using Domain;

namespace Domain.Cards;

public sealed class PhraseCard : Card
{
    private List<string> _exampleSentences = [];

    public override CardType CardType => CardType.Phrase;
    public string Chunk { get; private set; } = string.Empty;
    public string Meaning { get; private set; } = string.Empty;
    public IReadOnlyList<string> ExampleSentences => _exampleSentences;

    private PhraseCard()
    {
    }

    public PhraseCard(Guid id, Guid deckId, string chunk, string meaning, IReadOnlyList<string> exampleSentences, DateTimeOffset createdAt)
        : base(id, deckId, createdAt)
    {
        if (exampleSentences is null || exampleSentences.Count == 0)
        {
            throw new DomainValidationException(
                "card.missing_example_sentence",
                "A phrase card requires at least one example sentence.");
        }

        Chunk = chunk;
        Meaning = meaning;
        _exampleSentences = [.. exampleSentences];
    }
}
