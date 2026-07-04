---
status: Living
updated_at: "2026-07-04"
---

# Domain Context — Lilia

<!--
CONTEXT.md is the domain glossary — not a spec and not a scratch pad. NO implementation
detail here (no datastore/broker/framework names, no API contracts) — only domain words
and the boundaries between them. Implementation choices live in the SAD and ADRs; behaviour
lives in spec.md.

Terms get fixed inline, the moment they surface in an interview / spec / review — never
batched «I'll consolidate later». Empty H2 → prune before commit; keep only the sections
that carry real content. ## Glossary is mandatory; the other two are optional.
-->

## Glossary

<!-- One line per term: name · one-sentence canonical definition · one-sentence boundary
     (what it is NOT / the concept it gets confused with). Alphabetical once there are a few. -->
- Built-in deck — a Deck shipped with the app as curated starter content. NOT a user-created deck (one a user authored themselves from scratch); editing a Built-in deck creates a personal copy owned by the editing user — the shipped original is never mutated in place.
- Card — a single unit of practice content belonging to a Deck, one of two subtypes: Phrase card or Q&A card. NOT a Deck (a Deck is the collection; a Card is one item inside it).
- Curated library — the collection of all Built-in decks shipped with the app. NOT an individual Deck — it is the whole shipped set.
- Deck — a named, user-owned collection of Cards grouped by topic/category (e.g. "Behavioral — Strengths", "System Design"). Every Deck is owned by exactly one User, including the personal copy created when a User edits a Built-in deck. NOT a Card (a Deck contains Cards, it is not one).
- Phrase card — a Card holding an English phrase/chunk, its meaning, and one or more example sentences. NOT a Q&A card (a Q&A card holds a full interview question and model answer, not a short phrase).
- Q&A card — a Card holding an interview question, a model answer, and key phrases extracted from that answer, tagged Technical or HR (behavioral). NOT a Phrase card (a Phrase card holds a short chunk + meaning + example, not a full question/answer pair).
- User — a registered, authenticated person using the app to practice for job interviews. NOT a guest/anonymous visitor — no anonymous role exists in this domain; every Deck and Card is owned by a User.
