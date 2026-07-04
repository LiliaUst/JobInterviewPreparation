---
id: T15
title: "Build the library browse/filter screen"
layer: "ui"
deps: ["T12"]
acs: ["AC-09", "AC-11"]
files_hint: ["web/src/features/content-decks/library/"]
owner: "Frontend Lead"
estimate: "M"
status: "todo"
---

# T15 — Build the library browse/filter screen

## Why

Derives from [spec AC-09](../spec.md), [AC-11](../spec.md), and [sad §6 Critical flow 1](../sad.md) (UI-driven browse/filter).

## What

Build the library screen under `web/src/features/content-decks/library/` — this is the first screen scaffolded for the feature (no existing precedent per `architecture-map.md` §Frontend) — using TanStack Query against `GET /api/v1/decks` / `GET /api/v1/decks/{deckId}/cards`, and the existing shadcn/ui primitives (Card, Select, Badge) for category and Technical/HR tag filter controls.

## Definition of Done

- [ ] Vitest + RTL test: with no personal decks, the screen shows the curated built-in decks (AC-09).
- [ ] Vitest + RTL test: filtering by category updates the shown decks, and filtering Q&A cards by Technical/HR tag updates the shown cards (AC-11).
- [ ] lint clean (ESLint)

## Notes

Reuses shadcn/ui + Tailwind + TanStack Query per `architecture-map.md` §Frontend — no new component library or styling approach.
