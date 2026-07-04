using Domain.Decks;

namespace Application.ContentDecks.CreateDeck;

public sealed record CreateDeckCommand(Guid CallerId, string Name, DeckCategory Category);
