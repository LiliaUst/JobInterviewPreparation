---
status: Draft
owner: "Product/Tech Lead"
reviewers: ["Tech Lead", "Security Lead"]
updated_at: "2026-07-04"
feature_size: "L"
---

# Spec — content-decks

> **Glossary:** [CONTEXT](../../../CONTEXT.md)
> **Reference module / docs / channels used:** None — only the interview + CONTEXT + `docs/architecture-map.md` (read for architecture-awareness; no tech named below).

## 1. Context

Lilia is a new application that helps people prepare for job interviews and improve their English
interview communication at the same time. The first slice of that vision is the **content
foundation**: a place for a User to study and manage interview-prep material — short phrases and
chunks with example sentences, and full interview questions with model answers — organized into
topic decks, covering both technical and HR/behavioral interviews. Without this content layer,
nothing else in the product (spaced-repetition practice, AI critique, voice practice) has anything
to operate on.

This is a greenfield project (per `docs/architecture-map.md`); there is no existing content system
to migrate or reconcile with. The trigger is the initial product build-out: the team split the
broader interview-prep vision into a sequence of features, and content-decks was chosen to go
first because every downstream feature (spaced-repetition practice, AI critique, voice answers)
composes on top of the deck/card model it establishes.

The committed approach: a User studies and authors **Decks** of **Cards** — **Phrase cards**
(chunk + meaning + example) and **Q&A cards** (question + model answer + key phrases, tagged
Technical or HR) — with a **curated built-in library** available to everyone alongside full
create/edit/delete on the User's own content. Competitive research found that existing flashcard
and interview-prep tools each cover only half of this: general SRS apps (Anki, Quizlet, Brainscape)
support curated + personal content but only via copy-then-edit, never a purpose-built interview
taxonomy; interview tools (Big Interview, IT Flashcards) have curated Q&A content but no
flashcard/spaced-repetition mechanics and no dedicated phrase/chunk card type. Combining a dual
card-type model with a technical/HR tagging axis inside one system is the differentiator.

Decision override: **Editing a built-in deck forks a personal copy (copy-on-edit) rather than
mutating the shared original in place** — rationale: a failure-mode review found that true in-place
shared editing lets one User silently corrupt what every other User studies, with no path to
restore the original and no defined rule for reconciling future curated-library updates against
user edits; every competitor examined (Anki, Quizlet, Brainscape) solves this the same way
(copy-on-write), so content-decks follows the same precedent rather than an unproven alternative.
This reverses the initially-stated "built-in decks fully editable" framing to mean "editable via a
personal copy," not "editable in place."

## 2. Goals

- Give a User a working library of interview-prep content (curated + self-authored) they can
  organize, study from, and trust as accurate, within their first session.
- Establish a dual card-type content model (Phrase card, Q&A card) that every downstream practice
  feature (spaced repetition, AI critique, voice answers) can build on without redesigning content.
- Let a User fully own and control their personal content (create, edit, delete) while the curated
  library stays a stable, uncorrupted reference for everyone.

## 3. Non-goals

- **Spaced-repetition scheduling** — deciding what to review and when is the `practice-srs` feature; content-decks only supplies the Decks/Cards it will schedule.
- **AI evaluation of answers** — critiquing a User's spoken or typed answer is the `ai-critique` feature; content-decks stores model answers but does not grade anything.
- **Voice recording/playback** — capturing spoken answers is the `voice-answers` feature; out of scope here.
- **Account creation/sign-in mechanics** — authentication itself is the `user-auth` feature; content-decks assumes an authenticated User already exists and only consumes that identity for ownership.

## 4. User stories

### US-01: Browse the curated library
**As a** User
**I want** to browse the built-in curated decks
**So that** I can start studying interview material immediately without authoring anything myself

### US-02: Customize a built-in deck
**As a** User
**I want** to edit a built-in deck's cards
**So that** I can tailor curated content to my own wording and needs without affecting other Users

### US-03: Create a personal deck
**As a** User
**I want** to create a new deck of my own
**So that** I can organize interview content around topics that matter to my preparation

### US-04: Add a phrase card
**As a** User
**I want** to add a phrase card (chunk, meaning, example sentence) to one of my decks
**So that** I can build my own library of English phrases to rehearse

### US-05: Add a Q&A card
**As a** User
**I want** to add a Q&A card (question, model answer, key phrases, tagged Technical or HR) to one of my decks
**So that** I can prepare structured answers to common interview questions

### US-06: Edit my own content
**As a** User
**I want** to edit a deck or card I own
**So that** I can correct mistakes or improve my material over time

### US-07: Delete my own content
**As a** User
**I want** to delete a deck or card I own
**So that** I can remove content I no longer need

### US-08: Organize decks by topic and interview type
**As a** User
**I want** to see my decks and cards organized by topic/category and tagged technical or HR
**So that** I can focus my preparation on the interview type I'm facing next

## 5. Acceptance criteria

### AC-01 (US-03) — happy path
**Given** an authenticated User with no decks yet
**When** the User creates a new deck with a name and topic/category
**Then** the system records the deck as owned by that User and confirms its creation

### AC-02 (US-05) — happy path
**Given** an authenticated User who owns a deck
**When** the User adds a Q&A card to that deck with a question, a model answer, key phrases, and a Technical or HR tag
**Then** the system records the card in that deck and confirms it to the User

