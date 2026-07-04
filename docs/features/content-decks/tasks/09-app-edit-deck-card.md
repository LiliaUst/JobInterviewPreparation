---
id: T9
title: "Implement EditDeck / EditCard use cases with ownership + concurrency"
layer: "app"
deps: ["T3", "T4", "T8"]
acs: ["AC-05", "AC-10"]
files_hint: ["src/Application/ContentDecks/EditDeck/", "src/Application/ContentDecks/EditCard/"]
owner: "Backend Lead"
estimate: "M"
status: "todo"
---

# T9 — Implement EditDeck / EditCard use cases with ownership + concurrency

## Why

Derives from [spec AC-05](../spec.md) (edit denial), [AC-10](../spec.md), [sad §6 Critical flow 6](../sad.md), and [ADR-0008](../adr/0008-optimistic-concurrency-token-on-edits.md).

## What

Implement `EditDeck` / `EditCard`: load the target + owner, deny the edit if the caller doesn't own it, route to T8's `ForkBuiltInDeck` when the target is a built-in (null-owner) deck, otherwise save in place guarded by the `row_version` optimistic-concurrency token.

## Definition of Done

- [ ] Integration test: a non-owner's edit attempt is denied with the AC-05 permission message.
- [ ] Integration test: an owner editing their own (or previously-forked) deck/card saves in place with no further fork (AC-10).
- [ ] Integration test: a stale `row_version` on the edit request is rejected (concurrency conflict).
- [ ] lint + vet clean

## Notes

This is the dispatcher between "in-place save" (AC-10) and "fork" (AC-06, via T8) — the fork branch is T8's concern, this task only decides which branch to take and owns the in-place path.
