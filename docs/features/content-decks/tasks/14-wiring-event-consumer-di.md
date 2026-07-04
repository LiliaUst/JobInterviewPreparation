---
id: T14
title: "Wire the account-lifecycle consumer and compose DI in Program.cs"
layer: "wiring"
deps: ["T11", "T12", "T13"]
acs: ["AC-08"]
files_hint: ["src/Api/Program.cs", "src/Api/EventConsumers/"]
owner: "Backend Lead"
estimate: "S"
status: "todo"
---

# T14 — Wire the account-lifecycle consumer and compose DI in Program.cs

## Why

Derives from [events.md](../contracts/events.md) (retry/backoff, dead-letter) and the foundation's module-wiring convention (`AddApplication()`, `AddInfrastructure()` composed in `src/Api/Program.cs`, per `architecture-map.md`).

## What

Subscribe the T11 handler to the `account-lifecycle` channel's `user.account_deleted.v1` event, add the 3-attempt exponential-backoff retry and dead-letter routing, and compose `AddApplication()` + `AddInfrastructure()` (plus the T12/T13 endpoint registrations) in `src/Api/Program.cs`.

## Definition of Done

- [ ] Integration test: a handler failure retries 3 times with exponential backoff, then routes to the dead-letter channel (AC-08).
- [ ] `dotnet build` succeeds with all layers composed in `Program.cs`.
- [ ] lint + vet clean

## Notes

This is the last backend task — it composes every prior use case and endpoint into the running Api host.
