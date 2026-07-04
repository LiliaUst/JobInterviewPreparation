---
id: T5
title: "Implement the CreateDeck use case"
layer: "app"
deps: ["T3", "T4"]
acs: ["AC-01"]
files_hint: ["src/Application/ContentDecks/CreateDeck/"]
owner: "Backend Lead"
estimate: "S"
status: "todo"
---

# T5 — Implement the CreateDeck use case

## Why

Derives from [spec AC-01](../spec.md) and [sad §6 Critical flow 3](../sad.md).

## What

Implement the `CreateDeck` use case: validate name + category, apply the T4 rate-limit guard, persist the deck stamped with the caller as owner via `IDeckRepository`.

## Definition of Done

- [ ] Integration test: an authenticated User with no decks yet creates a deck with a name and a predefined category, and it is recorded and owned by that User (AC-01).
- [ ] Integration test: the rate-limit guard rejects a create once the shared counter is exhausted.
- [ ] lint + vet clean

## Notes

Shares the rate-limit guard (T4) with T7 (AddCard) and T8 (ForkBuiltInDeck) — same shared counter, per ADR-0005.
