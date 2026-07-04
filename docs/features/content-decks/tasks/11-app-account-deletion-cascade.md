---
id: T11
title: "Implement the account-deletion cascade handler"
layer: "app"
deps: ["T3"]
acs: ["AC-08"]
files_hint: ["src/Application/ContentDecks/AccountDeletionCascade/"]
owner: "Backend Lead"
estimate: "M"
status: "todo"
---

# T11 — Implement the account-deletion cascade handler

## Why

Derives from [spec AC-08](../spec.md), [sad §6 Critical flow 8](../sad.md), [ADR-0006](../adr/0006-soft-delete-anonymize-on-account-deletion.md), and [events.md](../contracts/events.md).

## What

Implement the handler that, on a `user.account_deleted.v1` event, checks the `event_id` idempotency key and soft-deletes + anonymizes every `Deck`/`Card` owned by `account_id` (`is_deleted = 1`, `deleted_at` set).

## Definition of Done

- [ ] Integration test: handling the event soft-deletes and anonymizes every deck/card owned by the account (AC-08).
- [ ] Integration test: redelivering the same `event_id` is a no-op (idempotency).
- [ ] lint + vet clean

## Notes

The bus subscription, retry/backoff, and dead-letter routing are T14's concern (wiring); this task owns only the handler logic invoked once the event is delivered.
