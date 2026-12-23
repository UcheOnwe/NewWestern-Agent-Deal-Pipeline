# Working agreement

New Western intern build challenge, Track 2 (Agent Deal Pipeline).
Build window: 2026-12-23 09:45 CST to 2026-12-24 09:45 CST.

## Constraints
- The owner makes product and technical decisions. Do not write application code until `docs/PLAN.md` is marked APPROVED.
- Free tiers only. No paid services, API billing or extra usage.
- Synthetic data only. No secrets, personal data or private preparation notes in the repo.
- Build the smallest thing that meets `docs/PLAN.md`. New dependencies need a stated reason.
- Conserve AI usage: bounded tasks, targeted reads, no unrequested subagents for work that fits inline.

## Verification
- A claim of "works" needs a command run or a screen observed, recorded in `docs/JOURNAL.md`.
- Business rules live in pure C# (`Domain/`) with unit tests.
- Verify persistence after both a refresh and a redeploy.

## Git
- `main` stays deployable. Short branches: `feat/...`, `fix/...`, `docs/...`.
- Conventional Commits (`feat:`, `fix:`, `test:`, `docs:`, `chore:`), one per verified step.
- Tag each finished checkpoint: `checkpoint-a`, `checkpoint-b`, ...
- Commit and push only when the owner asks or has approved the checkpoint.

## Checkpoints
At each one: update "Current state" in `docs/JOURNAL.md`, record decisions, checks, limitations and real AI mistakes, export the transcript, then commit.
