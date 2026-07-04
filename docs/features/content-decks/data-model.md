---
status: Draft
owner: "Backend Lead"
reviewers: []
updated_at: "2026-07-04"
feature_size: "L"
---

# Data model — content-decks

## ER diagram

```mermaid
erDiagram
    Deck ||--o{ Card : has
    Deck {
        uniqueidentifier id PK
        uniqueidentifier owner_id "nullable — NULL = built-in system deck"
        tinyint category
        nvarchar name
        bit is_deleted
        datetime2 deleted_at "nullable"
        datetime2 created_at
        datetime2 updated_at
        rowversion row_version
    }
    Card {
        uniqueidentifier id PK
        uniqueidentifier deck_id FK
        tinyint card_type "0=Phrase, 1=QA — TPH discriminator"
        nvarchar chunk "nullable — Phrase only"
        nvarchar meaning "nullable — Phrase only"
        nvarchar example_sentences_json "nullable — Phrase only, JSON array, >=1 element"
        nvarchar question "nullable — QA only"
        nvarchar model_answer "nullable — QA only"
        nvarchar key_phrases_json "nullable — QA only, JSON array, optional"
        tinyint tag "nullable — QA only: 0=Technical, 1=HR"
        bit is_deleted
        datetime2 deleted_at "nullable"
        datetime2 created_at
        datetime2 updated_at
        rowversion row_version
    }
```

`User` (the owner) is out of this feature's boundary — identity is supplied by `user-auth` (spec §3, sad.md §3). `owner_id` is an unenforced reference (no cross-feature FK); see Notes on `Deck.owner_id` below.

## Entities

### `Deck`

One card-table-per-hierarchy design (ADR-0001) sits under this: `Deck` is the aggregate root; `Card` rows belong to exactly one `Deck`. A built-in (curated) deck is represented as a normal `Deck` row with `owner_id IS NULL` (ADR-0003) — there is no separate built-in table.

| Column | Type | Constraints | Notes |
|---|---|---|---|
| `id` | uniqueidentifier | PK, app-generated (GUID v7, `Guid.CreateVersion7()`) | foundation ID convention (architecture-map.md) |
| `owner_id` | uniqueidentifier | NULL | NULL = built-in/system deck (ADR-0003). No DB FK to a Users table — `user-auth` owns that table outside this feature's boundary; the reference is enforced only by the Application-layer authorization (ADR-0004), not the DB. |
| `category` | tinyint | NOT NULL | fixed application-level enum (ADR-0007); the concrete category list is app-code, not DB-modeled — no DB CHECK, per the repo's domain-layer-invariant convention (ADR-0001 precedent) |
| `name` | nvarchar(200) | NOT NULL | length not specified in spec — 200 is a working default, confirm during `implement` |
| `is_deleted` | bit | NOT NULL DEFAULT 0 | soft-delete/anonymize flag (ADR-0006); an EF Core global query filter excludes `is_deleted = 1` from every read. Set only by the account-deletion cascade (flow 8) — a User's own explicit delete (AC-07, flow 7) removes the row instead (see Card `is_deleted` note and the migration's index below). |
| `deleted_at` | datetime2(3) | NULL | set when `is_deleted` is set; supports the future purge policy noted as accepted debt (sad.md §11) |
| `created_at` | datetime2(3) | NOT NULL DEFAULT sysutcdatetime() | confirmed with user — no foundation-level audit convention existed to detect |
| `updated_at` | datetime2(3) | NOT NULL DEFAULT sysutcdatetime() | app/EF Core sets this on every save; confirmed with user |
| `row_version` | rowversion | NOT NULL | EF Core optimistic concurrency token (ADR-0008), guards the in-place edit path (AC-10) |

**Aggregate root:** root (owns `Card`).
**Access patterns:** browse union of curated + personal decks (flow 1) → index on `owner_id`; filter by category (AC-11, flow 1) → index on `category`.
**Constraints:** none beyond PK/NOT NULL — subtype/category validity is a domain-layer invariant (ADR-0001 precedent), not a DB constraint.

### `Card`

Table-per-hierarchy (ADR-0001): one table for both Phrase and Q&A cards, discriminated by `card_type`. Subtype-specific columns are nullable at the DB level; the domain layer enforces "Phrase card requires ≥1 example sentence" (AC-03) and "Q&A card requires a Technical/HR tag" (AC-04) — deliberately not DB constraints, matching ADR-0001's stated trade-off.

