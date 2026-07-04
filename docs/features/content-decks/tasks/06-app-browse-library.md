---
id: T6
title: "Implement the BrowseLibrary use case with category/tag filters"
layer: "app"
deps: ["T3"]
acs: ["AC-09", "AC-11"]
files_hint: ["src/Application/ContentDecks/BrowseLibrary/"]
owner: "Backend Lead"
estimate: "M"
status: "todo"
---

# T6 — Implement the BrowseLibrary use case with category/tag filters

## Why

Derives from [spec AC-09](../spec.md), [AC-11](../spec.md), and [sad §6 Critical flow 1](../sad.md).

## What

Implement the `BrowseLibrary` use case: read curated (owner-less) decks unioned with the caller's owned decks, with cursor pagination, category filtering on `Deck`, and Technical/HR tag filtering on `Card` (using `IX_Cards_CardType_Tag`).

## Definition of Done

- [ ] Integration test: a User with no decks of their own sees the curated built-in decks (AC-09).
- [ ] Integration test: filtering by category returns only matching decks, and filtering Q&A cards by Technical/HR tag returns only matching cards (AC-11).
- [ ] lint + vet clean

## Notes

Read path targets p95 ≤ 200 ms (spec §6 NFR) — rely on `IX_Decks_OwnerId` / `IX_Decks_Category` / `IX_Cards_CardType_Tag` from T1/T3, no additional query-time scan.
