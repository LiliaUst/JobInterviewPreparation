using System.Text.Json;
using Domain.Cards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.ContentDecks.Persistence;

public class CardConfiguration : IEntityTypeConfiguration<Card>
{
    public void Configure(EntityTypeBuilder<Card> builder)
    {
        builder.ToTable("Cards");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(c => c.DeckId).HasColumnName("DeckId");
        builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
        builder.Property(c => c.DeletedAt).HasColumnName("DeletedAt").HasConversion<NullableDateTimeOffsetToUtcConverter>();
        builder.Property(c => c.CreatedAt).HasColumnName("CreatedAt").HasConversion<DateTimeOffsetToUtcConverter>();
        builder.Property(c => c.UpdatedAt).HasColumnName("UpdatedAt").HasConversion<DateTimeOffsetToUtcConverter>();
        builder.Property(c => c.RowVersion).HasColumnName("RowVersion").IsRowVersion();

        builder.Property<CardType>("CardTypeDiscriminator").HasColumnName("CardType").HasConversion<byte>();

        builder.HasDiscriminator<CardType>("CardTypeDiscriminator")
            .HasValue<PhraseCard>(CardType.Phrase)
            .HasValue<QACard>(CardType.QA);

        builder.HasIndex(c => c.DeckId).HasDatabaseName("IX_Cards_DeckId");

        builder.HasQueryFilter(c => !c.IsDeleted);
    }
}

public class PhraseCardConfiguration : IEntityTypeConfiguration<PhraseCard>
{
    public void Configure(EntityTypeBuilder<PhraseCard> builder)
    {
        var stringListComparer = new ValueComparer<List<string>>(
            (a, b) => (a ?? new()).SequenceEqual(b ?? new()),
            v => v.Aggregate(0, (hash, s) => HashCode.Combine(hash, s.GetHashCode())),
            v => v.ToList());

        builder.Property(c => c.Chunk).HasColumnName("Chunk").HasMaxLength(200);
        builder.Property(c => c.Meaning).HasColumnName("Meaning").HasMaxLength(1000);

        builder.Property<List<string>>("_exampleSentences")
            .HasColumnName("ExampleSentencesJson")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new())
            .Metadata.SetValueComparer(stringListComparer);
    }
}

public class QACardConfiguration : IEntityTypeConfiguration<QACard>
{
    public void Configure(EntityTypeBuilder<QACard> builder)
    {
        var stringListComparer = new ValueComparer<List<string>>(
            (a, b) => (a ?? new()).SequenceEqual(b ?? new()),
            v => v.Aggregate(0, (hash, s) => HashCode.Combine(hash, s.GetHashCode())),
            v => v.ToList());

        builder.Property(c => c.Question).HasColumnName("Question").HasMaxLength(1000);
        builder.Property(c => c.ModelAnswer).HasColumnName("ModelAnswer");
        builder.Property(c => c.Tag).HasColumnName("Tag").HasConversion<byte>();

        builder.Property<List<string>>("_keyPhrases")
            .HasColumnName("KeyPhrasesJson")
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new())
            .Metadata.SetValueComparer(stringListComparer);
    }
}
