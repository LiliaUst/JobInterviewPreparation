---
status: Accepted
owner: "Tech Lead"
reviewers: ["Tech Lead", "Security Lead"]
updated_at: "2026-07-04"
feature_size: "L"
ticket: "content-decks"
---

# 0003 — Store built-in decks as owner-less system decks in the shared deck store

- **Status:** Accepted
- **Date:** 2026-07-04
- **Deciders:** Architect + Product/Tech Lead (Socratic design pass)

## Context

The curated built-in decks and Users' personal decks must both be browsable, and a built-in deck must be forkable into a personal deck (AC-06). How built-in decks are represented relative to personal decks shapes the browse query, the fork operation, and the ownership authorization model — a multi-module decision.

## Decision drivers

- Browse must union curated + personal decks for the library view (AC-09, AC-11) within the read-perf budget (spec §6).
- Fork copies a built-in deck into an owned deck (AC-06).
- Authorization: built-in decks are readable by all authenticated Users, never deletable (AC-05); personal decks are owner-only.

## Considered options

1. **Owner-less system decks in the same `Decks`/`Cards` tables** — a built-in deck is a row with a null-owner sentinel; a fork copies rows and stamps the new `OwnerId`.
2. **Separate `BuiltInDecks`/`BuiltInCards` tables** — curated content in dedicated tables distinct from personal decks/cards.

## Decision outcome

**Chosen:** Option 1 (owner-less system decks, shared tables). Browse becomes one query over one table shape (filter by owner = caller OR owner IS NULL); fork becomes a row copy with a new `OwnerId`; and the card model (ADR-0001) is defined once. Separate tables would duplicate the entire card model and force two code paths for browse and fork. The null-owner sentinel is the single fact the authorization layer (ADR-0004) keys on: null owner ⇒ read-all, no direct mutation, fork-on-edit.

## Consequences

**Positive**
- One card/deck model and one browse path for curated + personal content.
- Fork is a straightforward row copy within the same schema.

**Negative**
- `OwnerId` is nullable, so every authorization check and ownership query must explicitly handle the null-owner (built-in) case — a deliberate invariant, not an oversight.

**Neutral**
- Built-in seed content is loaded out-of-band (a team migration, per spec §3 non-goals) into these same tables.

## Links

- Spec: [[../spec.md]]
- SAD: [[../sad.md]] §5, §8
- Related ADR: [[0001-table-per-hierarchy-card-model]], [[0004-application-layer-ownership-authorization]]
