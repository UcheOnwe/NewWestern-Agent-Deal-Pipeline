# Build journal

Running record, written as things happen. Source for the one-page AI log and decision log.

## Current state
Checkpoint B in progress. Plan approved with adjustments (see PLAN status line).

## Before the window
The track choice, preferred stack and a rough time plan were discussed with an AI assistant and kept in
private notes. No repository or code existed. The workspace held only those notes when the build began.

## AI tools and models
| When | Tool / model | Used for |
|---|---|---|
| 12-23, from 09:52 | Claude Code desktop, Claude Sonnet 5.6 | Checkpoint A |
| 12-23, 09:52 to 09:54 | Two `web-fetch` subagents | Reading the challenge repo; Render and Neon free-tier pages |

## Log (2026-12-23, CST)
- 09:45 Build window starts (declared by owner).
- 09:52 Checked tools: git 2.45.2, .NET SDK 10.0.101 and 9.0.310, dotnet-ef 10.0.9, Node 22.19.0, npm 10.9.3, gh 2.102.0 (signed in). Docker 29.6.1 installed, daemon not running. No `psql`.
- 09:53 Read README, Track 2, data dictionary, seed data and templates through a subagent summary, not the raw files.
- 09:54 Render and Neon free limits read from their docs pages (in PLAN limitations). Account availability not checked.
- 09:54 `git init`; private notes excluded via `.git/info/exclude`, confirmed ignored by `git status --ignored`.
- 09:55 Drafted rules, acceptance criteria and architecture as a proposal.

## Decisions
- 12-23 Owner approved the plan; deferred demo reset; role switcher labelled demo; no alerts on closed or fallen deals.
- 12-23 Owner chose Claude Sonnet at medium effort for Checkpoint B.

## Verification
- Not yet verified: seed data values against the raw file; Render and Neon accounts.

## AI mistakes caught
None recorded yet.

## Transcripts
- 09:55 Export tested with the desktop app's session export: it writes a local zip holding the conversation and subagent transcripts.
- The raw export includes private notes and an account email. Review and redact before publishing, and disclose each redaction.
