# Data model audit — content-decks (2026-07-04)

## Staged migrations (NOT in the live tree)

Migrations are **staged** under `docs/features/content-decks/migrations/` — not yet in the repo's live migration mechanism. `implement` promotes them when the feature is actually built.

- [`01_create_decks.up.sql`](../migrations/01_create_decks.up.sql) / [`.down.sql`](../migrations/01_create_decks.down.sql)
- [`02_create_cards.up.sql`](../migrations/02_create_cards.up.sql) / [`.down.sql`](../migrations/02_create_cards.down.sql)

## Promote-time convention hint

The repo's live migration tool is **EF Core Migrations** (`migration_tool: "ef-core-migrations"`, `docs/architecture-map.md` §Migrations), run via `dotnet ef migrations add <Name>` against the `Infrastructure` project — not raw `.sql` files applied by a CLI tool like golang-migrate/Flyway. No `migrations/` folder or scaffold exists yet (`src/` is not materialized — confirmed by search, zero hits for `**/migrations/**` or `**/*Migration*.cs`).

**Adaptation made here:** the staged pair is written as T-SQL (SQL Server dialect) describing the exact DDL the feature needs — full and shippable as SQL — because that is the most stack-neutral, reviewable form at design time. At promotion, `implement` does **not** copy these `.sql` files verbatim into the live tree; instead it runs `dotnet ef migrations add CreateDecksAndCards` against the `Domain`/`Infrastructure` entity configurations (which `implement`/`tasks` will author from this `data-model.md`), and the generated EF Core Migration's `Up()`/`Down()` should produce DDL equivalent to the staged SQL. Treat the staged `.sql` as the schema **contract** to verify the generated migration against, not as a literal drop-in file.

## Convention deviations

None. PK strategy (GUID v7, app-generated), migration tool (EF Core Migrations), and the domain-layer-invariant-over-DB-constraint stance (ADR-0001) all follow the architecture as decided. Two topics had no foundation-level signal and were confirmed directly with the user during this run:

- **Audit columns** — no `created_at`/`updated_at` convention existed anywhere in `architecture-map.md` or the SAD. User chose: add both `CreatedAt` and `UpdatedAt` (NOT NULL, `sysutcdatetime()` default) to `Deck` and `Card`.
- **Multi-value fields** — Phrase card example sentences (≥1, AC-03) and Q&A card key phrases (optional) have no storage-shape decision in any ADR. User chose: JSON array column (`ExampleSentencesJson`, `KeyPhrasesJson`) over a delimited string or a child table, to keep ADR-0001's single-table no-join read intact.

## Drift findings

N/A — greenfield, no existing domain layer or schema to compare against (no `src/` tree materialized yet).

## Breaking-change decompositions

N/A — no existing table altered; both migrations are `CREATE TABLE` only.

## `<!-- TBD -->` / open items carried forward

- **String lengths** on `Deck.Name`, `Card.Chunk`, `Card.Meaning`, `Card.Question` are working defaults (200/200/1000/1000 chars) — spec.md has no explicit validation-limit numbers for these fields. Confirm during `implement`; adjust the migration if a hard limit surfaces from product/UX review.
- **`Deck.Category` and `Card.Tag` value lists** are stored as `tinyint` per ADR-0007/ADR-0001, but the concrete enum member list (which categories exist) is not enumerated anywhere in spec.md or sad.md — it lives in application code, not the DB. Not a migration blocker (the column just needs to exist), but `tasks`/`implement` need the actual category list from Product before the C# enum can be written.
- **Filtered-index-on-shadow-property support** — `IX_Decks_OwnerId`/`IX_Cards_DeckId` are not filtered on `is_deleted = 0` in the staged SQL (kept simple/portable); at promotion, confirm whether the EF Core version in use can express a filtered index over the `IsDeleted` shadow/owned column cleanly, and add the filter then if so.
- Two `Card` columns (`example_sentences_json` requires ≥1 element when `card_type = Phrase`; `tag` is required when `card_type = QA`) are enforced only in the domain layer, per ADR-0001's explicit precedent — not DB `CHECK` constraints. This is a deliberate convention match, not an oversight.
- **Soft-delete/anonymize mechanics** (ADR-0006) are only partly nailed down: `is_deleted` + `deleted_at` are added, but the final purge policy (hard-purge vs. permanent-anonymize) is still open pending how `user-auth` defines account deletion (spec §8, sad.md §11) — tracked there, not re-opened here.

## Self-check (4/4 passed)

- **Naming** — PascalCase tables/columns (`Decks`, `Cards`, `OwnerId`, …), matching EF Core's default C#-property-derived naming; no existing repo sample to deviate from (greenfield).
- **Down reversibility** — every `CREATE TABLE` has a matching `DROP TABLE`; every `CREATE INDEX` has a matching `DROP INDEX`, in reverse order.
- **FK indexes** — `Cards.DeckId` (the only FK) has `IX_Cards_DeckId`.
- **Convention adherence** — GUID v7 app-generated PKs, EF Core `rowversion` concurrency token (ADR-0008), no DB `CHECK` constraints (matches ADR-0001's domain-layer-invariant stance); the two undecided topics were confirmed with the user rather than defaulted.

## Next stage

`api content-decks` — the OpenAPI contract derives from these entities + the sad.md §6 sequences + spec.md ACs.
