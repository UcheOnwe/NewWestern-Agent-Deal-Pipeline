# Checkpoint E: tests, review, mobile and persistence QA

Run on 2026-12-23 against production commit `dc3d2bf`. Status: approved by the owner on 2026-12-23.

Destructive actions were tested on a separate, freshly seeded local database (`dealpipeline_e`).
Production was only read, or sent requests that must be refused.

## Acceptance criteria

| AC | Result | Evidence |
|---|---|---|
| 1 Own deals by stage, text attention labels | Pass | 24 rows for Daniel, grouped by stage. Closed and Fell Through show no attention label, by the approved rule that they never alert. |
| 2 Today order | Pass | Order comes from the server (unit tests); the screen groups it by level without reordering. |
| 3 Move, note, next step survive refresh and redeploy | Pass | Submitted through the UI locally. Kept after a new container and database restart. Production data identical across two redeploys. |
| 4 API rejects invalid moves and missing fields | Pass | `docs/verification/api_refusal_check.py`: 16 of 16 refused, history unchanged, on production and the production image. |
| 5 Manager totals, stuck list, read-only history | Pass | Totals equal `/api/pipeline`; deal panel has no forms. |
| 6 No cross-agent or manager writes | Pass | 404 and 403 in the same script. |
| 7 375 px, touch-sized controls, loading and error states | Pass in emulation | No horizontal scroll or control under 44 px at 320, 375 and 768 px. Not tried on a real phone. |
| 8 Unit tests | Pass | `dotnet test`: 108 passed. |
| 9 Public URL, README, logs, transcripts, video | Open | URL works without login. The rest is Checkpoint F. |

## Forms submitted through the UI (isolated data)

Offer (amount required), close, note on a closed deal, fall through (reason required), revive, and
Negotiating back to Offer made with a blank amount (kept $196,000). Empty required fields blocked
submission. Stage counts and values before and after reconciled to the dollar.

## Accessibility and responsive checks

- Computed text contrast on Today, Pipeline, details, move form and manager: no failures at 320, 768, 900 and 1280 px.
- No unlabeled field or unnamed button on those screens. No horizontal overflow at those widths.
- Keyboard: Tab reaches a deal, Enter opens it, Escape closes it and returns to the row.
- Focus after saving and after closing: see fixes below.

## Defects found and fixed

1. After saving a note, next step or stage move, keyboard focus fell to the page behind the panel. It now moves to the result message.
2. After closing a panel whose deal had moved, focus could be lost. It returns to the row, or to the page heading if the row is gone.
3. A network failure showed the browser's "Failed to fetch". It now says the server cannot be reached.

## Production

- Health 200; database connected; 3 agents, 30 properties, 30 deals.
- 30 deals, 93 history entries, 24 open, $5,027,500, 12 flagged: identical before the first deploy and after the second.

## Not checked

Real phone, Firefox and Safari, screen reader, contrast of non-text elements (measured for text only),
Render logs, Render cold-start appearance, and API tests inside `dotnet test`.

## Known limitations kept

- The demo user and open deal are not in the URL, so a reload returns to Daniel's Today list.
- The demo switcher is not authentication.
- Fonts load from Google Fonts.
- No search, pagination or demo data reset.
