---
status: Draft
owner: "Product/Tech Lead"
reviewers: ["Tech Lead", "Security Lead"]
updated_at: "2026-07-04"
feature_size: "L"
target_surfaces: [backend-service, web-frontend]  # Read (never re-derived) by api/sequences/tasks/plan-tests/review → _shared/surfaces.md
---

# Software Architecture Document — content-decks

<!-- 12 Arc42 sections. Empty section → N/A: <one-line reason>. -->
<!-- C4 Context (L1) lives inline in §3. C4 Container (L2) lives inline in §5. -->
<!-- Numbers in §10 come VERBATIM from spec.md §6 NFR — no inventing, no rounding. -->

## 1. Introduction and goals

**Intent.** content-decks gives an authenticated User a working library of interview-prep content — **Decks** of **Phrase cards** and **Q&A cards**, both curated and self-authored — that they can organize, study from, and trust as accurate within their first session. It is the content foundation every downstream practice feature (spaced-repetition, AI critique, voice answers) composes on top of the deck/card model it establishes.

**Top-3 quality goals (1-liners; full scenarios in §10):**

1. **Curated-library integrity** — a copy-on-edit fork never mutates the shared built-in original, verified for every edit path.
2. **Ownership security** — every deck/card mutation is authorized against its owner; cross-tenant edit/delete is denied.
3. **Read performance** — the User browses and filters the library at p95 ≤ 200 ms.

**Stakeholders.**

| Role | Interest | Sign-off owner? |
|---|---|---|
| User | Authors and studies decks/cards; owns personal content | No |
| Tech Lead | SAD approval; owns the layering + ID/error conventions | Yes |
| Security Lead | Reviews the new deck/card ownership authorization boundary | Yes |

<!-- Decision overrides (¶4) — populated by the critic resolution loop, empty otherwise. -->

## 2. Constraints

**Technical.**
- C# on **.NET 10 (LTS)** — backend (ASP.NET Core Web API).
- **EF Core** for data access; **SQL Server** as the datastore.
- **React 18 + Vite + TypeScript** frontend; **Tailwind CSS + shadcn/ui** for UI; **TanStack Query** (server state) + **React Router** (routing).
- **Clean layering** — Domain → Application → Infrastructure → Api; the domain depends only on repository interfaces (ports).

**Organisational.**
- Greenfield — the foundation skeleton (`docs/features/_scaffold`) must be materialized before this feature's slice is built.
- content-decks is the **first data-bearing feature** and the **first authorization boundary** in the app.

**Conventions.** (from `docs/architecture-map.md` §Conventions)
- IDs: app-generated **GUID v7** (`Guid.CreateVersion7()`).
- Errors: unified **ProblemDetails (RFC 7807)** envelope via exception-handling middleware.
- Migrations: **EF Core Migrations** against the `Infrastructure` project (forward + generated rollback).
- Module wiring: a DI extension per layer (`AddApplication()`, `AddInfrastructure()`) composed in `src/Api/Program.cs`.
- Tests: **xUnit** (unit, no I/O) + **Testcontainers** (integration, ephemeral SQL Server); **Vitest + React Testing Library** (frontend).

**Regulatory / external.**
- Data classification **internal** — decks/cards are user-authored study content, personally attributable to a User's job search; no new PII beyond the User identity from `user-auth`.
- Account-deletion behavior for a User's content depends on how `user-auth` defines account deletion (see §8 + ADR / §11).
- **Security review required** — new ownership authorization boundary and the first data-bearing feature.

## 3. Context and scope

The User works entirely in the web SPA, which calls the backend API over HTTPS/JSON; the API persists decks and cards to SQL Server and is the **trust boundary** — it authorizes every mutation against the caller's identity before touching data. Identity is supplied by the out-of-scope `user-auth` feature: content-decks consumes an already-authenticated User and issues no tokens of its own. The curated built-in decks are seeded outside this feature (e.g. by a team migration). There are **no third-party external systems in v1** — a deliberate choice to keep the first data-bearing slice self-contained.

<!-- brownfield: N/A — greenfield repo (per docs/architecture-map.md, greenfield-bootstrap) -->

**External systems (in / out):**

