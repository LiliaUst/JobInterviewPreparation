---
id: T12
title: "Implement the Deck endpoints (list/create/get/edit/delete)"
layer: "ports"
deps: ["T5", "T6", "T9", "T10"]
acs: ["AC-01", "AC-05", "AC-06", "AC-07", "AC-09", "AC-10", "AC-11"]
files_hint: ["src/Api/Decks/"]
owner: "Backend Lead"
estimate: "M"
status: "todo"
---

# T12 — Implement the Deck endpoints (list/create/get/edit/delete)

## Why

Derives from [contracts/openapi.yaml](../contracts/openapi.yaml) `/api/v1/decks` and `/api/v1/decks/{deckId}`.

## What

Implement `GET/POST /api/v1/decks` and `GET/PATCH/DELETE /api/v1/decks/{deckId}` per the contract: `listDecks`, `createDeck`, `getDeck` (with `ETag`), `editDeck` (`If-Match`, `DeckEditResult.forked`), `deleteDeck` — mapping use-case outcomes to ProblemDetails (400/401/403/404/409/412/429).

## Definition of Done

- [ ] Contract test: each operation's request/response matches `contracts/openapi.yaml` exactly (status codes, schemas, headers).
- [ ] Integration test: `editDeck` on a built-in deck returns `forked: true` and a `Deck` payload for the new owned copy (AC-06); on an owned deck it returns `forked: false` (AC-10).
- [ ] Integration test: `deleteDeck` returns 403 for a not-owned or built-in deck (AC-05), 409 when the deck has cards (AC-07).
- [ ] lint + vet clean

## Notes

Wraps T5 (create), T6 (browse), T9 (edit/fork dispatch), T10 (delete) behind the HTTP surface — no business logic lives here beyond request/response mapping and ProblemDetails translation.
