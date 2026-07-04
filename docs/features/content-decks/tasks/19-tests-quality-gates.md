---
id: T19
title: "Add the QG-1/QG-2 cross-cutting integration test suite"
layer: "tests"
deps: ["T9", "T10", "T11", "T12", "T13"]
acs: ["AC-05", "AC-06", "AC-08"]
files_hint: ["tests/IntegrationTests/ContentDecks/"]
owner: "Backend Lead"
estimate: "M"
status: "todo"
---

# T19 — Add the QG-1/QG-2 cross-cutting integration test suite

## Why

Derives from [sad §10](../sad.md) QG-1 (curated-library integrity) and QG-2 (ownership security) — both require verification "for every edit path," which cuts across the per-use-case tests already written in T8/T9/T10/T11.

## What

Add a dedicated integration test suite under `tests/IntegrationTests/ContentDecks/` that drives every edit/delete path (deck edit, card edit, deck delete, card delete, account-deletion cascade) and asserts, in one place: the built-in original is never mutated by any fork (QG-1), and every cross-tenant / built-in-delete attempt is denied with no data mutated (QG-2).

## Definition of Done

- [ ] QG-1 test parametrized over every edit path (deck edit, card edit) asserts the built-in original row and its cards are unchanged after a fork.
- [ ] QG-2 test parametrized over cross-tenant edit, cross-tenant delete, and built-in-delete asserts denial with zero rows mutated.
- [ ] Suite passes in CI (`dotnet test`).
- [ ] lint + vet clean

## Notes

This suite is deliberately cross-cutting, not one more per-use-case test — it exists because QG-1/QG-2 are quality gates over *every* path, not one flow.
