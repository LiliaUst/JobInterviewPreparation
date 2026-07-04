# 0003 — Persistence: EF Core Migrations + GUID v7 identifiers

- Status: Accepted
- Date: 2026-07-04
- Deciders: Architect

## Context and problem statement

We must fix how the schema evolves and how entity identifiers are generated before any data model
is designed. Both are cross-cutting and hard to change once data exists.

## Decision drivers

- Schema changes must be versioned, reviewable, and reversible.
- Primary keys should index well on SQL Server (clustered by default) and be generatable without a
  database round-trip.
- Consistency across every feature's data model.

## Considered options

- **EF Core Migrations + app-generated GUID v7 keys** (chosen)
- EF Core Migrations + `bigint` identity (DB-generated sequential keys)
- EF Core Migrations + random GUID v4 keys

## Decision outcome

Chosen: **EF Core Migrations** as the migration tool, with **GUID v7** primary keys generated in the
application via `Guid.CreateVersion7()`.

- Migrations: `dotnet ef migrations add <Name>` against the `Infrastructure` project; each migration
  ships forward + generated rollback.
- IDs: GUID v7 is time-sortable, so rows insert roughly in order — avoiding the index fragmentation
  of random GUID v4 on SQL Server's clustered index — while still being client-generatable (no
  identity round-trip, easy for distributed creation and testing).

### Consequences

- Good: globally unique, time-ordered keys generatable before persistence; clean migration history.
- Good: no exposure of row counts (vs sequential integers).
- Bad / cost: 16-byte keys are larger than `bigint` (8 bytes) — more storage and wider indexes.
- Bad / cost: requires .NET 9+ for `Guid.CreateVersion7()` (satisfied by .NET 10).