| Actor or system | Type | Interaction |
|---|---|---|
| User | Person | Browses the curated library; authors, edits, deletes personal decks and cards |
| User authentication (`user-auth`) | System (internal, out of scope) | Supplies the authenticated User identity the API authorizes against |

**C4 Context (L1):**

```mermaid
C4Context
    title content-decks — System Context

    Person(user, "User", "Studies and authors interview-prep decks and cards")
    System(app, "content-decks", "Deck/card library: browse curated content, author and manage personal decks")
    System_Ext(auth, "User authentication (user-auth)", "Supplies the authenticated User identity")

    Rel(user, app, "Browses, authors, edits decks & cards", "HTTPS / JSON")
    Rel(app, auth, "Authorizes the caller against their identity", "in-process")
```

## 4. Solution strategy

The stack is fixed by the greenfield foundation (`architecture-map.md`), so the strategy lives in the **content model** and the **integrity/ownership mechanics**. Every tactical decision downstream traces to one of these pillars.

**Target surfaces.** `backend-service` + `web-frontend` — a React SPA (browser) calling an ASP.NET Core API, exactly as the foundation fixes it. Recorded in frontmatter `target_surfaces`; foundation-determined, so it carries no ADR. The web surface **reuses** the existing design system (shadcn/ui + Tailwind + TanStack Query + React Router per `architecture-map.md` §Frontend) as an SPA — it designs no new UI foundation.

**Top strategic choices (the seeds for ADRs):**

1. **One card table, two subtypes (table-per-hierarchy)** — Phrase and Q&A cards share one `Cards` table with a `CardType` discriminator, so a deck's mixed cards browse and filter in one indexed read (serves QG-3 read-perf; the Technical/HR tag stays a first-class filterable column). Subtype invariants (AC-03/AC-04) are enforced in the domain layer. → **ADR-0001**.
2. **Copy-on-edit = eager deep copy** — the first edit of a built-in deck copies the whole deck + all cards into a new owned deck and applies the edit there; the shared original is structurally never mutated (serves QG-1 integrity; satisfies AC-06 "fully independent" verbatim; AC-10 in-place thereafter). → **ADR-0002**.
3. **Built-in decks are owner-less system decks in the shared store** — curated decks are rows with a null-owner sentinel in the same `Decks`/`Cards` tables; browse unions personal + built-in, a fork copies rows and stamps the new owner, and the card model is defined once. → **ADR-0003**.
4. **Ownership authorization in the Application layer** — every mutation handler loads the target and checks the caller owns it before writing; null-owner (built-in) rejects direct mutation and routes to fork (AC-06) or denies delete (AC-05) (serves QG-2 security; the security-review surface is one layer). → **ADR-0004**.

## 5. Building block view

**Clean/layered** (Domain → Application → Infrastructure → Api), per the foundation. content-decks is a vertical slice across those layers plus a `web/` feature folder; the domain depends only on repository ports, Infrastructure implements them, and the Api is the composition root. No divergence from the convention, so no ADR.

**Internal decomposition:**

```
src/Domain/                        Deck, Card, PhraseCard, QACard entities; CardType + InterviewTag enums;
                                   ownership + subtype invariants; IDeckRepository, ICardRepository (ports)
src/Application/ContentDecks/      use cases: CreateDeck, AddPhraseCard, AddQACard, EditCard, DeleteCard,
                                   DeleteDeck, ForkBuiltInDeck, BrowseLibrary; ownership authz; rate-limit guard
src/Infrastructure/ContentDecks/   EF Core table-per-hierarchy card mapping, repository impls, migrations
src/Api/                           deck + card endpoints; ProblemDetails (RFC 7807) error mapping
web/src/features/content-decks/    library browse/filter, deck editor, card forms (shadcn/ui + TanStack Query)
```

**C4 Container (L2):**

