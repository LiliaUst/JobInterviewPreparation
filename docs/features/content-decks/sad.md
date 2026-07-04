---
status: Draft
owner: "Product/Tech Lead"
reviewers: ["Tech Lead", "Security Lead"]
updated_at: "2026-07-04"
feature_size: "L"
target_surfaces: []  # filled in §4 — subset of: backend-service | web-frontend | mobile-app | desktop-app | cli | worker | library-sdk. Read (never re-derived) by api/sequences/tasks/plan-tests/review → _shared/surfaces.md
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

<!-- pending Socratic walk -->

## 5. Building block view

<!-- pending Socratic walk -->

## 6. Runtime view

<!-- pending Socratic walk -->

## 7. Deployment view

<!-- pending Socratic walk -->

## 8. Crosscutting concepts

<!-- pending Socratic walk -->

## 9. Architecture decisions

<!-- pending Socratic walk -->

## 10. Quality requirements

<!-- pending Socratic walk -->

## 11. Risks and technical debt

<!-- pending Socratic walk -->

## 12. Glossary

<!-- pending Socratic walk -->
