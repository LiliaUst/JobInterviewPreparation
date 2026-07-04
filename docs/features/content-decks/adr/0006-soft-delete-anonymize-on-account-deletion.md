---
status: Accepted
owner: "Tech Lead"
reviewers: ["Tech Lead", "Security Lead"]
updated_at: "2026-07-04"
feature_size: "L"
ticket: "content-decks"
---

# 0006 — Respond to account deletion by soft-deleting and anonymizing content

- **Status:** Accepted
- **Date:** 2026-07-04
- **Deciders:** Architect + Tech Lead (Socratic design pass; resolves spec §8 open question)

## Context

When a User's account is deleted (an outcome owned by the `user-auth` feature, outside this boundary), AC-08 requires content-decks to revoke attribution and access to that account's decks and cards for every other User. Spec §8 left the storage mechanism (hard delete vs soft-delete/anonymize) open, owner Tech Lead, due before design. This ADR resolves the content-side behavior; the precise trigger contract is owned by `user-auth`.

## Decision drivers

- AC-08: revoke attribution + access on account deletion.
- The content-side response must be safe if `user-auth`'s account deletion turns out to be reversible.
- Data classification is internal and personally attributable (spec §6.1) — avoid irreversible loss without a confirmed purge policy.

## Considered options

1. **Soft-delete + anonymize** — mark the account's decks/cards inaccessible and strip attribution via an EF Core global query filter; do not immediately purge.
2. **Hard delete (cascade)** — cascade-delete all of the account's decks/cards on deletion.
3. **Defer** — keep as an open question, unimplemented.

## Decision outcome

**Chosen:** Option 1 (soft-delete + anonymize). It satisfies AC-08 (content becomes inaccessible and unattributed to any other User) while staying reversible, which is the safe default given the purge policy depends on how `user-auth` ultimately defines account deletion. A global query filter makes the exclusion uniform across every read path. Hard delete is irreversible and premature before the `user-auth` contract is fixed; deferring leaves AC-08 unimplementable.

## Consequences

**Positive**
- AC-08 is implementable now with a safe, reversible default.
- One global query filter enforces exclusion across all reads uniformly.

**Negative**
- Soft-deleted rows linger until a purge policy is defined — storage grows with deleted accounts; a retention/purge job is deferred v1 debt (§11).

**Neutral**
- The final hard-purge vs permanent-anonymize decision is confirmed once `user-auth` defines account deletion — tracked as a residual coupling in §11.

## Links

- Spec: [[../spec.md]] §8, AC-08
- SAD: [[../sad.md]] §8, §11
- Related ADR: [[0003-owner-less-built-in-decks-in-shared-store]]
