# Agent Deal Pipeline

A deal pipeline that tells an acquisition agent what to do today and shows their manager where deals are stuck.

**Live URL:** https://deal-pipeline-tlxm.onrender.com (no login; the first load after 15 idle minutes takes about a minute)  
**Track:** 2, Agent Deal Pipeline (New Western intern build challenge)  
**Video walkthrough:** https://youtu.be/SZky9VzGzKY (unlisted, 4 min 19 s)

All people and deals are synthetic. The "Demo view as" switcher is a demonstration aid, **not authentication**.

## The problem

Daniel, an agent, juggles about 30 live deals across a spreadsheet, texts and sticky notes, and deals slip. Priya, their manager, cannot see where anything stands without asking. The app answers "what do I do today?" and "where is the pipeline and what is stuck?"

## What to click

1. You start as **Daniel** on **Today**: deals grouped into Act now, Watch and Due today, each with its reason.
2. Open a deal. Move its stage, add a note or set a dated next step, then reload: it is still there.
3. Open **Pipeline** to see all of Daniel's deals by stage.
4. Switch to **Priya**: count and value by stage, stuck or slipping deals with reasons, and read-only history.

Changes on the live site are saved and visible to everyone who visits.

## Rules

| Stage | Forward to | Back to | No touch for more than | In stage for more than |
|---|---|---|---|---|
| Lead | Evaluating | | 7 days | 14 days |
| Evaluating | Offer made | Lead | 5 | 10 |
| Offer made | Negotiating, Under contract | Evaluating | 3 | 7 |
| Negotiating | Under contract | Offer made | 3 | 10 |
| Under contract | Closed | Negotiating | 7 | 30 |

Every open stage can also move to Fell through, which can be revived to Evaluating. Backward moves, fall-through and revive need a reason; a new offer needs an amount; a move into an open stage needs a next step dated today or later.

**Act now** means the next step is overdue or missing. **Watch** means stale or stuck. Only a note or a stage move counts as a touch, so pushing a date cannot hide neglect. Dates use America/Chicago. The day limits are assumptions, not observed business data.

## Key decisions

- The server owns the rules and tells the screen which moves exist; flags are computed on read.
- A move carries the stage it started from, so an outdated screen gets a refusal instead of overwriting.
- One Docker app on Render with PostgreSQL on Neon, both free.

Details: [decision log](docs/DECISION_LOG.md).

## Architecture

```
Browser (React + TypeScript, built by Vite)
        │  JSON over /api
ASP.NET Core (.NET 10), one container on Render (free, Ohio)
  Api/     endpoints and access checks
  Domain/  pure C# rules: workflow, attention, access, totals
  Data/    EF Core + Npgsql, migrations, seed
        │
PostgreSQL on Neon (free)
```

Monthly cost at this scale: $0. Migrations run at startup, and seed data loads only into an empty database, so a redeploy does not overwrite changes.

## Running locally

Needs the .NET 10 SDK, Node 22 and Docker.

```
git clone https://github.com/UcheOnwe/NewWestern-Agent-Deal-Pipeline.git
cd NewWestern-Agent-Deal-Pipeline
docker compose up -d
npm --prefix web ci
npm --prefix web run build
dotnet run --project src/DealPipeline.Api
```

Open http://localhost:5012. The local database listens on 127.0.0.1:5439 with no password, and `appsettings.Development.json` already points to it.

For a hosted database set one variable, `ConnectionStrings__Default`, to a `postgresql://` URI or an Npgsql `Host=...;Database=...` string. For frontend hot reload, also run `npm --prefix web run dev`.

## Tests

```
dotnet test
```

108 tests: every allowed and refused stage move, each attention limit at its boundary, morning-list order, access rules, manager totals, seed import and connection-string handling.

Endpoint behaviour is checked separately by a script that only sends requests the API must refuse, so it changes nothing (Python 3):

```
python docs/verification/api_refusal_check.py http://localhost:5012
```

Browser, responsive and persistence checks are recorded in [Checkpoint E](docs/CHECKPOINT_E.md). Screenshots are in [docs/ui-review](docs/ui-review/).

## AI usage

ChatGPT for planning and review, Gemini for research, Google Stitch for UI concepts and Claude Code for implementation and verification. See the [AI log](docs/AI_LOG.md), the [Stitch output](docs/ai-history/stitch/) and the [build journal](docs/JOURNAL.md).

## Known limitations

This is a demonstration, not a production system.

- No authentication: anyone with the URL can act as any user and change data.
- No pagination, search or demo data reset; histories load in full.
- The selected user and open deal are not in the URL, so a reload returns to Daniel's Today list.
- Two people editing the same next step at once: the last save wins.
- API endpoints are not covered by `dotnet test`.
- Not tested on a real phone, in Firefox or Safari, or with a screen reader.
- Free hosting sleeps when idle. Fonts load from Google Fonts.
- Seed dates are relative to the day of seeding, so more alerts appear as the data ages.
