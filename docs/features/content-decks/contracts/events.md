---
status: Draft
owner: "Backend Lead"
reviewers: []
updated_at: "2026-07-04"
feature_size: L
---

# Events — content-decks

Async contract for `sad.md` §6 Critical flow 8 (account-deletion cascade, AC-08). content-decks is
a **consumer** here — the event is produced by `user-auth` (outside this feature's boundary,
per spec.md §3 non-goals); this contract documents the consumption side content-decks owns.

## Channel: `account-lifecycle`

- **Producer:** `user-auth` (external to this feature) — owns the account-deletion flow.
- **Consumers:** content-decks Backend API (soft-delete + anonymize the account's decks/cards, ADR-0006).
- **Delivery:** at-least-once.
- **Ordering:** none required — the handler is idempotent per account id (see below).

## Event: `user.account_deleted.v1`

```json
{
  "event_id": "<uuid>",
  "event_type": "user.account_deleted",
  "version": 1,
  "occurred_at": "<iso8601>",
  "data": {
    "account_id": "<uuid — the deleted account's id, matches Deck.owner_id (unenforced FK)>"
  }
}
```

- **Required fields:** `event_id, event_type, version, occurred_at, data.account_id`.
- **Origin:** `sad.md` §6 Critical flow 8 → message "Publish account-deleted event" / "Deliver
  account-deleted event".
- **Backwards-compat policy:** additive-only — a new optional field is fine; removing or renaming
  a field is a new version (`v2`). content-decks ignores unknown fields.

## Idempotency & retry

- **Idempotency:** content-decks checks the idempotency key (`event_id`) before processing (sad.md
  §6 flow 8 "Check idempotency key (skip if already processed)") — a redelivery of the same
  `event_id` is a no-op.
- **Retry:** 3 attempts with exponential backoff (sad.md §6 flow 8 retry note).
- **Dead-letter:** route to `account-lifecycle.dlq` after 3 failed attempts (sad.md §6 flow 8
  `alt exhausted retries` branch); on-call drains it.

## Effect

On receipt, content-decks soft-deletes and anonymizes every `Deck`/`Card` owned by `account_id`
(sets `is_deleted = 1`, `deleted_at`), per ADR-0006 — content becomes inaccessible and unattributed
to every other User (AC-08), without an immediate hard purge (§11 accepted debt, pending a purge
policy).

## Schema registry

- Registry: not yet established — no schema registry exists in the repo (greenfield, per
  `architecture-map.md`). The JSON shape above is the contract until one is introduced.
- Validator: none detected — flagged as accepted v1 gap, same class as the `user-auth` event
  contract itself (owned outside this feature).
