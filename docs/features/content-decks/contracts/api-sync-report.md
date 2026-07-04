---
status: Draft
owner: "Backend Lead"
reviewers: []
updated_at: "2026-07-04"
feature_size: L
---

# API sync report — content-decks

Derived from `data-model.md` (entities/columns) + `sad.md` §6 (8 sequence flows, all synchronous
except flow 8) + `spec.md` §4/§5 (user stories, acceptance criteria). Gate: `data-model.md` is
present — full derivation, no fast-lane skip.

**Deviation by convention (not ADR):** `architecture-map.md` §Conventions fixes the repo-wide
error envelope as RFC 7807 ProblemDetails via ASP.NET Core middleware ("no ad-hoc error shapes"),
which differs from this skill's plain `{code, message, details?}` default. Confirmed with the
user: the `Error` schema uses ProblemDetails fields (`type, title, status, detail, instance`) plus
a `code` extension member carrying the skill's neutral `module.error_name` convention, satisfying
both the repo's fixed convention and the drift check's error-code point.

## Section A — field-origins table

| schema_path | origin | confidence |
|---|---|---|
| Deck.id | data-model.md → Deck.id (uniqueidentifier PK) | high |
| Deck.category | data-model.md → Deck.category (tinyint) — **enum values unresolved**, see Open questions | medium |
| Deck.name | data-model.md → Deck.name (nvarchar(200)) | high |
| Deck.is_built_in | derived — data-model.md → Deck.owner_id IS NULL (ADR-0003); exposed as a boolean, not the raw nullable id | high |
| Deck.created_at / updated_at | data-model.md → Deck.created_at / updated_at | high |
| Deck ETag header | data-model.md → Deck.row_version (rowversion, ADR-0008) — exposed as HTTP ETag/If-Match, not a body field | high |
| DeckCreate.name / category | same as Deck.name / Deck.category | high / medium |
| DeckEditResult.forked | derived from sad.md §6 flow 2 (fork-on-edit) / AC-06 — no column, a use-case outcome flag | medium |
| Card.id / deck_id | data-model.md → Card.id, Card.deck_id (FK) | high |
| Card.card_type | data-model.md → Card.card_type (tinyint discriminator) — exposed as string enum `phrase`/`qa` | high |
| PhraseCard.chunk / meaning | data-model.md → Card.chunk (200) / Card.meaning (1000) | high |
| PhraseCard.example_sentences | data-model.md → Card.example_sentences_json (JSON array, ≥1 element per AC-03) | high |
| QACard.question / model_answer | data-model.md → Card.question (1000) / Card.model_answer (unbounded) | high |
| QACard.key_phrases | data-model.md → Card.key_phrases_json (JSON array, optional) | high |
| QACard.tag | data-model.md → Card.tag (tinyint: 0=Technical, 1=HR) — exposed as string enum `technical`/`hr` | high |
| Card ETag header | data-model.md → Card.row_version (ADR-0008) | high |
| CardEditResult.forked / deck_id | derived from sad.md §6 flow 2 / AC-06, same as DeckEditResult.forked | medium |
| listDecks.next_cursor / listCards.next_cursor | derived (cursor wrapper convention, api skill default) | high |
| Error.code values (deck.not_owned, deck.delete_denied, deck.has_cards, card.missing_example_sentence, card.missing_tag, concurrency.stale_version, rate_limit.exceeded) | derived from sad.md §6 `alt`/`else` branches (flows 2, 4, 5, 6, 7) + ADR-0005/0008 | high |
| Idempotency-Key parameter | **omitted** — no sad.md §6 flow among 2–7 shows a retry note or async actor on the HTTP mutation path (only flow 8, account-deletion, is async, and it is not an HTTP operation) | high |
| createCard / editCard 403 on an unforked built-in deck | **assumption, no AC covers it directly** — flagged `# unresolved` in the YAML description; parked below | low |

## Section B — drift findings (4-point checklist)

1. **Endpoint ↔ data-model** — ✓. Every operation reads/writes `Deck` and/or `Card`.
2. **Error code ↔ repo error definition** — ✓ (no registry found). The repo is greenfield
   (architecture-map.md `mode: greenfield-bootstrap`) — no code exists yet, so no central error
   registry to check against. The 7 `code` values above are this contract's proposal; reconcile
   once the Application layer defines its error constants at `implement` time.
3. **Validation ↔ constraint** — ✓. `maxLength` on `name`/`chunk`/`meaning`/`question` matches
   data-model.md's nvarchar bounds; `example_sentences` `minItems: 1` matches AC-03; `tag` enum
   matches Card.tag's 0/1 mapping; `additionalProperties: false` matches the model's closed field
   sets.
4. **OpenAPI ↔ sequence** — ✓. Every flow 2–7 `alt`/`else` branch has a matching response
   (`deck.not_owned` / `deck.delete_denied` / `deck.has_cards` / `card.missing_example_sentence` /
   `card.missing_tag` / `concurrency.stale_version`); flow 8 is captured in `events.md`, not the
   OpenAPI paths (it has no HTTP participant).

No core point failed and fewer than 3 flags were raised — proceeding without a pause, per the
two items below carried forward as recorded gaps (not core failures).

## Open questions carried into this contract

- **`Deck.category` enum values** — data-model.md and spec.md both leave the concrete category
  list undefined (ADR-0007: "the concrete category list is app-code, not DB-modeled"). The
  contract ships a **placeholder** enum (`system_design, behavioral, coding, communication`)
  marked `# unresolved` in `openapi.yaml`. **Save-as-OQ** — owner: Product, due: before
  `implement content-decks` (mirrors spec.md §8's existing open-question pattern; add a line there
  if not already tracked).
- **Adding a new card to a not-yet-forked built-in deck** — no AC in spec.md §5 states whether
  `POST /decks/{deckId}/cards` is allowed against a built-in deck. This contract **assumes deny**
  (403 `deck.not_owned`, forcing the caller to fork via an edit first, AC-06) for consistency with
  "built-in content is never directly mutated." **Save-as-OQ** — owner: Product, due: before
  `implement content-decks`.

## Lint

Ran `spectral lint -r spectral:oas docs/features/content-decks/contracts/openapi.yaml` (the repo
has no `.spectral.yaml` yet — recommend adding one to the CI check target since this is the first
OpenAPI contract in the repo). Result: **0 errors, 10 warnings** — all cosmetic (`info-contact`:
no support-contact object; `operation-description`: several operations carry a `summary` but no
separate `description`). Neither blocks writing this contract; both are easy day-2 polish.

## Conventions applied

- OpenAPI 3.1.0; nullability via `type: [string, "null"]`.
- Error envelope: RFC 7807 ProblemDetails + `code` extension (deviation by convention, confirmed
  with user — see above), `code` = neutral `module.error_name` snake_case.
- Cursor pagination (`?after=&before=&limit=` → `{items, has_next, has_prev, next_cursor}`), never offset.
- URL versioning (`/api/v1/...`).
- `BearerAuth` global — every operation requires it; no public endpoint exists in this feature.
- Optimistic concurrency (ADR-0008) modeled as HTTP `ETag` / `If-Match`, not a body field —
  mismatch → `412 Precondition Failed`, code `concurrency.stale_version`.
- Rate limiting (ADR-0005) modeled as `429 Too Many Responses` on every write operation
  (`createDeck`, `editDeck`, `createCard`, `editCard` — a fork counts as a create, per spec §6.1).
- `$ref` used for every shared schema; only placeholder example data (no real PII).
