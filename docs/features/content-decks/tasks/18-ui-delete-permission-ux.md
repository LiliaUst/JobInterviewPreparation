---
id: T18
title: "Build delete-guard and permission-denied UX"
layer: "ui"
deps: ["T12", "T13"]
acs: ["AC-05", "AC-07"]
files_hint: ["web/src/features/content-decks/permission-ux/"]
owner: "Frontend Lead"
estimate: "S"
status: "todo"
---

# T18 — Build delete-guard and permission-denied UX

## Why

Derives from [spec AC-05](../spec.md), [AC-07](../spec.md), and [sad §6 Critical flow 7](../sad.md).

## What

Add the shared delete-confirmation flow and error-toast handling under `web/src/features/content-decks/permission-ux/`: a 409 (`deck.has_cards`) surfaces "remove or delete all cards in this deck first" (AC-07); a 403 (`deck.not_owned` / `deck.delete_denied`) surfaces the permission-denied message (AC-05) — wired into both the deck editor (T16) and card forms (T17) delete actions.

## Definition of Done

- [ ] Vitest + RTL test: deleting a deck that still has cards shows the AC-07 guard message.
- [ ] Vitest + RTL test: attempting to edit/delete a not-owned deck, or delete a built-in deck, shows the AC-05 permission-denied message.
- [ ] lint clean (ESLint)

## Notes

A shared error-mapping utility (ProblemDetails `code` → user-facing message) belongs here so T16/T17 don't each re-implement it.
