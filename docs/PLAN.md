# Plan

**Status: APPROVED by the owner, 2026-12-23, with adjustments: demo reset deferred, role switcher labelled as demo, no alerts on closed or fallen deals.**
Source: https://github.com/manpow/intern-build-challenge (README, Track 2, data, templates).

## Problem
Daniel (agent) works about 30 live deals from a spreadsheet, texts and sticky notes, and deals slip.
Priya (manager) cannot see where anything stands without asking. The app answers two questions fast:
Daniel: "what do I do today?" Priya: "where is the pipeline and what is stuck?"

## Stages and transitions
| Stage | Forward | Back | Stale after (no touch) | Stuck after (in stage) |
|---|---|---|---|---|
| Lead | Evaluating | none | 7 days | 14 days |
| Evaluating | Offer Made | Lead | 5 | 10 |
| Offer Made | Negotiating, Under Contract | Evaluating | 3 | 7 |
| Negotiating | Under Contract | Offer Made | 3 | 10 |
| Under Contract | Closed | Negotiating | 7 | 30 |
| Closed | terminal | | never | never |
| Fell Through | revive to Evaluating | | never | never |

- Fell Through is reachable from every open stage.
- Backward moves, fall-through and revive require a reason.
- Entering Offer Made requires an offer amount.
- Every move into an open stage requires a next step dated today or later.
- Every change is written to an append-only activity history.

## Attention rules (computed on read, not stored)
Closed and Fell Through deals never raise any alert.
- **Act now:** next step overdue, or no next step.
- **Watch:** stale (last touch older than the limit) or stuck (in stage longer than the limit).
- **Due today:** listed in the morning view, not treated as a problem.
- A touch is a note or a stage move. Rescheduling a next step does not count, so a date cannot be pushed to hide neglect.
- "Over the limit" means strictly more days than the table value. Dates use America/Chicago.

## Value
Offer amount once an offer exists, otherwise list price. Pipeline totals exclude Closed and Fell Through.
ARV and repair figures appear only on deal detail, labelled as estimates.

## Acceptance criteria
- [ ] AC1 Daniel sees only his deals, grouped by stage, each with an attention label (text, not colour alone).
- [ ] AC2 "Today" lists overdue first (oldest first), then no next step, then stale or stuck, then due today.
- [ ] AC3 Daniel moves a deal, adds a note and sets a dated next step; all survive refresh and redeploy.
- [ ] AC4 Invalid transitions and missing required fields are rejected by the API, not only hidden in the UI.
- [ ] AC5 Priya sees count and value by stage, a stuck list with reasons, and any deal's history (read-only).
- [ ] AC6 The API stops an agent editing another agent's deal and stops the manager editing.
- [ ] AC7 Usable at 375 px wide: no horizontal page scroll, touch-sized controls, loading and error states.
- [ ] AC8 Unit tests cover every allowed and refused transition and each attention rule at its boundary.
- [ ] AC9 Public URL works without a login; README, AI log, decision log, transcripts and video are complete.

## Scope
**In:** the criteria above, seeded synthetic deals (stale, overdue, stuck, closed, fallen), role switcher (labelled on screen as demo, not sign-in), activity timeline.
**Stretch, only after AC1 to AC9:** search and filter, average days in stage.
**Deferred:** demo data reset.
**Out:** real authentication, creating or importing deals, drag and drop, email alerts, AI-drafted messages, conversion analytics.

## Architecture
- One ASP.NET Core (.NET 10 LTS) app serves the REST API and the built React + TypeScript (Vite) files.
- One project with `Domain/` (pure rules), `Data/` (EF Core + Npgsql) and `Api/`; one xUnit test project.
- Plain CSS; no UI kit or state library.
- One Dockerfile. Render free web service + Neon free PostgreSQL. Connection string in an env var.
- Migrations run at startup. Seed runs only on an empty database, so redeploys never overwrite changes.
- Tables: Agents, Properties, Deals, Activities.
- A deal move sends the stage it started from; a mismatch returns 409 instead of overwriting.

## Seed and demo
30 properties become 30 deals: 24 for Daniel, 6 for a second synthetic agent. Dates are relative to the
day of seeding, so alerts grow as the data ages. A demo reset action is deferred.

## Known limitations of this design
- The role switcher is a demo, not security: anyone with the URL can act as anyone.
- Render free spins down after 15 idle minutes (about 1 minute cold start). Neon free suspends after 5.
- Stale and stuck limits are assumptions, not observed business data.

## Checkpoints
A requirements and foundation · B skeleton, database, first deploy · C agent workflow ·
D manager view · E tests, review, mobile and persistence QA · F logs, video, submission
