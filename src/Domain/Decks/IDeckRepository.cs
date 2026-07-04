namespace Domain.Decks;

public interface IDeckRepository
{
    Task<Deck?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Deck>> GetLibraryAsync(Guid callerId, DeckCategory? category, CancellationToken cancellationToken);
    Task AddAsync(Deck deck, CancellationToken cancellationToken);
    void Remove(Deck deck);
}
