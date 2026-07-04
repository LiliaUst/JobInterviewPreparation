using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDecksTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE TABLE [dbo].[Decks]
(
    [Id]         UNIQUEIDENTIFIER   NOT NULL,
    [OwnerId]    UNIQUEIDENTIFIER   NULL,
    [Category]   TINYINT            NOT NULL,
    [Name]       NVARCHAR(200)      NOT NULL,
    [IsDeleted]  BIT                NOT NULL CONSTRAINT [DF_Decks_IsDeleted] DEFAULT (0),
    [DeletedAt]  DATETIME2(3)       NULL,
    [CreatedAt]  DATETIME2(3)       NOT NULL CONSTRAINT [DF_Decks_CreatedAt] DEFAULT (SYSUTCDATETIME()),
    [UpdatedAt]  DATETIME2(3)       NOT NULL CONSTRAINT [DF_Decks_UpdatedAt] DEFAULT (SYSUTCDATETIME()),
    [RowVersion] ROWVERSION         NOT NULL,
    CONSTRAINT [PK_Decks] PRIMARY KEY CLUSTERED ([Id])
);

CREATE INDEX [IX_Decks_OwnerId] ON [dbo].[Decks] ([OwnerId]);
CREATE INDEX [IX_Decks_Category] ON [dbo].[Decks] ([Category]);
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DROP INDEX [IX_Decks_Category] ON [dbo].[Decks];
DROP INDEX [IX_Decks_OwnerId] ON [dbo].[Decks];
DROP TABLE [dbo].[Decks];
");
        }
    }
}
