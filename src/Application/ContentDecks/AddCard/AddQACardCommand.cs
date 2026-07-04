using Domain.Cards;

namespace Application.ContentDecks.AddCard;

public sealed record AddQACardCommand(Guid CallerId, Guid DeckId, string Question, string ModelAnswer, QATag? Tag, IReadOnlyList<string>? KeyPhrases);
