# Build journal

Running record, written as things happen. Source for the one-page AI log and decision log.

## Current state
Checkpoint B complete: deployed at https://deal-pipeline-tlxm.onrender.com and verified. Persistence across a Render redeploy is still to be checked, once Checkpoint C can write data. Next: Checkpoint C (agent workflow).

## Before the window
The track choice, preferred stack and a rough time plan were discussed with an AI assistant and kept in
private notes. No repository or code existed. The workspace held only those notes when the build began.

## AI tools and models
| When | Tool / model | Used for |
|---|---|---|
| 12-23, from 09:52 | Claude Code desktop, Claude Sonnet 5.6 | Checkpoint A |
| 12-23, 09:52 to 09:54 | Two `web-fetch` subagents | Reading the challenge repo; Render and Neon free-tier pages |
| 12-23, after plan approval | Claude Code desktop, Claude Sonnet 5.6, medium effort | Checkpoint B |

## Log (2026-12-23, CST)
- 09:45 Build window starts (declared by owner).
- 09:52 Checked tools: git 2.45.2, .NET SDK 10.0.101 and 9.0.310, dotnet-ef 10.0.9, Node 22.19.0, npm 10.9.3, gh 2.102.0 (signed in). Docker 29.6.1 installed, daemon not running. No `psql`.
- 09:53 Read README, Track 2, data dictionary, seed data and templates through a subagent summary, not the raw files.
- 09:54 Render and Neon free limits read from their docs pages (in PLAN limitations). Account availability not checked.
- 09:54 `git init`; private notes excluded via `.git/info/exclude`, confirmed ignored by `git status --ignored`.
- 09:55 Drafted rules, acceptance criteria and architecture as a proposal.
- 12-23 First Render deploy failed: exit 139, stack trace at `NpgsqlConnectionStringBuilder`, Program.cs line 13 (reported by owner; full Render log not read).
- 12-23 Reproduced locally with fake values: a `postgresql://` URI or a quoted value crashes there with exit 139. A URI with a query string also prints the password in the exception message.

## Decisions
- 12-23 Owner approved the plan; deferred demo reset; role switcher labelled demo; no alerts on closed or fallen deals.
- 12-23 Owner chose Claude Sonnet at medium effort for Checkpoint B.
- 12-23 .NET 10 and EF Core 10 with Npgsql; package versions pinned.
- 12-23 Seed invents a second agent (Jordan) and fixed per-deal stages and dates; property values come unchanged from the official file.
- 12-23 Local database on port 5439 with no password, bound to this machine only (5433 was taken).
- 12-23 `/healthz` skips the database so health checks do not keep Neon awake.
- 12-23 Owner chose a private GitHub repo for now; it must be made public or shared before submission.
- 12-23 Accept both `postgresql://` URIs and `Host=...` strings; configuration errors never repeat the value.

## Verification
- Connection string fix: 15 tests pass; container started from a URI against local PostgreSQL, `/healthz` ok, 30 deals.
- Official `properties.json` (30 records) and templates downloaded; tests import it and check P001 values.
- `dotnet build`: 0 warnings, 0 errors. `dotnet test`: 7 passed. `npm run build` (type check and Vite): passed.
- Docker image builds. Container against PostgreSQL 17: 3 agents, 30 properties, 30 deals; Daniel 24, Jordan 6, manager 30; no demo header 400; unknown API route 404.
- Persistence: edited a seller name in SQL, replaced the app container and restarted the database; the edit remained and counts did not change. Test edit then reverted.
- `dotnet run` path with development settings connects to the compose database.
- 375 px browser view: no horizontal scroll, no console errors.
- Not yet verified: Render and Neon accounts, the public URL, persistence after a Render redeploy.
- 12-23 Live checks after the fix: `/healthz` 200; `/api/status` database connected, 3 agents, 30 properties, 30 deals; Daniel 24, Jordan 6, manager 30; no demo header 400; unknown API route 404; 375 px view with no horizontal scroll or console errors.
- 12-23 Not verified: Render logs were not read (the Render plugin is enabled on the account but its tools were not loaded in this session), and whether the failed deploy logged the database password.

## AI mistakes caught
- Read configuration only as `Host=...` and told the owner to use that form, without handling the `postgresql://` URI that Neon shows by default. The first deploy crashed. Local tests used only the `Host=...` form, so they missed it.
- Added the Npgsql EF package without a version; it resolved to 11.0.0, which needs .NET 11. Restore failed; pinned to 10.x.
- First version pins mismatched EF Core patch versions, causing build warnings in the test project. Aligned.
- Assumed port 5433 was free; another container held it.
- The build passed, but container logs showed a missing Kerberos library error and a port override warning. Both fixed and logs rechecked.

## Transcripts
- 09:55 Export tested with the desktop app's session export: it writes a local zip holding the conversation and subagent transcripts.
- The raw export includes private notes and an account email. Review and redact before publishing, and disclose each redaction.
