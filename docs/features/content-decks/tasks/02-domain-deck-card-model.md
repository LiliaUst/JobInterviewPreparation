---
id: T2
title: "Model Deck/Card domain entities, enums, and subtype invariants"
layer: "domain"
deps: []
acs: ["AC-03", "AC-04"]
files_hint: ["src/Domain/"]
owner: "Backend Lead"
estimate: "M"
status: "todo"
---

# T2 — Model Deck/Card domain entities, enums, and subtype invariants

## Why

[sad §5](../sad.md) fixes one table-per-hierarchy card model ([ADR-0001](../adr/0001-table-per-hierarchy-card-model.md)); the subtype invariants live in the domain layer, not the DB (data-model.md's stated trade-off).

## What

Implement `Deck`, `Card`, `PhraseCard`, `QACard` entities, the `CardType` / `InterviewTag` / `DeckCategory` enums ([ADR-0007](../adr/0007-fixed-application-enum-deck-categories.md)), the ownership + subtype guard clauses, and the `IDeckRepository` / `ICardRepository` ports, under `src/Domain/`.

## Definition of Done

- [ ] Unit test: a `PhraseCard` with zero example sentences is rejected (AC-03).
- [ ] Unit test: a `QACard` saved without a Technical/HR tag is rejected (AC-04).
- [ ] `IDeckRepository` / `ICardRepository` ports compile against the entities with no infra dependency.
- [ ] lint + vet clean

## Notes

Use the test fixtures named in [data-model.md](../data-model.md) (`NewDeck`, `NewPhraseCard`, `NewQACard`) as the shape for these entities' constructors/builders.
