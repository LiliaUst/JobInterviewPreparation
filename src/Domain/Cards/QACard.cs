using Domain;

namespace Domain.Cards;

public sealed class QACard : Card
{
    private List<string> _keyPhrases = [];

    public override CardType CardType => CardType.QA;
    public string Question { get; private set; } = string.Empty;
    public string ModelAnswer { get; private set; } = string.Empty;
    public IReadOnlyList<string> KeyPhrases => _keyPhrases;
    public QATag Tag { get; private set; }

    private QACard()
    {
    }

    public QACard(Guid id, Guid deckId, string question, string modelAnswer, QATag? tag, IReadOnlyList<string>? keyPhrases, DateTimeOffset createdAt)
        : base(id, deckId, createdAt)
    {
        if (tag is null)
        {
            throw new DomainValidationException(
                "card.missing_tag",
                "Every Q&A card must be tagged Technical or HR.");
        }

        Question = question;
        ModelAnswer = modelAnswer;
        Tag = tag.Value;
        _keyPhrases = keyPhrases is null ? [] : [.. keyPhrases];
    }
}
