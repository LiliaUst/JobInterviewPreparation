---
id: T13
title: "Implement the Card endpoints (list/create/get/edit/delete)"
layer: "ports"
deps: ["T7", "T9", "T10"]
acs: ["AC-02", "AC-03", "AC-04", "AC-05", "AC-06", "AC-10"]
files_hint: ["src/Api/Cards/"]
owner: "Backend Lead"
estimate: "M"
status: "todo"
---

# T13 — Implement the Card endpoints (list/create/get/edit/delete)

## Why

Derives from [contracts/openapi.yaml](../contracts/openapi.yaml) `/api/v1/decks/{deckId}/cards` and `/api/v1/decks/{deckId}/cards/{cardId}`.

## What

Implement `GET/POST /api/v1/decks/{deckId}/cards` and `GET/PATCH/DELETE /api/v1/decks/{deckId}/cards/{cardId}` per the contract: `listCards` (tag filter), `createCard` (discriminated `CardCreate`), `getCard` (with `ETag`), `editCard` (`If-Match`, `CardEditResult.forked`/`deck_id`), `deleteCard` — mapping to ProblemDetails (400/401/403/404/412/422/429).

## Definition of Done

- [ ] Contract test: each operation's request/response matches `contracts/openapi.yaml` exactly, including the `CardCreate`/`CardEdit` discriminated union by `card_type`.
- [ ] Integration test: `editCard` on a card in an unforked built-in deck returns `forked: true` with the new `deck_id` (AC-06); an owned card returns `forked: false` (AC-10).
- [ ] Integration test: `createCard`/`editCard` return 422 with `card.missing_example_sentence` (AC-03) or `card.missing_tag` (AC-04) on validation failure.
- [ ] lint + vet clean

## Notes

Wraps T7 (add), T9 (edit/fork dispatch), T10 (delete) behind the HTTP surface.
