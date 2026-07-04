---
id: T8
title: "Implement the ForkBuiltInDeck eager deep-copy use case"
layer: "app"
deps: ["T3", "T4"]
acs: ["AC-06"]
files_hint: ["src/Application/ContentDecks/ForkBuiltInDeck/"]
owner: "Backend Lead"
estimate: "M"
status: "todo"
---

# T8 — Implement the ForkBuiltInDeck eager deep-copy use case

## Why

Derives from [spec AC-06](../spec.md), [sad §6 Critical flow 2](../sad.md), and [ADR-0002](../adr/0002-eager-deep-copy-fork-on-edit.md).

## What

Implement `ForkBuiltInDeck`: given a built-in (owner-less) deck and an edit, deep-copy the deck and all its cards into a new deck stamped with the caller as owner, apply the edit to the copy, and persist deck + all cards in one transaction — the shared original is never mutated.

## Definition of Done

- [ ] Integration test: editing a card in an unforked built-in deck creates a new owned deck that is a full, independent copy of the deck and all its cards (AC-06).
- [ ] Integration test: the built-in original row and its cards are byte-for-byte unchanged after the fork (QG-1).
- [ ] Integration test: the fork + edit commits as a single transaction (partial failure leaves no orphaned copy).
- [ ] lint + vet clean

## Notes

Applies the T4 rate-limit guard — a fork counts as a create against the shared 60/min counter (spec §6.1, ADR-0005). Accepted debt: no provenance link back to the source built-in deck ([sad §11](../sad.md)).
