using Domain.Decks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.ContentDecks.Persistence;

public class DeckConfiguration : IEntityTypeConfiguration<Deck>
{
    public void Configure(EntityTypeBuilder<Deck> builder)
    {
        builder.ToTable("Decks");
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id).ValueGeneratedNever();
        builder.Property(d => d.OwnerId).HasColumnName("OwnerId");
        builder.Property(d => d.Category).HasColumnName("Category").HasConversion<byte>();
        builder.Property(d => d.Name).HasColumnName("Name").HasMaxLength(200).IsRequired();
        builder.Property(d => d.IsDeleted).HasColumnName("IsDeleted");
        builder.Property(d => d.DeletedAt).HasColumnName("DeletedAt").HasConversion<NullableDateTimeOffsetToUtcConverter>();
        builder.Property(d => d.CreatedAt).HasColumnName("CreatedAt").HasConversion<DateTimeOffsetToUtcConverter>();
        builder.Property(d => d.UpdatedAt).HasColumnName("UpdatedAt").HasConversion<DateTimeOffsetToUtcConverter>();
        builder.Property(d => d.RowVersion).HasColumnName("RowVersion").IsRowVersion();

        builder.HasMany(d => d.Cards)
            .WithOne()
            .HasForeignKey(c => c.DeckId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Navigation(d => d.Cards).UsePropertyAccessMode(PropertyAccessMode.Field).HasField("_cards");

        builder.HasIndex(d => d.OwnerId).HasDatabaseName("IX_Decks_OwnerId");
        builder.HasIndex(d => d.Category).HasDatabaseName("IX_Decks_Category");

        builder.HasQueryFilter(d => !d.IsDeleted);
    }
}
