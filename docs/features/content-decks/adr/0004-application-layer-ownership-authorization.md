---
status: Accepted
owner: "Security Lead"
reviewers: ["Tech Lead", "Security Lead"]
updated_at: "2026-07-04"
feature_size: "L"
ticket: "content-decks"
---

# 0004 — Enforce deck/card ownership authorization in the Application layer

- **Status:** Accepted
- **Date:** 2026-07-04
- **Deciders:** Architect + Security Lead (Socratic design pass)

## Context

content-decks introduces the first authorization boundary in the app: every deck/card mutation must verify the caller owns the target, deny cross-tenant edits/deletes (AC-05), and route an edit of a built-in deck to a fork instead of a mutation (AC-06). Ownership is data-dependent — it can only be known after loading the target row — so where the check lives is a security decision that touches every use case.

## Decision drivers

- Ownership security: every mutation authorized against its owner; cross-tenant edit/delete denied (spec §6.1, AC-05).
- Ownership is a property of the loaded row (`OwnerId`), not of the route or role.
- Built-in decks (null owner, ADR-0003) must reject direct mutation and route to fork (AC-06) / deny delete (AC-05).
- Clean layering: the domain must not depend on the caller identity / HTTP context.

## Considered options

1. **Application layer, per use-case** — each mutation handler loads the target and checks `OwnerId == caller` (handling the null-owner built-in case) before writing.
2. **API endpoint policies** — ASP.NET authorization policies/filters at the controller.
3. **Domain entity guards** — entities enforce ownership themselves.

## Decision outcome

**Chosen:** Option 1 (Application layer). Ownership requires the loaded row, which the use-case handler already has; the check sits exactly where the data and the intent meet, is unit-testable without HTTP, and keeps the caller identity out of the domain. Endpoint policies cannot see `OwnerId` without duplicating the fetch; domain guards would pull the caller identity inward against the layering convention. The Application layer owns the decision tree: owner match ⇒ proceed; null owner + edit ⇒ fork (ADR-0002); otherwise ⇒ deny.

## Consequences

**Positive**
- A single, testable authorization decision point per mutation; the security-review surface is one layer.
- Domain stays free of HTTP/identity concerns.

**Negative**
- Every mutating use case must remember to run the check — mitigated by a shared authorization helper and integration tests covering the cross-tenant denial path.

**Neutral**
- Read authorization (built-in readable by all; personal readable by owner) uses the same `OwnerId`/null-owner fact from ADR-0003.

## Links

- Spec: [[../spec.md]]
- SAD: [[../sad.md]] §4, §8
- Related ADR: [[0003-owner-less-built-in-decks-in-shared-store]]
