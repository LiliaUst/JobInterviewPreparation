namespace Domain.Cards;

public abstract class Card
{
    public Guid Id { get; private set; }
    public Guid DeckId { get; private set; }
    public abstract CardType CardType { get; }
    public bool IsDeleted { get; private set; }
    public DateTimeOffset? DeletedAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; protected set; }
    public byte[] RowVersion { get; private set; } = [];

    protected Card()
    {
    }

    protected Card(Guid id, Guid deckId, DateTimeOffset createdAt)
    {
        Id = id;
        DeckId = deckId;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
    }

    public void SoftDelete(DateTimeOffset deletedAt)
    {
        IsDeleted = true;
        DeletedAt = deletedAt;
    }
}
