---
id: T16
title: "Build the deck editor (create + edit, fork confirmation)"
layer: "ui"
deps: ["T12"]
acs: ["AC-01", "AC-06", "AC-10"]
files_hint: ["web/src/features/content-decks/deck-editor/"]
owner: "Frontend Lead"
estimate: "M"
status: "todo"
---

# T16 — Build the deck editor (create + edit, fork confirmation)

## Why

Derives from [spec AC-01](../spec.md), [AC-06](../spec.md), [AC-10](../spec.md), and [sad §6 Critical flows 2-3](../sad.md).

## What

Build the create-deck form (name + category, `POST /api/v1/decks`) and the deck editor (name/category edit, `PATCH /api/v1/decks/{deckId}` with `If-Match`), showing "saved to your copy" when `DeckEditResult.forked` is true (AC-06) versus a plain save confirmation when false (AC-10), under `web/src/features/content-decks/deck-editor/`.

## Definition of Done

- [ ] Vitest + RTL test: submitting the create-deck form with a name and category calls `createDeck` and shows a creation confirmation (AC-01).
- [ ] Vitest + RTL test: editing a built-in deck's field shows the fork confirmation message (AC-06); editing an owned deck shows the in-place save message (AC-10).
- [ ] lint clean (ESLint)

## Notes

Reuses shadcn/ui form primitives (Input, Select, Dialog) modeled on T15's screen — the closest precedent once T15 lands.
