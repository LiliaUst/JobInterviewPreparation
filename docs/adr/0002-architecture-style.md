# 0002 — Backend architecture style: clean layered (Domain / Application / Infrastructure / Api)

- Status: Accepted
- Date: 2026-07-04
- Deciders: Architect

## Context and problem statement

The backend needs a consistent internal structure so features are organized the same way and
dependencies stay disciplined. The style is foundational: every backend feature slices across it.

## Decision drivers

- Testability — domain logic isolated from framework and I/O.
- Clear dependency direction so infrastructure choices stay swappable.
- A widely understood pattern in the ASP.NET Core ecosystem.

## Considered options

- **Clean layered architecture** — `Domain → Application → Infrastructure → Api`, dependencies inward (chosen)
- Vertical-slice architecture (feature folders, minimal layering)
- Transaction-script / classic N-tier (Controllers → Services → EF directly)

## Decision outcome

Chosen: **clean layered architecture.**

- `Domain` — entities, value objects, domain rules, repository interfaces (ports). No dependencies.
- `Application` — use cases / handlers, orchestration, DTOs. Depends on `Domain`.
- `Infrastructure` — EF Core `DbContext`, repository implementations, external I/O, migrations.
  Implements `Domain` ports.
- `Api` — ASP.NET Core host, endpoints/controllers, DI composition root (`Program.cs`).

Dependencies point inward; `Infrastructure` and `Api` depend on the inner layers, never the reverse.

### Consequences

- Good: domain and use cases are unit-testable without a database or web host.
- Good: SQL Server / EF Core is an infrastructure detail behind interfaces — swappable in principle.
- Bad / cost: more projects and ceremony than a flat structure; small features cross several layers.
- Note: SDD is style-agnostic — this is the fixed default for Lilia, not a mandate for other repos.
