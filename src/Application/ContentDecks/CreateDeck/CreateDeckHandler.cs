using Application.Common.Exceptions;
using Application.ContentDecks.RateLimiting;
using Domain;
using Domain.Decks;

namespace Application.ContentDecks.CreateDeck;

public sealed class CreateDeckHandler
{
    private readonly IDeckRepository _deckRepository;
    private readonly IWriteRateLimitGuard _rateLimitGuard;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public CreateDeckHandler(IDeckRepository deckRepository, IWriteRateLimitGuard rateLimitGuard, IUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _deckRepository = deckRepository;
        _rateLimitGuard = rateLimitGuard;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<CreateDeckResult> Handle(CreateDeckCommand command, CancellationToken cancellationToken)
    {
        var now = _timeProvider.GetUtcNow();

        if (!_rateLimitGuard.TryConsume(command.CallerId, now))
        {
            throw new RateLimitExceededException("Slow down — you're creating content too quickly.");
        }

        var deck = new Deck(Guid.CreateVersion7(), command.CallerId, command.Category, command.Name, now);

        await _deckRepository.AddAsync(deck, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateDeckResult(deck.Id);
    }
}
