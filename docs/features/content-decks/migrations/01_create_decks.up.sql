-- Staged migration (data-model stage) — NOT in the live migrations/ tree.
-- Promoted by `implement` (as an EF Core Migration against the Infrastructure project,
-- since the repo's live migration tool is EF Core Migrations, not raw SQL — see the
-- data-model audit report for the promotion note).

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
