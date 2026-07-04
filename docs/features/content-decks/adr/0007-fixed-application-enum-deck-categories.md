---
status: Accepted
owner: "Tech Lead"
reviewers: ["Tech Lead"]
updated_at: "2026-07-04"
feature_size: "L"
ticket: "content-decks"
---

# 0007 — Model deck categories as a fixed application-level enum

- **Status:** Accepted
- **Date:** 2026-07-04
- **Deciders:** Architect + Product/Tech Lead (Socratic design pass)

## Context

AC-01 requires a User to choose a deck's topic/category "from the predefined category list," and AC-11 filters decks by category. v1 has no curator/admin tooling (spec §3 non-goal), so the category list is curated and static. How the list is modeled shapes the domain, the API contract, and the SPA filter.

## Decision drivers

- The category list is predefined and static in v1 (no admin tooling to manage it).
- Category must be a first-class, indexable filter (AC-11).
- Type-safety across domain → API → SPA.

## Considered options

1. **Fixed application-level enum** — categories defined in code; an indexable enum column on the deck.
2. **Seeded reference table** — categories in a DB lookup table seeded by migration.
3. **Free-text, UI-constrained** — a string column, choices constrained only in the SPA.

## Decision outcome

**Chosen:** Option 1 (fixed enum). Since the list is static in v1 and there is no admin UI, an enum gives type-safety end to end and an indexable filter column with the least machinery. A reference table's only advantage — adding a category without a code change — is moot when both a new enum value and a new table row require a deploy/migration and there is no management UI. Free-text gives no DB-level guarantee and invites drift.

## Consequences

**Positive**
- Type-safe from domain to SPA; indexable filter; least machinery.

**Negative**
- Adding or renaming a category requires a code change + deploy — acceptable while the list is curated and static.

**Neutral**
- If dynamic, user-managed categories are wanted later, migrating enum → reference table is a bounded change plus a data backfill.

## Links

- Spec: [[../spec.md]] AC-01, AC-11
- SAD: [[../sad.md]] §8
- Related ADR: [[0001-table-per-hierarchy-card-model]]
