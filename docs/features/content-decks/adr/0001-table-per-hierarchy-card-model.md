---
status: Accepted
owner: "Tech Lead"
reviewers: ["Tech Lead"]
updated_at: "2026-07-04"
feature_size: "L"
ticket: "content-decks"
---

# 0001 — Model Phrase and Q&A cards as one table-per-hierarchy with a discriminator

- **Status:** Accepted
- **Date:** 2026-07-04
- **Deciders:** Architect + Product/Tech Lead (Socratic design pass)

## Context

content-decks stores two card subtypes — Phrase cards (chunk + meaning + example) and Q&A cards (question + model answer + key phrases + Technical/HR tag) — inside one Deck. Browse and filter (AC-09, AC-11) must return a deck's mixed cards in a single read at p95 ≤ 200 ms (spec §6). How the two subtypes share a persistence model is a storage-shape decision that is expensive to reverse and seen by the domain, infrastructure, API, and web layers.

## Decision drivers

- Read performance: browse/filter decks and cards at p95 ≤ 200 ms (spec §6).
- The Technical/HR tag on Q&A cards must be filterable at the DB level (AC-11).
- Subtype invariants — a Phrase card requires an example sentence (AC-03); a Q&A card requires a Technical/HR tag (AC-04).
- EF Core + SQL Server conventions (architecture-map.md).

## Considered options

1. **Table-per-hierarchy (TPH)** — one `Cards` table with a `CardType` discriminator; subtype-specific columns nullable.
2. **Table-per-type (TPT)** — a `Cards` base table plus `PhraseCards` and `QACards` child tables joined on read.
3. **JSON payload column** — one `Cards` table with a typed-blob payload holding subtype fields.

## Decision outcome

**Chosen:** Option 1 (TPH). A deck's mixed cards come back in a single indexed read with no joins, which best serves the ≤ 200 ms read goal and keeps the Technical/HR tag a first-class, indexable column for AC-11. TPT joins on every browse; a JSON payload cannot cleanly index/filter the tag. Subtype invariants that the nullable columns cannot enforce at the DB level are enforced in the domain layer (see §8).

## Consequences

**Positive**
- Single-table reads — best fit for the read-perf quality goal; the tag is directly indexable.
- Idiomatic EF Core mapping; one repository code path for cards.

**Negative**
- Subtype columns are nullable at the DB level; per-subtype required-field rules (AC-03/AC-04) must be guaranteed in the domain layer, not by DB constraints.

**Neutral**
- Adding a third card subtype later means new nullable columns on the shared table rather than a new table.

## Links

- Spec: [[../spec.md]]
- SAD: [[../sad.md]] §4, §5
- Related ADR: [[0003-owner-less-built-in-decks-in-shared-store]]
