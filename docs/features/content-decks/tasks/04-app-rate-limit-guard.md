---
id: T4
title: "Add the shared per-user sliding-window rate-limit guard"
layer: "app"
deps: []
acs: []
files_hint: ["src/Application/ContentDecks/RateLimiting/"]
owner: "Backend Lead"
estimate: "S"
status: "todo"
---

# T4 — Add the shared per-user sliding-window rate-limit guard

## Why

Derives from [spec §6.1](../spec.md) (60 creates/min per User, one shared counter over deck-create + card-create + fork) and [ADR-0005](../adr/0005-per-user-sliding-window-rate-limit.md).

## What

Implement a per-user sliding-window counter under `src/Application/ContentDecks/RateLimiting/` that `CreateDeck`, `AddCard`, and `ForkBuiltInDeck` share, throwing a rate-limit-exceeded domain error when the 61st write in a minute is attempted.

## Definition of Done

- [ ] Unit test: the 61st write within a rolling minute is blocked.
- [ ] Unit test: the counter resets once the sliding window passes.
- [ ] lint + vet clean

## Notes

[sad §11](../sad.md) accepts this counter is per-instance (in-memory) in v1 — a shared/distributed store is deferred until the API scales beyond one instance; do not build that here.
