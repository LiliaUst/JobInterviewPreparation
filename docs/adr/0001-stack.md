# 0001 — Technology stack: React + ASP.NET Core (.NET 10) + SQL Server

- Status: Accepted
- Date: 2026-07-04
- Deciders: Architect, project owner

## Context and problem statement

Lilia is a new user-facing web application (UI + backend). We must fix the primary technology
stack before scaffolding, because the choice of language, web framework, and datastore is a
foundational, hard-to-reverse decision that every feature builds on.

## Decision drivers

- User-facing web app needing both a rich frontend and a backend API.
- Owner preference for a React frontend and an ASP.NET Core (C#) backend.
- A mainstream, well-supported, long-term-viable toolchain.

## Considered options

- **React + ASP.NET Core (.NET 10) + SQL Server** (chosen)
- React + Node/Express (TypeScript) backend + PostgreSQL
- Full-stack single-language (e.g. Next.js) with PostgreSQL

## Decision outcome

Chosen: **React + TypeScript (Vite) frontend, ASP.NET Core Web API on .NET 10 (LTS) backend,
SQL Server datastore via EF Core.**

.NET 10 is the current LTS release; ASP.NET Core is a mature, high-performance web framework with
first-class EF Core and SQL Server integration. React + Vite + TypeScript is the mainstream choice
for the SPA. SQL Server was selected over PostgreSQL for the tightest EF Core / .NET tooling fit,
matching a .NET-centric team.

### Consequences

- Good: cohesive Microsoft-aligned backend toolchain; strong typing end-to-end (C# + TypeScript);
  broad hiring pool and documentation.
- Good: EF Core gives migrations, LINQ, and SQL Server integration out of the box.
- Bad / cost: two toolchains in one repo (`dotnet` + `npm`) — CI and local setup must run both.
- Bad / cost: SQL Server is heavier and costlier to host than PostgreSQL; licensing considerations
  at scale (Developer/Express editions cover dev).
- Reversing the datastore or backend framework later is effectively a rewrite of the persistence
  and API layers — hence this ADR.