```mermaid
C4Container
    title content-decks — Containers

    Person(user, "User", "Studies and authors decks & cards")

    Container_Boundary(app, "content-decks") {
        Container(spa, "Web SPA", "React + Vite + TypeScript", "Library browse/filter, deck editor, card forms")
        Container(api, "Backend API", "ASP.NET Core (.NET 10)", "Endpoints, use cases, ownership authz, domain rules")
        ContainerDb(db, "Database", "SQL Server", "Decks & cards (table-per-hierarchy), owner-less built-in rows")
    }

    System_Ext(auth, "User authentication (user-auth)", "Supplies the authenticated User identity")

    Rel(user, spa, "Browses, authors, edits", "HTTPS")
    Rel(spa, api, "Calls", "HTTPS / JSON")
    Rel(api, db, "Reads / writes", "EF Core")
    Rel(api, auth, "Authorizes the caller", "in-process")
```

## 6. Runtime view

Eight flows cover every §4 user story and every §5 acceptance criterion (use-case + AC coverage table follows the flows). Participants are the §5 containers; messages are semantic (no HTTP verbs/paths — those arrive at the `api` stage).

**Critical flow 1: Browse and filter the library (AC-09, AC-11)**

```mermaid
sequenceDiagram
    actor User
    participant SPA as Web SPA
    participant API as Backend API
    participant Store as Database
    User->>SPA: Opens the deck library
    SPA->>API: Request library (no filters)
    API->>Store: Read curated decks union owned decks
    Store-->>API: Decks (curated + personal)
    API-->>SPA: Library contents
    SPA-->>User: Shows curated built-in decks (AC-09)
    User->>SPA: Filters by category, and Q&A cards by Technical/HR tag
    SPA->>API: Request library (category + tag filters)
    API->>Store: Read decks/cards matching filters
    Store-->>API: Filtered decks and cards
    API-->>SPA: Filtered results
    SPA-->>User: Shows matching decks and tagged cards (AC-11)
```

**Critical flow 2: Edit a built-in deck → fork on first edit (AC-06)**

```mermaid
sequenceDiagram
    actor User
    participant SPA as Web SPA
    participant API as Backend API
    participant Store as Database
    User->>SPA: Edits a card in a built-in deck
    SPA->>API: Save edit (built-in deck)
    API->>Store: Load deck + owner
    Store-->>API: Deck (owner is null → built-in)
    Note over API: Owner is null → fork instead of mutate
    API->>Store: Deep-copy deck + all cards, stamp caller as owner, apply edit (one transaction)
    Store-->>API: Forked owned deck saved
    API-->>SPA: Saved to your own copy
    SPA-->>User: Confirmation ("saved to your copy")
```

**Critical flow 3: Create a personal deck (AC-01)**

```mermaid
sequenceDiagram
    actor User
    participant SPA as Web SPA
    participant API as Backend API
    participant Store as Database
    User->>SPA: Submits new deck (name + category)
    SPA->>API: Create deck
    Note over API: Check rate limit (shared counter, ADR-0005)
    API->>Store: Persist deck, owner = caller
    Note over API,Store: persists Deck (owner-stamped, category)
    Store-->>API: Deck created
    API-->>SPA: Deck created
    SPA-->>User: Confirmation
```

**Critical flow 4: Add a phrase card with validation (AC-03)**

```mermaid
sequenceDiagram
    actor User
    participant SPA as Web SPA
    participant API as Backend API
    participant Store as Database
    User->>SPA: Submits a phrase card (chunk, meaning, example?)
    SPA->>API: Add card to deck
    API->>Store: Load deck + owner
    Store-->>API: Deck
    Note over API: Authorize caller owns deck, check rate limit
    alt Missing example sentence
        API-->>SPA: Rejected — a phrase card requires at least one example sentence
        SPA-->>User: Validation error
    else Valid
        API->>Store: Persist card
        Note over API,Store: persists Card (PhraseCard subtype)
        Store-->>API: Saved
        API-->>SPA: Card added
        SPA-->>User: Confirmation
    end
```

**Critical flow 5: Add a Q&A card with validation (AC-02, AC-04)**

```mermaid
sequenceDiagram
    actor User
    participant SPA as Web SPA
    participant API as Backend API
    participant Store as Database
    User->>SPA: Submits a Q&A card (question, answer, tag?)
    SPA->>API: Add card to deck
    API->>Store: Load deck + owner
    Store-->>API: Deck
    Note over API: Authorize caller owns deck, check rate limit
    alt Missing Technical/HR tag
        API-->>SPA: Rejected — must be tagged Technical or HR
        SPA-->>User: Validation error
    else Valid
        API->>Store: Persist card
        Store-->>API: Saved
        API-->>SPA: Card added
        SPA-->>User: Confirmation
    end
```

