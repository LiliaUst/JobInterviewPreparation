---
id: T3
title: "Implement EF Core table-per-hierarchy mapping and repositories"
layer: "infra"
deps: ["T1", "T2"]
acs: []
files_hint: ["src/Infrastructure/ContentDecks/"]
owner: "Backend Lead"
estimate: "M"
status: "todo"
---

# T3 — Implement EF Core table-per-hierarchy mapping and repositories

## Why

Derives from [sad §5](../sad.md) (`src/Infrastructure/ContentDecks/` — EF Core TPH card mapping, repository impls) and [ADR-0006](../adr/0006-soft-delete-anonymize-on-account-deletion.md) (global query filter).

## What

Implement the EF Core `DbContext` mapping for `Deck`/`Card` (TPH discriminator on `CardType`, per [ADR-0001](../adr/0001-table-per-hierarchy-card-model.md)), the `IDeckRepository` / `ICardRepository` implementations against the T1 schema, and the `is_deleted = 0` global query filter on both entities.

## Definition of Done

- [ ] Integration test (Testcontainers SQL Server): a Phrase card and a Q&A card round-trip through the repository with their subtype-specific columns intact.
- [ ] Integration test: a soft-deleted (`is_deleted = 1`) deck/card is excluded from every repository read via the global query filter.
- [ ] lint + vet clean

## Notes

Shares no `files_hint` with T2 — the ports stay in `src/Domain/`, only the implementations live here.
