namespace Application.ContentDecks.AddCard;

public sealed record AddPhraseCardCommand(Guid CallerId, Guid DeckId, string Chunk, string Meaning, IReadOnlyList<string> ExampleSentences);
