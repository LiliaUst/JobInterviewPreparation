# Tracker — content-decks

> Status of every task in the epic. `implement` updates `done` as it commits each task.
> States: `todo` · `in_progress` · `blocked` · `review` · `done`.

| # | Task | Layer | Owner | Estimate | Blocked by | Status |
|---|---|---|---|---|---|---|
| T1 | Promote staged Deck/Card migrations | migration | Backend Lead | S | — | todo |
| T2 | Domain Deck/Card model + invariants | domain | Backend Lead | M | — | todo |
| T3 | EF Core TPH mapping + repositories | infra | Backend Lead | M | T1, T2 | todo |
| T4 | Shared rate-limit guard | app | Backend Lead | S | — | todo |
| T5 | CreateDeck use case | app | Backend Lead | S | T3, T4 | todo |
| T6 | BrowseLibrary use case | app | Backend Lead | M | T3 | todo |
| T7 | AddPhraseCard/AddQACard use cases | app | Backend Lead | M | T3, T4 | todo |
| T8 | ForkBuiltInDeck use case | app | Backend Lead | M | T3, T4 | todo |
| T9 | EditDeck/EditCard use cases | app | Backend Lead | M | T3, T4, T8 | todo |
| T10 | DeleteDeck/DeleteCard use cases | app | Backend Lead | S | T3 | todo |
| T11 | Account-deletion cascade handler | app | Backend Lead | M | T3 | todo |
| T12 | Deck endpoints | ports | Backend Lead | M | T5, T6, T9, T10 | todo |
| T13 | Card endpoints | ports | Backend Lead | M | T7, T9, T10 | todo |
| T14 | Event consumer wiring + DI composition | wiring | Backend Lead | S | T11, T12, T13 | todo |
| T15 | Library browse/filter screen | ui | Frontend Lead | M | T12 | todo |
| T16 | Deck editor (create + edit) | ui | Frontend Lead | M | T12 | todo |
| T17 | Card forms (Phrase + Q&A) | ui | Frontend Lead | M | T13 | todo |
| T18 | Delete-guard + permission UX | ui | Frontend Lead | S | T12, T13 | todo |
| T19 | QG-1/QG-2 integration suite | tests | Backend Lead | M | T9, T10, T11, T12, T13 | todo |

**Total:** 19 tasks, ~16 person-days.
