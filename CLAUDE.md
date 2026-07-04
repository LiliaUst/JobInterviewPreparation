# Lilia

A clean-architecture ASP.NET Core backend with a React SPA frontend. See `docs/architecture-map.md` for the full architecture map and rationale.

## Stack

- **Backend:** C# / .NET (targeting `net9.0` locally — the architecture map pins .NET 10; upgrade the TFM once that SDK is installed), ASP.NET Core Web API, EF Core against SQL Server.
- **Frontend:** React + TypeScript, built with Vite, styled with Tailwind CSS + shadcn/ui, TanStack Query for server state, React Router for routing.

## Commands

| | Command |
|---|---|
| Backend build | `dotnet build Lilia.sln` |
| Backend test | `dotnet test Lilia.sln` |
| Backend lint | `dotnet format --verify-no-changes` |
| Frontend build | `npm run build` (in `web/`) |
| Frontend test | `npm run test` (in `web/`) |
| Frontend lint | `npm run lint` (in `web/`) |

## Project layout

- `src/Domain/` — entities, value objects, domain rules, repository interfaces (ports). No dependencies on other layers.
- `src/Application/` — use cases / handlers, orchestration, DTOs. Depends on Domain only.
- `src/Infrastructure/` — EF Core `AppDbContext`, repository implementations, external I/O, migrations. Depends on Domain only.
- `src/Api/` — ASP.NET Core host, endpoints, DI composition root (`Program.cs`).
- `web/` — React SPA. Screens live under `web/src/features/<feature>/`, composed from shadcn/ui primitives in `web/src/components/ui/`.
- `tests/UnitTests/` — xUnit, no I/O.
- `tests/IntegrationTests/` — xUnit + `WebApplicationFactory` + Testcontainers for an ephemeral SQL Server.

## Conventions

- **DI wiring:** each layer exposes an extension method (`AddApplication()`, `AddInfrastructure(IConfiguration)`) composed in `src/Api/Program.cs`.
- **Error handling:** unified ProblemDetails (RFC 7807) envelope via an `IExceptionHandler` registered with `AddExceptionHandler<T>()` + `UseExceptionHandler()`. No ad-hoc error shapes.
- **IDs:** app-generated GUID v7 (`Guid.CreateVersion7()`) — time-sortable, good clustered-index locality, no DB round-trip.
- **Persistence:** EF Core `DbContext` lives in `Infrastructure`; `Domain` depends only on repository interfaces it defines itself.
- **Migrations:** EF Core Migrations (`dotnet ef migrations add <Name> --project src/Infrastructure --startup-project src/Api`); every migration must apply and revert cleanly.
- **Inter-module communication:** in-process direct calls (Api → Application → Domain); no message bus at the foundation level.
- **Styling:** Tailwind CSS utility classes only — no CSS-modules or styled-components alongside it. Shared primitives come from shadcn/ui under `web/src/components/ui/`.

## New feature checklist

- **Backend slice:** `src/Domain` (entity + port) → `src/Application` (use case) → `src/Infrastructure` (repository) → `src/Api` (endpoint), with tests under `tests/`.
- **UI screen:** `web/src/features/<feature>/`, composed from existing shadcn/ui primitives — no bespoke design system.
