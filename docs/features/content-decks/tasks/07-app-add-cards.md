---
id: T7
title: "Implement AddPhraseCard / AddQACard use cases with domain validation"
layer: "app"
deps: ["T3", "T4"]
acs: ["AC-02", "AC-03", "AC-04"]
files_hint: ["src/Application/ContentDecks/AddCard/"]
owner: "Backend Lead"
estimate: "M"
status: "todo"
---

# T7 — Implement AddPhraseCard / AddQACard use cases with domain validation

## Why

Derives from [spec AC-02](../spec.md), [AC-03](../spec.md), [AC-04](../spec.md), and [sad §6 Critical flows 4-5](../sad.md).

## What

Implement the `AddPhraseCard` / `AddQACard` use cases: authorize the caller owns the target deck, apply the T4 rate-limit guard, run the T2 domain invariants, and persist via `ICardRepository`.

## Definition of Done

- [ ] Integration test: a Q&A card with question, model answer, optional key phrases, and a Technical or HR tag saves and is confirmed (AC-02).
- [ ] Integration test: a phrase card without an example sentence is blocked with the AC-03 message.
- [ ] Integration test: a Q&A card without a Technical/HR tag is blocked with the AC-04 message.
- [ ] lint + vet clean

## Notes

Adding a *new* card to an unforked built-in deck is denied (`deck.not_owned`) per the `api-sync-report.md` assumption — the caller must fork first via an edit (AC-06) or use their own deck.
