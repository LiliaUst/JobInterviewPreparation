using Domain.Decks;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.ContentDecks;

public class DeckRepository : IDeckRepository
{
    private readonly AppDbContext _db;

    public DeckRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<Deck?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _db.Decks.Include(d => d.Cards).FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Deck>> GetLibraryAsync(Guid callerId, DeckCategory? category, CancellationToken cancellationToken)
    {
        var query = _db.Decks.Where(d => d.OwnerId == null || d.OwnerId == callerId);

        if (category is not null)
        {
            query = query.Where(d => d.Category == category);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Deck deck, CancellationToken cancellationToken)
    {
        await _db.Decks.AddAsync(deck, cancellationToken);
    }

    public void Remove(Deck deck)
    {
        _db.Decks.Remove(deck);
    }
}
