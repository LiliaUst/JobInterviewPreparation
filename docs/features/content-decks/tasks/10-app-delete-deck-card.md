---
id: T10
title: "Implement DeleteDeck / DeleteCard use cases with delete guards"
layer: "app"
deps: ["T3"]
acs: ["AC-05", "AC-07"]
files_hint: ["src/Application/ContentDecks/DeleteDeck/", "src/Application/ContentDecks/DeleteCard/"]
owner: "Backend Lead"
estimate: "S"
status: "todo"
---

# T10 — Implement DeleteDeck / DeleteCard use cases with delete guards

## Why

Derives from [spec AC-05](../spec.md) (delete denial, incl. built-in), [AC-07](../spec.md), and [sad §6 Critical flow 7](../sad.md).

## What

Implement `DeleteDeck` / `DeleteCard`: deny deletion of a deck/card the caller doesn't own, deny deletion of any built-in deck outright, block deleting an owned deck that still has cards (AC-07), otherwise remove the row.

## Definition of Done

- [ ] Integration test: deleting another User's deck, or any built-in deck, is denied (AC-05).
- [ ] Integration test: deleting an owned deck that still has cards is blocked with the AC-07 message.
- [ ] Integration test: deleting an owned, empty deck (or an owned card) succeeds.
- [ ] lint + vet clean

## Notes

This card-count guard (AC-07) does not apply to the system-driven cleanup in T11 (AC-08), which removes an account's decks/cards regardless of card count.
