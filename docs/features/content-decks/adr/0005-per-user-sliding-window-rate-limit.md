---
status: Accepted
owner: "Security Lead"
reviewers: ["Tech Lead", "Security Lead"]
updated_at: "2026-07-04"
feature_size: "L"
ticket: "content-decks"
---

# 0005 — Rate-limit writes with a per-user sliding-window counter

- **Status:** Accepted
- **Date:** 2026-07-04
- **Deciders:** Architect + Security Lead (Socratic design pass)

## Context

Spec §6.1 defines an abuse guard: a User scripting mass creation is capped at 60 creates per minute, counting every deck create, card create, and fork-on-edit together against one shared per-User limit; exceeding it blocks the action with a "slow down" message. The counter spans three use cases, so where and how it is enforced is a crosscutting decision.

## Decision drivers

- The 60/min limit is shared across deck-create + card-create + fork (spec §6.1 spam-create abuse case).
- Exceeding the limit returns a clear error (ProblemDetails), not a silent drop.
- Minimal new infrastructure (no new datastore for counters in v1).

## Considered options

1. **Per-user sliding window** — ASP.NET Core rate-limiting middleware, partitioned by User, one shared limiter over the three write operations.
2. **Per-user fixed window** — a counter reset each minute.
3. **Per-user token bucket** — burst allowance with steady refill.

## Decision outcome

**Chosen:** Option 1 (sliding window). It enforces the shared 60/min cap smoothly without the up-to-2x burst a fixed window permits at its boundary, and ASP.NET Core's built-in partitioned rate limiter provides it with no new infrastructure. A shared named policy keyed by User id covers all three write endpoints so the single counter is honored. Token bucket adds burst-tuning knobs the simple abuse guard does not need.

## Consequences

**Positive**
- Smooth enforcement of the shared limit; built-in middleware, no new datastore.

**Negative**
- A single-process in-memory limiter is per-instance; a horizontally-scaled API needs a shared/distributed store to make the limit global — flagged as accepted v1 debt in §11.

**Neutral**
- The window algorithm can be swapped (fixed/token) via configuration if abuse patterns change.

## Links

- Spec: [[../spec.md]] §6.1
- SAD: [[../sad.md]] §8
- Related ADR: [[0004-application-layer-ownership-authorization]]
