# ADR-0001: Record architecture decisions

- **Status:** accepted
- **Date:** 2026-04-29
- **Authors:** Harrison Voegeli
- **Touches PRD §:** 0 (meta)

## Context

We're building Aetheria Reborn with a solo developer + AI tooling (Cursor, Claude Code) operating model. Decisions get made fast. Without a paper trail, we lose the rationale behind choices and end up re-litigating them every time a new system touches an old one.

## Decision

We record every architecture decision as a numbered ADR in `docs/ADR/`. Format: Markdown, following `0000-template.md`.

## Consequences

- **Positive:** Future Claude Code sessions can read past ADRs and understand why the code looks the way it does. Harrison has a written record of choices for portfolio / fundraising / team-onboarding purposes.
- **Negative / costs:** Modest authoring overhead (5–15 minutes per ADR).
- **What we'll watch for:** ADRs becoming a graveyard nobody reads. Counter: any change that contradicts an ADR must reference it explicitly.

## Implementation notes

- Numbering is sequential and immutable. `0001`, `0002`, ...
- Status values: `proposed`, `accepted`, `superseded by ADR-XXXX`, `deprecated`.
- An ADR is **proposed** when Claude Code drafts one in response to PRD §23 (Open Questions). It becomes **accepted** when Harrison signs off in chat or in PR review.
