using Domain.Cards;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.ContentDecks;

public class CardRepository : ICardRepository
{
    private readonly AppDbContext _db;

    public CardRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<Card?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _db.Cards.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Card>> GetByDeckIdAsync(Guid deckId, QATag? tag, CancellationToken cancellationToken)
    {
        var query = _db.Cards.Where(c => c.DeckId == deckId);

        if (tag is not null)
        {
            query = query.Where(c => c is QACard && ((QACard)c).Tag == tag);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Card card, CancellationToken cancellationToken)
    {
        await _db.Cards.AddAsync(card, cancellationToken);
    }

    public void Remove(Card card)
    {
        _db.Cards.Remove(card);
    }
}
