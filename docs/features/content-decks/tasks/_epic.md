# Epic — content-decks

> **Spec:** [spec.md](../spec.md) · **Design:** [sad.md](../sad.md) · **Data model:** [data-model.md](../data-model.md) · **API:** [openapi.yaml](../contracts/openapi.yaml) · **Events:** [events.md](../contracts/events.md) · **ADRs:** [adr/](../adr/)

## Goal

Ship the content foundation — a working library of curated + self-authored interview-prep Decks and Cards (Phrase and Q&A) that a User can browse, author, edit (via copy-on-edit fork), and delete — so every downstream practice feature (spaced repetition, AI critique, voice answers) has a deck/card model to build on (spec §2 Goals).

## Scope

- **In:** `src/Domain`, `src/Application/ContentDecks`, `src/Infrastructure/ContentDecks`, `src/Api` (Deck/Card endpoints + the account-lifecycle consumer), `web/src/features/content-decks` (library browse, deck editor, card forms, permission UX), plus the promoted Deck/Card migrations and a cross-cutting QG-1/QG-2 integration suite.
- **Out:** spaced-repetition scheduling, AI answer critique, voice recording, account creation/auth mechanics, curating/authoring the built-in library, duplicate-card detection (spec §3 Non-goals).

## Task map

```mermaid
flowchart LR
    T1["T1 migration"] --> T3["T3 infra"]
    T2["T2 domain"] --> T3
    T4["T4 app - rate limit"] --> T5["T5 app - CreateDeck"]
    T3 --> T5
    T3 --> T6["T6 app - BrowseLibrary"]
    T3 --> T7["T7 app - AddCards"]
    T4 --> T7
    T3 --> T8["T8 app - ForkBuiltInDeck"]
    T4 --> T8
    T3 --> T9["T9 app - EditDeck EditCard"]
    T4 --> T9
    T8 --> T9
    T3 --> T10["T10 app - DeleteDeck DeleteCard"]
    T3 --> T11["T11 app - AccountDeletionCascade"]
    T5 --> T12["T12 ports - Deck endpoints"]
    T6 --> T12
    T9 --> T12
    T10 --> T12
    T7 --> T13["T13 ports - Card endpoints"]
    T9 --> T13
    T10 --> T13
    T11 --> T14["T14 wiring - consumer + DI"]
    T12 --> T14
    T13 --> T14
    T12 --> T15["T15 ui - library browse"]
    T12 --> T16["T16 ui - deck editor"]
    T13 --> T17["T17 ui - card forms"]
    T12 --> T18["T18 ui - permission UX"]
    T13 --> T18
    T9 --> T19["T19 tests - QG-1 QG-2"]
    T10 --> T19
    T11 --> T19
    T12 --> T19
    T13 --> T19
```

## Tasks

See [tracker.md](./tracker.md) for status. Machine contract: [tasks.json](../tasks.json).

| # | Task | Layer | Blocked by | DoD (short) |
|---|---|---|---|---|
| T1 | Promote staged Deck/Card migrations | migration | — | migration applies + reverts cleanly |
| T2 | Domain Deck/Card model + invariants | domain | — | AC-03/AC-04 unit tests pass |
| T3 | EF Core TPH mapping + repositories | infra | T1, T2 | round-trip + query-filter tests pass |
| T4 | Shared rate-limit guard | app | — | 61st write/min blocked |
| T5 | CreateDeck use case | app | T3, T4 | AC-01 |
| T6 | BrowseLibrary use case | app | T3 | AC-09, AC-11 |
| T7 | AddPhraseCard/AddQACard use cases | app | T3, T4 | AC-02, AC-03, AC-04 |
| T8 | ForkBuiltInDeck use case | app | T3, T4 | AC-06 |
| T9 | EditDeck/EditCard use cases | app | T3, T4, T8 | AC-05 (edit), AC-10 |
| T10 | DeleteDeck/DeleteCard use cases | app | T3 | AC-05 (delete), AC-07 |
| T11 | Account-deletion cascade handler | app | T3 | AC-08 |
| T12 | Deck endpoints | ports | T5, T6, T9, T10 | contract tests pass |
| T13 | Card endpoints | ports | T7, T9, T10 | contract tests pass |
| T14 | Event consumer wiring + DI composition | wiring | T11, T12, T13 | retry/DLQ test + build green |
| T15 | Library browse/filter screen | ui | T12 | AC-09, AC-11 |
| T16 | Deck editor (create + edit) | ui | T12 | AC-01, AC-06, AC-10 |
| T17 | Card forms (Phrase + Q&A) | ui | T13 | AC-02, AC-03, AC-04 |
| T18 | Delete-guard + permission UX | ui | T12, T13 | AC-05, AC-07 |
| T19 | QG-1/QG-2 integration suite | tests | T9, T10, T11, T12, T13 | QG-1 + QG-2 pass in CI |

**Total:** 19 tasks, ~16 person-days.

## Risks / Hard rules

- **Curated-library integrity (QG-1, sad §10):** a copy-on-edit fork must never mutate the built-in original — T8 and T19 exist specifically to prove this on every edit path.
- **Ownership security (QG-2, sad §10):** every mutation handler (T5, T7, T8, T9, T10, T11) must authorize against the caller's identity before touching data — no task may bypass the Application-layer authz check (ADR-0004).
- **Rate limiter is per-instance (sad §11 risk):** T4's counter is in-memory by design in v1 — do not build a distributed store as part of this epic.
- **No hard cap on cards/decks in v1 (spec §8 OQ, sad §11):** T6/T3 must not introduce an artificial limit.
- **Security review required (spec §6.1):** the new ownership authorization boundary (T5, T7, T8, T9, T10) needs Security Lead sign-off before `ship`.