**Critical flow 6: Edit own content — ownership check + in-place save (AC-05 edit, AC-10)**

```mermaid
sequenceDiagram
    actor User
    participant SPA as Web SPA
    participant API as Backend API
    participant Store as Database
    User->>SPA: Edits a deck or card
    SPA->>API: Save edit
    API->>Store: Load target + owner
    Store-->>API: Target (deck/card + owner)
    Note over API: Authorize caller owns the target
    alt Caller does not own the target
        API-->>SPA: Denied — you don't have permission to modify this
        SPA-->>User: Permission error
    else Caller owns the target
        API->>Store: Save update in place (optimistic concurrency token, ADR-0008)
        Note over API,Store: persists Deck/Card update (rowversion check)
        Store-->>API: Saved, no fork created
        API-->>SPA: Update saved
        SPA-->>User: Confirmation
    end
```

**Critical flow 7: Delete own content with guards (AC-05 delete, AC-07)**

```mermaid
sequenceDiagram
    actor User
    participant SPA as Web SPA
    participant API as Backend API
    participant Store as Database
    User->>SPA: Requests to delete a deck or card
    SPA->>API: Delete deck/card
    API->>Store: Load target + owner + card count (if deck)
    Store-->>API: Target details
    Note over API: Authorize caller owns the target
    alt Caller does not own the target, or target is a built-in deck
        API-->>SPA: Denied — you don't have permission to delete this (built-in decks can never be deleted)
        SPA-->>User: Permission error
    else Deleting an owned deck that still has cards
        API-->>SPA: Blocked — remove or delete all cards in this deck first
        SPA-->>User: Guard error
    else Owned target, deletable
        API->>Store: Delete target
        Note over API,Store: removes Deck/Card row
        Store-->>API: Deleted
        API-->>SPA: Deleted
        SPA-->>User: Confirmation
    end
```

**Critical flow 8 (async): Account-deletion cascade (AC-08)**

```mermaid
sequenceDiagram
    autonumber
    participant Auth as User authentication (external)
    participant Bus as Message bus
    participant API as Backend API
    participant Store as Database
    Note over Auth,Bus: Trigger: user-auth completes an account deletion
    Auth->>Bus: Publish account-deleted event
    Bus->>API: Deliver account-deleted event
    API->>API: Check idempotency key (skip if already processed)
    API->>Store: Soft-delete and anonymize that account's decks and cards
    Note over API,Store: persists Deck/Card soft-delete + anonymize (ADR-0006)
    Store-->>API: Acknowledged
    Note over API,Auth: retry 3 times with exponential backoff on failure
    alt exhausted retries
        API->>Bus: Route to dead-letter
        Note over API,Bus: dead-letter after 3 failed attempts
    end
```

**Use-case coverage (§4 → flow):**

| User story | Flow(s) |
|---|---|
| US-01 Browse the curated library | Flow 1 |
| US-02 Customize a built-in deck | Flow 2 |
| US-03 Create a personal deck | Flow 3 |
| US-04 Add a phrase card | Flow 4 |
| US-05 Add a Q&A card | Flow 5 |
| US-06 Edit my own content | Flow 6 (edit denial + in-place save); Flow 2 (fork-then-edit case) |
| US-07 Delete my own content | Flow 7 (delete + guards); Flow 8 (account-deletion cascade) |
| US-08 Organize decks by topic and interview type | Flow 1 (filter branch) |

**AC coverage (§5 → flow / branch / N/A):**

| AC | Covered by |
|---|---|
| AC-01 | Flow 3, happy path |
| AC-02 | Flow 5, `else Valid` branch |
| AC-03 | Flow 4, `alt Missing example sentence` branch |
| AC-04 | Flow 5, `alt Missing Technical/HR tag` branch |
| AC-05 | Flow 6, `alt Caller does not own the target` branch (edit); Flow 7, `alt … or target is a built-in deck` branch (delete + built-in-delete denial) |
| AC-06 | Flow 2, happy path |
| AC-07 | Flow 7, `else Deleting an owned deck that still has cards` branch |
| AC-08 | Flow 8, happy path (async) |
| AC-09 | Flow 1, happy path |
| AC-10 | Flow 6, `else Caller owns the target` branch |
| AC-11 | Flow 1, filter branch |

