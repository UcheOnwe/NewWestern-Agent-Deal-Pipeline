# Deal Pipeline

New Western intern build challenge, Track 2 (Agent Deal Pipeline). Work in progress: see `docs/PLAN.md`.
All people and deals are synthetic. The role switcher is a demo, not authentication.

## What it does
Agents get a Today list (overdue first), move deals between stages, add notes and set dated next steps.
The manager sees counts and value by stage, the stuck or slipping deals with reasons, and every deal's history, read-only. Rules are in `src/DealPipeline.Api/Domain/`.

## Running locally
Needs .NET 10 SDK, Node 22 and Docker.

```
docker compose up -d
npm --prefix web ci
npm --prefix web run build
dotnet run --project src/DealPipeline.Api
```

Open http://localhost:5012. Migrations run at startup; seed data is loaded only into an empty database.
For frontend hot reload, also run `npm --prefix web run dev`.

## Tests
`dotnet test`

## Deployment
`Dockerfile` and `render.yaml` (Render free web service) with Neon free PostgreSQL.
One environment variable: `ConnectionStrings__Default`, either a `postgresql://` URI or Npgsql `Host=...;Database=...` form.