### AC-03 (US-04) — error
**Given** an authenticated User who owns a deck
**When** the User attempts to add a phrase card without an example sentence
**Then** the system blocks the save and tells the User that a phrase card requires at least one example sentence

### AC-04 (US-05) — error
**Given** an authenticated User who owns a Q&A card
**When** the User attempts to save it without a Technical or HR tag
**Then** the system blocks the save and tells the User that every Q&A card must be tagged Technical or HR

### AC-05 (US-06) — authorization
**Given** an authenticated User who does not own a given deck
**When** that User attempts to edit or delete it
**Then** the system denies the action and tells the User they don't have permission to modify that deck

### AC-06 (US-02) — domain invariant
**Given** an authenticated User viewing a built-in deck
**When** the User edits any of its cards
**Then** the system creates a personal copy of the deck owned by that User, leaves the original built-in deck unchanged for every other User, and tells the User their edit was saved to their own copy

### AC-07 (US-07) — domain invariant
**Given** an authenticated User who owns a deck
**When** the User attempts to delete the deck while it still contains cards
**Then** the system blocks the deletion and tells the User to remove or move all cards out of the deck first

### AC-08 (US-07) — cross-context
**Given** a User's account has been deleted (an outcome of the `user-auth` feature, outside this feature's boundary)
**When** that account deletion completes
**Then** the system no longer attributes any deck or card to that account, and no other User can access what was previously that account's private content

### AC-09 (US-01) — happy path
**Given** an authenticated User with no decks of their own yet
**When** the User opens the deck library
**Then** the system shows the curated built-in decks available to study

### AC-10 (US-06) — happy path
**Given** an authenticated User who owns a card
**When** the User edits its content (e.g. corrects a phrase's meaning or a Q&A card's model answer)
**Then** the system saves the update and confirms it to the User, without affecting any other User's content

### AC-11 (US-08) — happy path
**Given** an authenticated User with both personal and curated decks
**When** the User browses their content
**Then** the system lets them view and filter decks and cards by topic/category and by Technical/HR tag

## 6. Non-functional requirements

| Aspect | Target | Measurement |
|---|---|---|
| Latency p95 create/edit card or deck | ≤ 300 ms | production APM trace on the write path |
| Latency p95 list/browse decks or cards | ≤ 200 ms | production APM trace on the read path |
| Throughput | ≥ 20 req/s per instance | smoke test in CI |
| Availability | 99.5% | monthly SLO window |
| Consistency | a copy-on-edit fork never mutates the original built-in deck, verified for every edit path | enforced by the domain layer, checked in integration tests |

## 6.1 Security / privacy

- **Data classification:** internal — decks and cards are user-authored study content; not sensitive on their own, but personally attributable to a User's job search.
- **Personal data touched:** deck/card content is linked to the owning User's identity (no new PII fields beyond the existing User identity from `user-auth`).
- **AuthZ/AuthN impact:** every deck/card mutation checks that the caller owns the target deck (or is editing a built-in deck, which forks rather than mutates); read access to built-in decks is open to all authenticated Users, read access to personal decks is owner-only.
- **Abuse cases:**
  - cross-tenant edit: a User attempts to edit/delete another User's private deck — denied, per AC-05.
  - built-in corruption: a User attempts to alter the shared built-in deck — always forks a personal copy instead, per AC-06, so the shared original cannot be corrupted.
  - spam-create: a User scripts mass deck/card creation — rate limit of 60 creates per minute per User.
- **Security review:** Required — new authorization boundary (deck/card ownership) and the first data-bearing feature in the app.

## 7. Metrics / KPIs

- **Decks created per new User in first session** — baseline: 0 (new feature), target: ≥1 within the first 7 days of launch.
- **Curated-deck adoption** — baseline: 0, target: ≥60% of active Users study at least one built-in deck within 14 days.
- **Content error rate** — baseline: TBD (measurement plan: track blocked-save events from AC-03/AC-04 as a share of all save attempts), target: <5% of save attempts blocked by validation after the first 30 days (signals the content model fits real authoring behavior).

## 8. Open questions

- [ ] Should there be a maximum number of cards per deck or decks per User? Default now: no hard cap in v1, revisit if performance data shows large decks degrade load times. — owner: Tech Lead, due: before `sdd:design content-decks`
- [ ] Should a User be able to convert a Phrase card into a Q&A card (or vice versa) in place, or only delete-and-recreate? Default now: delete-and-recreate only (no in-place type conversion in v1). — owner: Product, due: before `sdd:tasks content-decks`
- [ ] Should duplicate-looking cards (near-identical phrase/question across a User's decks) be flagged or prevented? Default now: not addressed in v1 — no de-duplication check. — owner: Product, due: before `sdd:clarify content-decks`
- [ ] What is the exact rule for reconciling a future curated-library content update against Users who already forked a personal copy of that deck? Default now: forked copies are fully independent and never receive upstream updates. — owner: Tech Lead, due: before `sdd:design content-decks`
- [ ] What exactly happens to a deleted account's decks/cards — hard delete, soft-delete/anonymize, or transfer? Default now: soft-delete (decks/cards become inaccessible but are not immediately purged), pending how `user-auth` defines account deletion. — owner: Tech Lead, due: before `sdd:design content-decks`
