# Decision Log

## The user and the problem, in my own words

Real estate acquisition agents managing numerous deals need a reliable way to know which deals require immediate attention, what action comes next and whether opportunities are slipping away. Managers also need visibility into the overall pipeline without interfering with individual agent workflows.

## Five decisions

1. **Product: what counts as neglect.** *Options:* any edit resets the clock, or only real contact. *Why:* only a note or stage move is a touch. Rescheduling is not, so a date cannot be pushed to hide a neglected deal. Limits differ by stage (3 days while negotiating, 7 for a new lead).
2. **Technical: where rules live.** *Options:* repeat them in React, or keep them in C#. *Why:* one copy in `Domain/`, unit tested. The API tells the screen which moves exist and what each needs. Flags are computed on read, so there is no scheduled job and nothing goes out of date.
3. **Technical: conflicting edits.** *Options:* last save wins, or detect it. *Why:* stage is a concurrency token and each move states the stage it started from. A stale screen gets a 409 and refreshes. Next-step edits are still last-save-wins.
4. **Hosting: one container plus a managed database.** *Options:* separate frontend and API, a database file in the container, or Render plus Neon. *Why:* one URL and one deploy. The free container's disk is temporary, so data lives in Neon.
5. **UI: Stitch as reference.** *Options:* adopt its Tailwind HTML, or restyle the working app. *Why:* restyling kept tested behaviour and added no packages. Mock-up features with no data or backend were left out.

## Assumptions

- One agent owns each deal; the manager reads but does not edit.
- The day limits are guesses. With real data they would be tuned per stage or per market.
- Value is the offer once made, otherwise list price. After-repair value and repairs are labelled estimates.
- All "today" logic uses Central time. Agents elsewhere would need their own time zone.

## What I cut

Real sign-in, creating or importing deals, drag and drop, email alerts, AI-drafted messages, conversion analytics, search and filters, and demo reset. The core is seeing what needs attention, acting on it and keeping it.

## What broke

- First deploy: exit 139 on the database connection string (see the AI log). Reproduced locally, fixed, redeployed, password rotated.
- Keyboard focus lost after saving; a phone layout split a dollar total; a network error showed "Failed to fetch". All found in browser QA and fixed.

## Hosting and cost

Render free web service and Neon free PostgreSQL: $0 a month. The app sleeps after 15 idle minutes (about a minute to wake).

At 1,000 users tomorrow (reasoned, not load tested): the security model fails first, since anyone can edit anything. Then the single small instance and the free database quota, made worse because deal lists load every row without pagination.

## If I had one more week

Server-side business rules, stage validation and access checks are in place, with 108 tests passing. Next, in order:

1. **Production-grade authentication and role-based authorization.** The access rules exist; they need a real identity behind them before real data goes in.
2. **Expanded API integration testing and structured error logging**, so changes are safe and failures are visible.
3. **Search, filtering and pagination** for larger deal portfolios.