| Column | Type | Constraints | Notes |
|---|---|---|---|
| `id` | uniqueidentifier | PK, app-generated (GUID v7) | |
| `deck_id` | uniqueidentifier | NOT NULL, FK → `Deck(id)` | indexed below; ON DELETE NO ACTION (default) — deleting a deck with cards is already blocked in the domain (AC-07), the FK is a DB-level backstop, not the enforcement mechanism |
| `card_type` | tinyint | NOT NULL | TPH discriminator: `0` = Phrase, `1` = Q&A |
| `chunk` | nvarchar(200) | NULL | Phrase card only; length not specified in spec — working default |
| `meaning` | nvarchar(1000) | NULL | Phrase card only; working default |
| `example_sentences_json` | nvarchar(max) | NULL | Phrase card only. JSON array of strings; domain guarantees ≥1 element (AC-03). Stored as JSON (confirmed with user) to keep ADR-0001's single-table, no-join read intact rather than a child table. |
| `question` | nvarchar(1000) | NULL | Q&A card only; working default |
| `model_answer` | nvarchar(max) | NULL | Q&A card only — unbounded, model answers can be long |
| `key_phrases_json` | nvarchar(max) | NULL | Q&A card only, optional. JSON array of strings, may be empty/absent. |
| `tag` | tinyint | NULL | Q&A card only: `0` = Technical, `1` = HR. Required by the domain when `card_type = 1` (AC-04) — not a DB constraint, same trade-off as `category`. |
| `is_deleted` | bit | NOT NULL DEFAULT 0 | soft-delete/anonymize (ADR-0006); same semantics as `Deck.is_deleted` |
| `deleted_at` | datetime2(3) | NULL | |
| `created_at` | datetime2(3) | NOT NULL DEFAULT sysutcdatetime() | |
| `updated_at` | datetime2(3) | NOT NULL DEFAULT sysutcdatetime() | |
| `row_version` | rowversion | NOT NULL | optimistic concurrency (ADR-0008), guards AC-10 |

**Aggregate root:** `Deck` (child).
**Access patterns:** load a deck's cards for browse (flow 1) and card-count-on-delete-guard (flow 7, AC-07) → index on `deck_id`; filter Q&A cards by Technical/HR tag (AC-11) → index on `(card_type, tag)`.
**Constraints:** FK `deck_id → Deck(id)`; no CHECK constraints — subtype invariants are domain-layer only (ADR-0001).

## Indexes

| Index | Columns | Query it serves |
|---|---|---|
| `IX_Decks_OwnerId` | `Deck(owner_id)` | Flow 1 — "Read curated decks union owned decks" (`owner_id = @caller OR owner_id IS NULL`); also the ownership check every mutation handler runs (ADR-0004) |
| `IX_Decks_Category` | `Deck(category)` | AC-11 / flow 1 filter branch — "filter decks by category" |
| `IX_Cards_DeckId` | `Card(deck_id)` | FK index; flow 1 (load a deck's cards), flow 7 (card-count guard before delete, AC-07), flow 4/5 (load deck before adding a card) |
| `IX_Cards_CardType_Tag` | `Card(card_type, tag)` FILTERED WHERE `card_type = 1` | AC-11 / flow 1 filter branch — "filter Q&A cards by Technical/HR tag"; filtered because `tag` is only meaningful on Q&A rows |

Both `Deck` and `Card` are read through an EF Core global query filter on `is_deleted = 0` (ADR-0006); at `implement` time these indexes should be declared with an `INCLUDE`/filter on `is_deleted = 0` if the EF Core version in use supports filtered indexes on computed/shadow properties — flagged as an implementation detail, not re-decided here.

## Test fixtures

- `NewDeck(ownerId: Guid?, category: DeckCategory, name: string)` — builds a `Deck`; pass `ownerId: null` to build a built-in/system deck.
- `NewPhraseCard(deckId: Guid, chunk: string, meaning: string, exampleSentences: string[])` — builds a `Card` with `card_type = Phrase`; caller must pass ≥1 example sentence to satisfy AC-03 in tests that expect success, or 0 to exercise the AC-03 rejection path.
- `NewQACard(deckId: Guid, question: string, modelAnswer: string, tag: InterviewTag, keyPhrases: string[] = [])` — builds a `Card` with `card_type = QA`; omit `tag` in tests that exercise the AC-04 rejection path.

No seed-data migration is generated for the curated built-in library — spec §3 marks "curating/authoring the built-in library" as a non-goal; that seed content is loaded by a separate, out-of-scope migration (spec §3, ADR-0003 Neutral consequence).
