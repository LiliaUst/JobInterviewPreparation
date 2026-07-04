using Domain.Decks;

namespace Application.ContentDecks.BrowseLibrary;

public sealed record BrowseLibraryQuery(Guid CallerId, DeckCategory? Category);
