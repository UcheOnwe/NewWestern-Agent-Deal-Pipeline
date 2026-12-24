# Build journal

Running record, written as things happen. Source for the one-page AI log and decision log.

## Current state
Checkpoint D approved and tagged. The UI redesign was approved by the owner on 2026-12-23, merged and deployed. Checkpoint E (`dc3d2bf`) was approved and tagged on 2026-12-23; application development is complete. See `docs/CHECKPOINT_E.md`. Next: Checkpoint F (README, AI log, decision log, transcripts, video). The video walkthrough was watched and approved by the owner, uploaded as unlisted (https://youtu.be/SZky9VzGzKY) and linked from the README. While recording it, one deal on the live app (1264 Willow Blvd) was moved to Negotiating. The owner approved making the repository public; it opens without signing in. Outstanding: ChatGPT and Gemini histories and sending the submission.

## Before the window
The track choice, preferred stack and a rough time plan were discussed with an AI assistant and kept in
private notes. No repository or code existed. The workspace held only those notes when the build began.

## AI tools and models
| When | Tool / model | Used for |
|---|---|---|
| 12-23, from 09:52 | Claude Code desktop, Claude Sonnet 5.6 | Checkpoint A |
| 12-23, 09:52 to 09:54 | Two `web-fetch` subagents | Reading the challenge repo; Render and Neon free-tier pages |
| 12-23, after plan approval | Claude Code desktop, Claude Sonnet 5.6, medium effort | Checkpoint B |
| 12-23, afternoon | Claude Code desktop, Claude Sonnet 5.6; one `web-fetch` subagent | Checkpoint C; rereading the challenge spec |
| 12-23, evening | Google Stitch (used by the owner) | Four screen concepts and a design system, exported as a zip |
| 12-23, after Checkpoint D | Claude Code desktop, Claude Sonnet 5.6 | UI redesign from the Stitch concepts |
| 12-23, after UI approval | Claude Code desktop, Claude Sonnet 5.6, no subagents | Deploy and Checkpoint E |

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

- 12-23 C: rules live in `Domain/` (`Workflow`, `AttentionRules`, `Access`). The API sends the allowed moves and what each needs, so the React app keeps no copy of the rules.
- 12-23 C: attention is computed on read, so it cannot go out of date and needs no scheduled job.
- 12-23 C: `Stage` is an EF concurrency token (with an empty migration to record it), so two simultaneous moves cannot both save. Two simultaneous next-step edits: last one wins.
- 12-23 C, interpretations made by the assistant, for owner review: a new offer needs an amount; stepping back from Negotiating keeps the one on file; the amount cannot be changed in other stages. Notes are allowed on finished deals. Another agent's deal returns 404, the manager writing returns 403. Note, next step and reason are capped at 2000, 200 and 500 characters.
- 12-23 C: no new packages. shadcn/ui needs Tailwind, which this project lacks, so it is left for the UI checkpoint to decide. Lucide would fit but nothing needs icons yet. TanStack Table and Playwright are not justified yet.
- 12-23 C: `/api/status` reports the deployed commit (`RENDER_GIT_COMMIT`), so a deployment can be confirmed without dashboard access.

- 12-23 D: totals are computed in `Domain/PipelineSummary` and served by `GET /api/pipeline`, manager only. Empty stages are listed; Closed and Fell Through are shown but left out of totals.
- 12-23 D, interpretation by the assistant, for owner review: the manager's list is every Act now or Watch deal (overdue, no next step, stale or stuck), not only deals past the stuck limit.

- 12-23 UI: Stitch output is a visual reference only. Its HTML (Tailwind CDN, Material Symbols, mock data) was not reused; the export stays outside the repository.
- 12-23 UI: no new packages or framework change. Plain CSS with shared tokens; deal details uses the native `<dialog>` element. shadcn/ui would have required Tailwind, and nothing needed an icon set.
- 12-23 UI: the three Stitch fonts load from Google Fonts, with system fallbacks. Trade-off: visitors' browsers make a request to Google.
- 12-23 UI: one deal-row markup for Today, Pipeline and the manager list; CSS decides between stacked and column layouts, so the whole row stays one button.
- 12-23 UI, deviations from the concepts: no New Deal, Log Call, Flag, Complete, search or filters, deal codes, phone, lead source or timed due dates (no such data or feature; search is a stretch item in the plan). Real stage names replace the invented ones. No Upcoming table (the API's morning list ends at due today). No share-of-pipeline, average or active-volume figures (totals stay computed on the server). Note and next step remain two forms because they are two endpoints.
- 12-23 UI, further deviations: the details panel is modal over a dimmed list rather than beside a narrowed table; on phones the two views are tabs, not a drawer menu; stage labels are neutral so that colour means attention only; light theme only.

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

### Checkpoint C (local)
- `dotnet test`: 102 passed (every stage pair, each attention limit at its boundary, morning order, access rules). `npm run build` passed.
- Docker image against local PostgreSQL: a scripted run of 31 API checks passed, including refusals leaving history unchanged and 8 simultaneous moves producing one save. The script is not committed.
- Replaced the app container and restarted PostgreSQL: a changed deal's detail was byte-identical.
- Fresh database: all migrations applied and 30 deals seeded. The one `fail:` log line is EF probing for its migrations table.
- Browser at 375 px: stage move, note, a refused move from an outdated screen, manager read-only view; page width 375, no horizontal scroll.
- Not checked in the browser: saving through the next-step form (covered by the API run), closing and reviving through the UI, keyboard-only use, screen reader.

### Checkpoint C (production)
- Commit `5510f71` confirmed live through `/api/status`; database connected, 3 agents, 30 properties, 30 deals.
- Refused on production with no history change: other agent 404, manager 403, skipping to Closed 400, missing next step 400.
- Deal 15 (8074 Cedar Ave, synthetic): added a note, set a next step, moved Negotiating to Under Contract. Still shown in the live UI after a page reload.
- Redeploy: after commit `627e080` went live, deal 15's full detail matched the copy saved before the redeploy.

### Security check (C)
- The Render plugin's MCP server is installed but not authenticated, so it is not operational. No Render logs were read.
- The first failed deploy may have logged the database password: the local reproduction showed it in the exception message when the URI has a query string, which Neon's copied string normally does. Unconfirmed. Rotation is proposed and waits for the owner.
- Later on 12-23 the owner reset the Neon password and updated Render (reported by the owner; no secret seen by the assistant). This commit's deploy is used to confirm a fresh instance can connect.
- Confirmed: commit `5439039` went live with the database connected, and deal 15's history was unchanged. That the old password no longer works was not tested.

### Checkpoint D (local)
- `dotnet test`: 108 passed. `npm run build` passed.
- Docker image against local PostgreSQL: count and value for all 7 stages matched a separately written SQL query; flagged counts matched the deal list (12); agent 403, no user 400.
- Browser at 375 px as manager: table inside the viewport, 12 flagged cards, history opens with no forms, All deals shows 30. No console errors.
- Production (`08d39ed`): overview totals matched the live deal list (24 open, $5,027,500, 12 flagged); agent 403, no user 400, manager 200; manager screen showed the table and 12 flagged cards; deal 15's history unchanged.

### UI redesign (local, not deployed)
- `dotnet test`: 108 passed. `npm run build` passed. No backend, API or database file changed.
- Browser at 1280 px against local PostgreSQL: added a note, saved a next step, moved a deal; history showed all three. A move from an outdated panel was refused with the 409 message and added no history. The changes were still there after an app restart.
- Forms opened (not submitted) for Evaluating, Negotiating, Under contract, Closed and Fell through: required fields matched the rules.
- Manager: stage rows and totals matched `/api/pipeline` (24 open, $4,963,500, 11 flagged, local data); deal panel had no forms; manager write 403; other agent's deal 404.
- Keyboard focus: moves into the panel, stays after loading, returns to the row on close. Escape closes it.
- 375 px: no horizontal scroll on Today, Pipeline, details or manager; no control under 44 px on the agent screens checked.
- Screenshots in `docs/ui-review/`, compared by eye with the Stitch screens.
- Not checked: production, persistence after a redeploy, a real phone, other browsers, screen reader, measured contrast, submitting an offer, close, fall-through or revive through the new panel.

### Checkpoint E
- Owner approved the redesign and asked for commit, merge, deploy and Checkpoint E.
- UI commits `395b4b8`, `ca477d8`, then fixes `dc3d2bf`. Each was confirmed live through `/api/status`.
- Full results, fixes and unchecked items: `docs/CHECKPOINT_E.md`.

### Limitations after C
- The open deal and demo user are not in the URL: a reload returns to Daniel's Today list, and the phone's back button leaves the app.
- No pagination; history loads in full.
- No API tests in `dotnet test`; endpoint behaviour was checked by the script run only.

### Submission documentation (after checkpoint E)
- README rewritten; `docs/AI_LOG.md` and `docs/DECISION_LOG.md` drafted from the journal and Git history, with items needing the owner marked. Not committed, waiting for owner review.
- Audit: no real credentials in tracked files or history (the connection strings found are fake test values); `npm audit` and `dotnet list package --vulnerable` reported none. Commit author email is visible in history. The repository is still private.
- Redacted transcript copies and the submission checklist are kept outside Git.
- Owner supplied tool roles (ChatGPT, Gemini, Stitch, Claude Code; no Codex), their own contributions and problem statement. Approved about 3.5 focused hours as provisional at 16:50, excluding unaccounted ChatGPT and Gemini work.
- Owner decided the repository stays private until the final submission review.
- Owner confirmed applicant details (matched against the resume and GitHub) and the next-week order. Documentation committed and pushed to the private repository. Video handoff: `docs/VIDEO_HANDOFF.md`.
- Stitch screens and design system added to `docs/ai-history/stitch/` as the required history for that tool; the raw zip and HTML stay outside Git. ChatGPT and Gemini histories are still to be supplied: neither was signed in to the built-in browser and no local export was found.

## AI mistakes caught
- UI review reported that focus stayed in the deal panel, having tested only opening and closing. Checkpoint E found it dropped out after every save.
- UI: the first panel re-created its Close button when the deal loaded, so keyboard focus fell out of the dialog. Found by checking the focused element in the browser; the build had passed.
- UI: on a phone the manager's pipeline total broke in the middle of the number, and the Today rows had ragged columns on desktop. Both seen only in rendered screenshots.
- The first 409 message said "Reload and try again" although the screen had already reloaded itself. Seen in the browser check, reworded.
- Read configuration only as `Host=...` and told the owner to use that form, without handling the `postgresql://` URI that Neon shows by default. The first deploy crashed. Local tests used only the `Host=...` form, so they missed it.
- Added the Npgsql EF package without a version; it resolved to 11.0.0, which needs .NET 11. Restore failed; pinned to 10.x.
- First version pins mismatched EF Core patch versions, causing build warnings in the test project. Aligned.
- Assumed port 5433 was free; another container held it.
- The build passed, but container logs showed a missing Kerberos library error and a port override warning. Both fixed and logs rechecked.

## Transcripts
- 09:55 Export tested with the desktop app's session export: it writes a local zip holding the conversation and subagent transcripts.
- The raw export includes private notes and an account email. Review and redact before publishing, and disclose each redaction.
