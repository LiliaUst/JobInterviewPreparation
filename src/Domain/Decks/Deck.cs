namespace Domain.Decks;

public sealed class Deck
{
    private readonly List<Cards.Card> _cards = [];

    public Guid Id { get; }
    public Guid? OwnerId { get; private set; }
    public DeckCategory Category { get; private set; }
    public string Name { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTimeOffset? DeletedAt { get; private set; }
    public DateTimeOffset CreatedAt { get; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    public IReadOnlyList<Cards.Card> Cards => _cards;

    public bool IsBuiltIn => OwnerId is null;

    public Deck(Guid id, Guid? ownerId, DeckCategory category, string name, DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainValidationException("deck.missing_name", "A deck requires a name.");
        }

        Id = id;
        OwnerId = ownerId;
        Category = category;
        Name = name;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
    }

    public void Rename(string name, DateTimeOffset updatedAt)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainValidationException("deck.missing_name", "A deck requires a name.");
        }

        Name = name;
        UpdatedAt = updatedAt;
    }

    public void Recategorize(DeckCategory category, DateTimeOffset updatedAt)
    {
        Category = category;
        UpdatedAt = updatedAt;
    }

    public void AddCard(Cards.Card card)
    {
        _cards.Add(card);
    }

    public void SoftDelete(DateTimeOffset deletedAt)
    {
        IsDeleted = true;
        DeletedAt = deletedAt;
    }
}
