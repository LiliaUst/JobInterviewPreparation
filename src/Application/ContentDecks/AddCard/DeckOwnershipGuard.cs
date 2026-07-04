using Application.Common.Exceptions;
using Domain.Decks;

namespace Application.ContentDecks.AddCard;

internal static class DeckOwnershipGuard
{
    public static async Task<Deck> LoadOwnedDeckAsync(IDeckRepository deckRepository, Guid deckId, Guid callerId, CancellationToken cancellationToken)
    {
        var deck = await deckRepository.GetByIdAsync(deckId, cancellationToken)
            ?? throw new NotFoundException("Deck not found.");

        if (deck.OwnerId != callerId)
        {
            throw new ForbiddenException("You don't have permission to modify that deck.");
        }

        return deck;
    }
}
