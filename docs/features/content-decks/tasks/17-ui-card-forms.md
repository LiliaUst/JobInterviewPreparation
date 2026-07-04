---
id: T17
title: "Build the phrase card and Q&A card forms"
layer: "ui"
deps: ["T13"]
acs: ["AC-02", "AC-03", "AC-04"]
files_hint: ["web/src/features/content-decks/card-forms/"]
owner: "Frontend Lead"
estimate: "M"
status: "todo"
---

# T17 — Build the phrase card and Q&A card forms

## Why

Derives from [spec AC-02](../spec.md), [AC-03](../spec.md), [AC-04](../spec.md), and [sad §6 Critical flows 4-5](../sad.md).

## What

Build the phrase card form (chunk, meaning, ≥1 example sentence) and the Q&A card form (question, model answer, key phrases, Technical/HR tag), under `web/src/features/content-decks/card-forms/`, surfacing the 422 `card.missing_example_sentence` / `card.missing_tag` ProblemDetails messages inline.

## Definition of Done

- [ ] Vitest + RTL test: submitting the phrase card form without an example sentence shows the AC-03 inline error and does not call the API.
- [ ] Vitest + RTL test: submitting the Q&A card form without a Technical/HR tag shows the AC-04 inline error and does not call the API.
- [ ] Vitest + RTL test: a valid Q&A card submission calls `createCard` and shows a confirmation (AC-02).
- [ ] lint clean (ESLint)

## Notes

Reuses shadcn/ui form primitives (Input, Textarea, RadioGroup/Select for the tag) — no bespoke form library.
