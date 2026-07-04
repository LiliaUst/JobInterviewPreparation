using Domain.Decks;

namespace Application.ContentDecks.BrowseLibrary;

public sealed class BrowseLibraryHandler
{
    private readonly IDeckRepository _deckRepository;

    public BrowseLibraryHandler(IDeckRepository deckRepository)
    {
        _deckRepository = deckRepository;
    }

    public async Task<IReadOnlyList<DeckSummary>> Handle(BrowseLibraryQuery query, CancellationToken cancellationToken)
    {
        var decks = await _deckRepository.GetLibraryAsync(query.CallerId, query.Category, cancellationToken);

        return [.. decks.Select(d => new DeckSummary(d.Id, d.Category, d.Name, d.IsBuiltIn))];
    }
}
