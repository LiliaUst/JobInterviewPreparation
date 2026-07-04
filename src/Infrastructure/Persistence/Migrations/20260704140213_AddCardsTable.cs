using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCardsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE TABLE [dbo].[Cards]
(
    [Id]                    UNIQUEIDENTIFIER NOT NULL,
    [DeckId]                UNIQUEIDENTIFIER NOT NULL,
    [CardType]              TINYINT          NOT NULL, -- 0 = Phrase, 1 = QA
    [Chunk]                 NVARCHAR(200)    NULL,      -- Phrase only
    [Meaning]               NVARCHAR(1000)   NULL,      -- Phrase only
    [ExampleSentencesJson]  NVARCHAR(MAX)    NULL,      -- Phrase only, JSON array, domain guarantees >=1 (AC-03)
    [Question]              NVARCHAR(1000)   NULL,      -- QA only
    [ModelAnswer]           NVARCHAR(MAX)    NULL,      -- QA only
    [KeyPhrasesJson]        NVARCHAR(MAX)    NULL,      -- QA only, optional JSON array
    [Tag]                   TINYINT          NULL,      -- QA only: 0 = Technical, 1 = HR (AC-04)
    [IsDeleted]             BIT              NOT NULL CONSTRAINT [DF_Cards_IsDeleted] DEFAULT (0),
    [DeletedAt]             DATETIME2(3)     NULL,
    [CreatedAt]             DATETIME2(3)     NOT NULL CONSTRAINT [DF_Cards_CreatedAt] DEFAULT (SYSUTCDATETIME()),
    [UpdatedAt]             DATETIME2(3)     NOT NULL CONSTRAINT [DF_Cards_UpdatedAt] DEFAULT (SYSUTCDATETIME()),
    [RowVersion]            ROWVERSION       NOT NULL,
    CONSTRAINT [PK_Cards] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [FK_Cards_Decks_DeckId] FOREIGN KEY ([DeckId]) REFERENCES [dbo].[Decks] ([Id])
);

CREATE INDEX [IX_Cards_DeckId] ON [dbo].[Cards] ([DeckId]);
CREATE INDEX [IX_Cards_CardType_Tag] ON [dbo].[Cards] ([CardType], [Tag]) WHERE [CardType] = 1;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DROP INDEX [IX_Cards_CardType_Tag] ON [dbo].[Cards];
DROP INDEX [IX_Cards_DeckId] ON [dbo].[Cards];
DROP TABLE [dbo].[Cards];
");
        }
    }
}
