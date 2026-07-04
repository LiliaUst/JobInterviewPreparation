---
id: T1
title: "Promote staged Deck/Card migrations to live EF Core migrations"
layer: "migration"
deps: []
acs: []
files_hint: ["docs/features/content-decks/migrations/01_create_decks.up.sql", "docs/features/content-decks/migrations/01_create_decks.down.sql", "docs/features/content-decks/migrations/02_create_cards.up.sql", "docs/features/content-decks/migrations/02_create_cards.down.sql"]
owner: "Backend Lead"
estimate: "S"
status: "todo"
---

# T1 — Promote staged Deck/Card migrations to live EF Core migrations

## Why

[data-model.md](../data-model.md) staged the `Decks` and `Cards` tables (with `IX_Decks_OwnerId`, `IX_Decks_Category`, `IX_Cards_DeckId`, `IX_Cards_CardType_Tag`) under `docs/features/content-decks/migrations/` rather than the live tree, per the repo's EF Core migration convention (`architecture-map.md` §Conventions).

## What

Promote the staged `01_create_decks.{up,down}.sql` and `02_create_cards.{up,down}.sql` pair into the live EF Core migrations under `src/Infrastructure/` (as generated EF Core Migration classes matching the staged schema), so `dotnet ef database update` applies them against SQL Server.

## Definition of Done

- [ ] The promoted migration applies cleanly against a fresh database and reverts cleanly.
- [ ] The resulting schema matches [data-model.md](../data-model.md) exactly (columns, types, indexes, rowversion).
- [ ] lint + vet clean

## Notes

No seed-data migration is generated here — the curated built-in library is out of scope (spec §3 non-goal, data-model.md's closing note).
