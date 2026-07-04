using Domain.Decks;

namespace Application.ContentDecks.BrowseLibrary;

public sealed record DeckSummary(Guid Id, DeckCategory Category, string Name, bool IsBuiltIn);
