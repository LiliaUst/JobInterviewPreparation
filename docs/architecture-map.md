---
status: current
mode: greenfield-bootstrap
updated_at: "2026-07-04"
reflects_commit: "ca18058"
# machine-readable keys — the DECIDED foundation toolchain (greenfield-bootstrap).
# implement's command-detection cascade reads test_cmd/lint_cmd right after the settings override.
language: "c# / .net 10"
build_cmd: "dotnet build"
test_cmd: "dotnet test"
lint_cmd: "dotnet format --verify-no-changes"
migration_tool: "ef-core-migrations"
frontend: "react + vite + typescript + tailwind + shadcn/ui"
---

# Architecture map — Lilia

> The **target foundation** for a greenfield repo, produced by `survey` and read by
> specify / design / data-model / implement. The C4 + module inventory describe the baseline we are
> about to scaffold; the conventions catalog is the rule set the scaffold + every future feature
> follows. Refresh with `survey` once real code drifts past `reflects_commit`.
>
> **Mode:** `greenfield-bootstrap` — the skeleton does not exist yet. `implement` materializes it from
> `docs/features/_scaffold/tasks.json`. Paths below are the intended layout, not scanned facts.

## Stack

- **Language / runtime:** C# on **.NET 10 (LTS)** — backend. TypeScript on Node (Vite) — frontend.
- **Backend framework:** ASP.NET Core Web API (.NET 10); EF Core for data access.
- **Frontend framework:** React + TypeScript, built with **Vite**.
- **Datastore:** **SQL Server** (accessed via EF Core / `Microsoft.EntityFrameworkCore.SqlServer`).
- **Build / test / lint (backend):** `dotnet build` / `dotnet test` / `dotnet format --verify-no-changes`.
- **Build / test / lint (frontend, in `web/`):** `npm run build` / `npm run test` (Vitest) / `npm run lint` (ESLint).

## C4 — target system

```mermaid
C4Container
    title Target containers — Lilia
    Person(user, "User", "Uses the web app in a browser")
    Container(spa, "Web SPA", "React + Vite + TypeScript", "User-facing UI, calls the API")
    Container(api, "Backend API", "ASP.NET Core (.NET 10)", "REST endpoints, use cases, domain logic")
    ContainerDb(db, "Database", "SQL Server", "Persistent application data")
    Rel(user, spa, "Uses", "HTTPS")
    Rel(spa, api, "Calls", "HTTPS / JSON")
    Rel(api, db, "Reads / writes", "EF Core")
```

## Module inventory

<!-- Target baseline: the projects/folders the scaffold creates. Layers point inward (Api → Application → Domain; Infrastructure implements Domain ports). -->

| Module | Path | Layers | Wired at | Responsibility |
|---|---|---|---|---|
| Domain | `src/Domain/` | domain | n/a (no deps) | Entities, value objects, domain rules, repository interfaces (ports) |
| Application | `src/Application/` | app | DI in `src/Api/Program.cs` | Use cases / handlers, orchestration, DTOs |
| Infrastructure | `src/Infrastructure/` | infra | DI in `src/Api/Program.cs` | EF Core `DbContext`, repository impls, external I/O, migrations |
| Api | `src/Api/` | ports/entry | `src/Api/Program.cs` | ASP.NET Core host, controllers/endpoints, DI composition root |
| Web (SPA) | `web/` | ui | Vite dev server / static build | React frontend, calls the API over HTTP |

## Conventions (the rules a new feature must match)

<!-- These are the DECIDED conventions the scaffold establishes; a cited `file:line` appears once the scaffold exists. -->

- **Module wiring / registration:** each layer exposes a DI extension (`AddApplication()`, `AddInfrastructure()`) composed in `src/Api/Program.cs`.
- **Error handling:** unified **ProblemDetails (RFC 7807)** envelope via ASP.NET Core exception-handling middleware; no ad-hoc error shapes.
- **IDs:** app-generated **GUID v7** (`Guid.CreateVersion7()`) — time-sortable, good clustered-index locality, no DB round-trip.
- **Persistence / DB access:** EF Core `DbContext` in `Infrastructure`; domain depends only on repository interfaces defined in `Domain`.
- **Migrations:** **EF Core Migrations** — `dotnet ef migrations add <Name>` against the `Infrastructure` project; forward + generated rollback. (The convention `data-model` detects and follows.)
- **Tests:** **xUnit**. Unit tests in `tests/UnitTests` (no I/O); integration tests in `tests/IntegrationTests` using **Testcontainers** for an ephemeral real SQL Server. Frontend: **Vitest + React Testing Library** under `web/`.
- **Inter-module communication:** in-process direct calls (Api → Application → Domain); no message bus at the foundation level.
- **UI / styling:** **Tailwind CSS** + **shadcn/ui** primitives; one styling approach only — detail in §Frontend / UI foundation.

## Datastores

| Store | Engine | Accessed via | Notes |
|---|---|---|---|
| Primary DB | SQL Server | EF Core (`Microsoft.EntityFrameworkCore.SqlServer`) | Schema owned by EF Core Migrations; GUID v7 keys |

## Frontend / UI foundation

<!-- The UI to REUSE — the design system new `ui`-layer work must COMPOSE / EXTEND, never reinvent. -->

- **Component library / design system:** **shadcn/ui** — copy-in components (Radix primitives + Tailwind) living in `web/src/components/ui/`.
- **Design tokens:** colors / spacing / typography via **Tailwind config** (`web/tailwind.config.ts`) + CSS variables (`web/src/index.css`).
- **Styling approach:** **Tailwind CSS** utility classes — the single sanctioned approach (no CSS-modules / styled-components alongside).
- **Shared primitives:** Button, Input, Card, Dialog, etc. from shadcn/ui under `web/src/components/ui/`.
- **State / data-fetching:** **TanStack Query** for server state; **React Router** for routing; local UI state via React hooks/Context.
- **Closest UI precedent:** none yet (greenfield) — the first screen scaffolded under `web/src/features/` becomes the precedent.

## Where things live / closest precedents

- A new **backend feature** → a slice across `src/Domain` (entity + port) → `src/Application` (use case) → `src/Infrastructure` (repository) → `src/Api` (endpoint), with tests in `tests/`.
- A new **screen / UI component** → `web/src/features/<feature>/`, composed from the shadcn/ui primitives in `web/src/components/ui/` (§Frontend). No bespoke design system.

## Constraints & known tech-debt

- **Greenfield — skeleton not yet built.** The first work item is `implement` on `docs/features/_scaffold/tasks.json`; feature work assumes the skeleton boots.
- **Two toolchains in one repo** (`dotnet` + `npm`): CI and local dev must run both; the frontmatter machine keys hold the backend commands, frontend commands are in §Stack.

## Reconciliation with the authored architecture doc

No authored architecture doc; this map is the current reference (the fixed greenfield foundation).
