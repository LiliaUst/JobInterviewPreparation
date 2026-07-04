---
status: Accepted
owner: "Tech Lead"
reviewers: ["Tech Lead", "Security Lead"]
updated_at: "2026-07-04"
feature_size: "L"
ticket: "content-decks"
---

# 0002 — Fork a built-in deck by eager deep copy on first edit

- **Status:** Accepted
- **Date:** 2026-07-04
- **Deciders:** Architect + Product/Tech Lead (Socratic design pass)

## Context

A User may edit a built-in (curated) deck. The spec's decision override (§1) rules out mutating the shared original in place: AC-06 requires that the first edit produce "a personal copy of the deck — a deep copy of the deck and all of its cards, fully independent of the built-in original," leaving the original untouched for every other User. This is the mechanism behind the curated-library-integrity quality goal (QG-1) and touches the domain, application, and infrastructure layers.

## Decision drivers

- Curated-library integrity: a fork never mutates the shared original, verified for every edit path (spec §6 Consistency, §6.1 built-in-corruption abuse case).
- AC-06 mandates a deep copy "fully independent of the built-in original."
- AC-10: every subsequent edit to the forked copy is saved in place, with no further forking.

## Considered options

1. **Eager deep copy on first edit** — copy the whole deck + all cards into a new owned deck, then apply the edit there.
2. **Lazy per-card copy-on-write** — copy only the edited card; keep unedited cards as references to the built-in original.
3. **Diff/overlay versioning** — store the User's edits as an overlay layer over the built-in deck rather than a copy.

## Decision outcome

**Chosen:** Option 1 (eager deep copy). It is the only option that satisfies AC-06's "fully independent" requirement directly: after the fork there are no shared references, so authorization, deletion, and future edits (AC-10) all operate on a plainly-owned deck with no special cases. It matches the copy-on-write precedent of every competitor examined (Anki, Quizlet, Brainscape). Lazy copy-on-write leaves partial shared references that contradict "fully independent" and complicate authz/deletion; overlay versioning is far more complex than v1 needs.

## Consequences

**Positive**
- The shared built-in original is structurally incapable of being mutated by a User edit — integrity by construction.
- The forked deck is an ordinary owned deck; no special-case authz or deletion logic afterwards.

**Negative**
- Storage duplication: forking a large built-in deck copies every card up front, even cards the User never edits.
- The fork must be transactional (deck + all cards copied atomically) — a crosscutting concern (see §8).

**Neutral**
- No provenance link back to the source built-in deck is kept in v1; if "updated curated content" reconciliation is wanted later, that link would need to be added.

## Links

- Spec: [[../spec.md]]
- SAD: [[../sad.md]] §4, §6
- Related ADR: [[0003-owner-less-built-in-decks-in-shared-store]]
