using Application.Common.Exceptions;
using Application.ContentDecks.RateLimiting;
using Domain;
using Domain.Cards;
using Domain.Decks;

namespace Application.ContentDecks.AddCard;

public sealed class AddPhraseCardHandler
{
    private readonly IDeckRepository _deckRepository;
    private readonly ICardRepository _cardRepository;
    private readonly IWriteRateLimitGuard _rateLimitGuard;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public AddPhraseCardHandler(IDeckRepository deckRepository, ICardRepository cardRepository, IWriteRateLimitGuard rateLimitGuard, IUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _deckRepository = deckRepository;
        _cardRepository = cardRepository;
        _rateLimitGuard = rateLimitGuard;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<AddCardResult> Handle(AddPhraseCardCommand command, CancellationToken cancellationToken)
    {
        await DeckOwnershipGuard.LoadOwnedDeckAsync(_deckRepository, command.DeckId, command.CallerId, cancellationToken);

        var now = _timeProvider.GetUtcNow();

        if (!_rateLimitGuard.TryConsume(command.CallerId, now))
        {
            throw new RateLimitExceededException("Slow down — you're creating content too quickly.");
        }

        var card = new PhraseCard(Guid.CreateVersion7(), command.DeckId, command.Chunk, command.Meaning, command.ExampleSentences, now);

        await _cardRepository.AddAsync(card, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AddCardResult(card.Id);
    }
}
