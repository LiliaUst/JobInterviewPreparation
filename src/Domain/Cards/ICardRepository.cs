namespace Domain.Cards;

public interface ICardRepository
{
    Task<Card?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Card>> GetByDeckIdAsync(Guid deckId, QATag? tag, CancellationToken cancellationToken);
    Task AddAsync(Card card, CancellationToken cancellationToken);
    void Remove(Card card);
}
