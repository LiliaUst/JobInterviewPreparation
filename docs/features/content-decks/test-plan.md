---
status: Draft
owner: "QA + implementing engineer"
reviewers: ["implementing engineer", "Tech Lead"]
updated_at: "2026-07-04"
feature_size: "L"
---

# Test plan — content-decks

Verifies that a User can browse the curated deck library, author/edit/delete their own Decks and
Cards (Phrase + Q&A), that editing a built-in deck forks a personal copy without touching the
shared original, and that ownership/authorization holds on every mutation.

## Levels

| Level | Scope | Strategy (generic — no tool names) |
|---|---|---|
| Unit | The two save-time domain rules that don't need persistence: a Phrase card needs ≥1 example sentence (AC-03), a Q&A card needs a Technical/HR tag (AC-04). | In-memory, no external dependency. |
| Integration | Every other acceptance criterion — create/edit/delete, ownership checks, the copy-on-edit fork, the account-deletion cascade, browse/filter — run against the real handler and a real store. | An ephemeral real dependency, e.g. a throwaway DB container spun up per suite. |
| Contract | <!-- N/A: the account-deletion boundary with `user-auth` (AC-08) was confirmed as integration-only with the user; no cross-participant schema test was requested. --> |
| E2E | <!-- N/A: the user confirmed integration-only coverage for every AC in this plan; no full end-to-end flow (through a real entry point, no UI) was requested on top of that. --> |
| Load | NFR validation — every numeric §6 NFR gets a scenario below. | The load tool already in your repo, or e.g. k6 or Locust. |
| Component *(UI surface only)* | <!-- N/A: the user confirmed integration-only coverage for AC-09/AC-11 (library browse/filter); no isolated component-render test was requested. --> |
| Visual-regression *(web UI only)* | <!-- N/A: no visual-diff criterion in spec.md; not requested. --> |
| E2E-through-UI *(UI surface only)* | <!-- N/A: the user confirmed integration-only coverage for every AC in this plan, including the ones offered a UI-driven option (AC-01, AC-02, AC-06, AC-09, AC-10, AC-11). --> |

## AC coverage

| AC (spec.md §5) | Test name (intent-based) | Level | Expected outcome |
|---|---|---|---|
| AC-01 (US-03) happy path | new deck with a name and category is created and owned by the caller | integration | deck is persisted with the caller as owner, category recorded, creation confirmed |
| AC-02 (US-05) happy path | Q&A card with question, model answer, key phrases, and a tag is added to an owned deck | integration | card is persisted under the deck with card_type=Q&A and the given tag, add confirmed |
| AC-03 (US-04) error | phrase card with zero example sentences is rejected | unit | save refused, caller told a phrase card needs at least one example sentence |
| AC-04 (US-05) error | Q&A card with no Technical/HR tag is rejected | unit | save refused, caller told every Q&A card must be tagged Technical or HR |
| AC-05 (US-06) authorization | non-owner is denied editing or deleting another user's deck | integration | action refused, deck/cards unchanged, caller told they lack permission |
| AC-05 (US-06) authorization | deleting a built-in deck is always denied, for every caller | integration | action refused, built-in deck unchanged, caller told they lack permission |
| AC-06 (US-02) domain invariant | first edit to a card on an un-forked built-in deck creates an independent personal copy | integration | new Deck+Card rows created and owned by the caller, deep-copied from the built-in deck; original built-in Deck+Card rows byte-for-byte unchanged; caller told the edit was saved to their own copy |
| AC-07 (US-07) domain invariant | deleting a deck that still has cards is blocked | integration | delete refused, deck and its cards unchanged, caller told to remove the cards first |
| AC-07 (US-07) domain invariant | AC-08's account-deletion cascade is exempt from the "deck has cards" delete guard | integration | cascade removes/revokes the deck and its cards regardless of card count |
| AC-08 (US-07) cross-context | an account-deletion signal revokes attribution and access to that account's decks and cards | integration | the account's decks/cards become inaccessible and unattributed to every other user; no effect on other accounts' content |
| AC-09 (US-01) happy path | a user with no decks of their own sees the curated built-in decks on opening the library | integration | the built-in decks are returned/shown, personal decks (none yet) are not required |
| AC-10 (US-06) happy path | editing an owned card (including one in a previously-forked deck) saves in place | integration | the same card row is updated, no new Deck/Card rows created, no other user's content affected, edit confirmed |
| AC-11 (US-08) happy path | decks filtered by category, and Q&A cards additionally filtered by Technical/HR tag | integration | filtered browse returns exactly the decks/cards matching the selected category/tag |

## Edge cases / error paths

- Adding a card to a deck id that doesn't exist (or belongs to someone else) → refused, same "not owned" outcome as AC-05, no card created.
- Creating a deck with a category outside the predefined category list → save refused, caller told to pick a valid category.
- Two concurrent edits to the same card/deck (optimistic-concurrency conflict on `row_version`) → the second save is refused, caller told their view is stale and to retry with the latest version.
- Caller exceeds the 60-creates-per-minute rate limit (deck creates + card creates + fork-on-edit counted together, per §6.1) → action blocked, caller told to slow down.
- Editing a card in a deck the caller already forked from a built-in deck a second time → no second fork is created (this is AC-10, listed here as the boundary against AC-06 re-triggering).

## Test data

- Seed strategy: the fixtures documented in `data-model.md` — `NewDeck(ownerId, category, name)` (pass `ownerId: null` for a built-in deck), `NewPhraseCard(deckId, chunk, meaning, exampleSentences)`, `NewQACard(deckId, question, modelAnswer, tag, keyPhrases)`. Omit the example sentence / tag argument in the fixtures used by the AC-03/AC-04 unit tests to exercise the rejection path.
- Integration dependency: an ephemeral real dependency (throwaway DB container), NOT a mocked store — required so the ownership checks (AC-05), the fork's row-level independence (AC-06), and the filtered indexes (AC-11) are proven against real queries.
- Cleanup boundary: per-test — each integration test seeds its own Deck/Card rows and the container (or transaction rollback, whichever the repo's convention is at `implement` time) resets between tests so runs are independent and the built-in-deck fixture isn't mutated across tests.

## NFR validation (load)

- Latency p95 create/edit card or deck ≤ 300 ms → scenario: sustained write traffic at the target throughput rate below, for a fixed duration (e.g. 5 minutes), assert p95 write latency stays ≤ 300 ms.
- Latency p95 list/browse decks or cards ≤ 200 ms → scenario: sustained read traffic (browse + filtered browse mix) for a fixed duration, assert p95 read latency stays ≤ 200 ms.
- Throughput ≥ 20 req/s per instance → scenario: ramp to 20 req/s sustained for a fixed duration against a single instance, assert no error-rate regression and latency targets above still hold.
- Availability 99.5% and the copy-on-edit consistency invariant are **not** load-test scenarios: availability is a production SLO tracked over a monthly window (APM/monitoring, not a CI load test), and the fork-never-mutates-original invariant is already pinned by the AC-06 integration test above, per §6's own "checked in integration tests" measurement.

## CI placement

- On every PR: unit (AC-03, AC-04), integration (everything else — cheap enough against a throwaway container to run on every PR).
- On schedule / pre-release: load (the three NFR scenarios above).