No user story and no acceptance criterion is uncovered — every one maps to a dedicated flow or a named `alt`/`else` branch above.

## 7. Deployment view

content-decks ships inside the foundation's single deployment unit: a **stateless ASP.NET Core API** (horizontally scalable, sized to hold ≥ 20 req/s per instance) serving the **React SPA static build**, backed by **one SQL Server instance**. There is no background worker — every flow is synchronous request/response, and the copy-on-edit fork is a synchronous DB transaction. Availability target: **99.5%** (monthly SLO window).

**Monitoring:**
- Metrics: p95 latency on the write path (create/edit) and read path (browse/filter); rate-limit rejection count per User; blocked-save (validation) event count — the last feeds the KPI content-error-rate.
- Alerts: sustained p95 write > 300 ms or read > 200 ms → warn; availability < 99.5% over the monthly window → page.
- Tracing: APM spans on the API request boundary (the source for the spec §6 latency measurements).

**Scaling thresholds:**
- A single SQL Server instance is comfortable for v1 volumes; no hard cap on cards per deck or decks per User in v1 (spec §8 OQ default) — revisit partitioning/indexing if large-deck load times approach the 200 ms read budget.
- The API is stateless → scale out horizontally to sustain the ≥ 20 req/s per-instance throughput target.

## 8. Crosscutting concepts

Feature-specific concepts are called out; everything else keeps the foundation's conventions (`architecture-map.md` §Conventions).

| Concept | Convention | Where defined |
|---|---|---|
| Authentication | token-based via `user-auth`; the API consumes the identity, issues none | foundation / §3 |
| Authorization | application-layer ownership check per mutation; null-owner (built-in) → read-all, fork-on-edit, deny-delete | ADR-0004, §4 |
| Validation | domain guard clauses — Phrase card requires an example sentence (AC-03), Q&A card requires a Technical/HR tag (AC-04) — surfaced as ProblemDetails | here |
| Error handling | domain sentinel → ProblemDetails (RFC 7807) envelope via middleware | foundation convention |
| ID strategy | app-generated GUID v7 (`Guid.CreateVersion7()`) | foundation convention |
| Rate limiting | per-User sliding window, one shared counter over deck-create + card-create + fork, 60/min | ADR-0005 |
| Data lifecycle | soft-delete + anonymize on account deletion (AC-08) via an EF Core global query filter | ADR-0006 |
| Categories | fixed application-level enum, indexable filter column | ADR-0007 |
| Concurrency | EF Core optimistic concurrency token (`rowversion`) on the edit path (AC-10) | ADR-0008 |
| Fork atomicity | deck + all cards deep-copied in one transaction | ADR-0002, §6 |
| Card model | table-per-hierarchy, `CardType` discriminator | ADR-0001, §5 |
| Logging | structured, field `module=ContentDecks` | foundation convention |
| Internationalisation | N/A — single language (English study content) in v1 | — |
| Observability | APM spans on the API request boundary | §7 |

## 9. Architecture decisions

| # | Title | Status | Section |
|---|---|---|---|
| 0001 | Model Phrase and Q&A cards as one table-per-hierarchy with a discriminator | Accepted | §4, §5 |
| 0002 | Fork a built-in deck by eager deep copy on first edit | Accepted | §4, §6 |
| 0003 | Store built-in decks as owner-less system decks in the shared deck store | Accepted | §5, §8 |
| 0004 | Enforce deck/card ownership authorization in the Application layer | Accepted | §4, §8 |
| 0005 | Rate-limit writes with a per-user sliding-window counter | Accepted | §8 |
| 0006 | Respond to account deletion by soft-deleting and anonymizing content | Accepted | §8 |
| 0007 | Model deck categories as a fixed application-level enum | Accepted | §8 |
| 0008 | Guard in-place edits with an EF Core optimistic concurrency token | Accepted | §8 |

