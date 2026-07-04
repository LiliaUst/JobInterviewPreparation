---
status: Accepted
owner: "Tech Lead"
reviewers: ["Tech Lead"]
updated_at: "2026-07-04"
feature_size: "L"
ticket: "content-decks"
---

# 0008 — Guard in-place edits with an EF Core optimistic concurrency token

- **Status:** Accepted
- **Date:** 2026-07-04
- **Deciders:** Architect + Tech Lead (Socratic design pass)

## Context

AC-10 saves edits to a deck or card in place. Content is owner-only, so the only concurrency race is the same User editing the same item from two tabs/devices. Without a guard, the later save silently overwrites the earlier one. How edits handle that race is a write-path decision touching every edit use case.

## Decision drivers

- Consistency: no silent lost update on the edit path (spec §6 Consistency intent).
- Low cost — the guard must not add infrastructure or meaningful latency.

## Considered options

1. **Optimistic concurrency token** — an EF Core `rowversion` on deck/card; a stale edit is rejected with a conflict.
2. **Last-write-wins** — no concurrency control; the later save overwrites.

## Decision outcome

**Chosen:** Option 1 (optimistic concurrency token). A `rowversion` column is nearly free in EF Core and turns a silent lost update into an explicit conflict the SPA can surface, protecting the edit path with no new infrastructure. Last-write-wins is simpler but discards the earlier edit silently — avoidable at negligible cost.

## Consequences

**Positive**
- Silent lost updates become explicit conflicts; no new infrastructure or datastore.

**Negative**
- The SPA must handle a conflict response (reload + retry) on the edit path.

**Neutral**
- The race is narrow today (single-owner content); the guard also covers future multi-device editing without rework.

## Links

- Spec: [[../spec.md]] AC-10, §6
- SAD: [[../sad.md]] §8, §10
- Related ADR: [[0001-table-per-hierarchy-card-model]]