ADR files live under `docs/features/content-decks/adr/NNNN-<title>.md`.

## 10. Quality requirements

**QG-1. Curated-library integrity**
- **When:** a User edits any card in a built-in deck they have not yet forked.
- **Then:** the shared built-in deck is unchanged for every other User, and the edit lands on a new, fully-independent owned copy — "a copy-on-edit fork never mutates the original built-in deck, verified for every edit path" (spec §6 Consistency).
- **How verify:** integration test on *every* edit path asserting the built-in original row is unchanged after a fork (enforced by the domain layer); the fork write path holds p95 ≤ 300 ms on the create/edit write path (production APM trace).

**QG-2. Ownership security**
- **When:** a User attempts to edit or delete a deck/card they do not own, or attempts to delete a built-in deck.
- **Then:** the action is denied with a permission error and no data is mutated (AC-05).
- **How verify:** integration tests covering cross-tenant edit/delete and built-in-delete denial; security review of the application-layer authorization (ADR-0004).

**QG-3. Read performance**
- **When:** a User browses and filters the deck library (by category, and Q&A cards by Technical/HR tag).
- **Then:** the read path holds p95 ≤ 200 ms (spec §6 read path).
- **How verify:** production APM trace on the read path; CI smoke test sustaining ≥ 20 req/s per instance (spec §6 throughput).

## 11. Risks and technical debt

| Risk / debt | Severity | Mitigation | Owner |
|---|---|---|---|
| Rate limiter is per-instance (in-memory), so the 60/min cap is not global under a horizontally-scaled API | Medium | move the counter to a shared/distributed store when the API scales beyond one instance (ADR-0005) | Backend |
| Soft-deleted content lingers until a purge policy is defined; residual coupling with `user-auth` | Medium | confirm hard-purge vs permanent-anonymize when `user-auth` fixes its account-deletion contract (ADR-0006) | Tech Lead |
| No hard cap on cards per deck or decks per User in v1 | Low | revisit indexing/partitioning if large decks approach the 200 ms read budget (spec §8 OQ) | Tech Lead |
| Content model may not fit real authoring behavior | Low | monitor blocked-save rate (KPI content-error-rate); target < 5% after 30 days | Product |
| Open architectural decision: in-place Phrase↔Q&A card conversion | Open question | Resolve before `tasks`; default is delete-and-recreate only, no in-place type conversion in v1 (spec §8) | Product |

**Accepted debt (acceptable in v1, plan to fix later):**
- The eager deep-copy fork duplicates storage — copies every card of a built-in deck up front, even cards the User never edits (ADR-0002). OK for v1.
- No provenance link from a forked deck back to its source built-in deck (ADR-0002) — needed only if "reconcile updated curated content into forks" is wanted later.

## 12. Glossary

| Term | Meaning |
|---|---|
| Deck | A named, user-owned collection of Cards grouped by topic/category. Owned by exactly one User (including the personal copy created when a User edits a built-in deck). |
| Card | A single unit of practice content in a Deck; one of two subtypes — Phrase card or Q&A card. |
| Phrase card | A Card holding an English phrase/chunk, its meaning, and one or more example sentences (an example is required — AC-03). |
| Q&A card | A Card holding an interview question, a model answer, key phrases, and a Technical or HR tag (the tag is required — AC-04). |
| Built-in deck | A curated Deck shipped as starter content; represented as an owner-less system deck. Read by all Users, never deleted, forked on edit — never mutated in place. |
| Curated library | The whole set of built-in decks shipped with the app. |
| Fork (copy-on-edit) | The eager deep copy of a built-in deck + all its cards into a new owned deck, triggered by a User's first edit of that built-in deck (AC-06, ADR-0002). |
| Owner-less / system deck | A built-in deck row with a null-owner sentinel; the fact the authorization layer keys on for read-all / no-direct-mutation / deny-delete (ADR-0003, ADR-0004). |
| Technical / HR tag | The required classification on a Q&A card (technical interview vs HR/behavioral), and a filter axis for browsing (AC-11). |
| Category | The predefined topic a Deck belongs to; a fixed application-level enum and a browse filter (AC-01, AC-11, ADR-0007). |
