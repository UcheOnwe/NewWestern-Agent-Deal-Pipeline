# AI Log

## Tools I used

| Tool | Used for |
|---|---|
| ChatGPT | My technical planning partner, independent reviewer and engineering mentor: architecture, checkpoint results, implementation decisions, deployment, security, UI/UX and verification evidence |
| Claude Code desktop, Claude Sonnet 5.6 | Repository implementation, automated tests, deployment verification, debugging, documentation, and producing the walkthrough video around my recorded voice. Short-lived subagents read web pages. |
| Gemini | External research: real estate CRM usability, agent pain points, professional design references and free frontend tooling. Its library suggestions (shadcn/ui, TanStack Table, Lucide) were not adopted: the app uses React and plain CSS |
| Google Stitch | Four cohesive UI concepts and a design system that informed the final redesign |
| Whisper (run locally), Playwright, FFmpeg | Video only: timing my narration, recording the live app, editing. The voice is mine, cleaned up, with one stumble cut |

**How they fit together:** ChatGPT for strategy and review, Gemini for research, Stitch for design direction, Claude Code for building and proving it. I directed each step and approved each checkpoint.

Codex was not used. Before the 09:45 start I used ChatGPT to plan track choice, stack and checkpoints. No repository or code existed.

## Three prompts that mattered

1. **Plan first.** "Help me establish the core requirements, business logic, acceptance criteria and realistic feature scope." No code was allowed until the plan was marked approved. I approved it with changes: defer the demo reset, label the role switcher as demo, no alerts on closed or failed deals.
2. **Deployment failure.** "The initial deployment failed with exit status 139 ... Diagnose the root cause against our existing codebase." The crash was reproduced locally with fake values, fixed, tested and redeployed.
3. **UI redesign.** "Treat Stitch output as a design reference, not a replacement application. Never substitute mock data." The result kept the API and rules unchanged and left out mock-up features the app does not have.

## Where the AI was wrong

- **First deploy crashed.** It read only the `Host=...` connection format and told me to use that, ignoring the `postgresql://` URI Neon shows by default. Its local tests used only its own format. A URI with a query string also printed the password in the error. Caught by the failed Render deploy (exit 139); fixed to accept both and never echo the value. I then rotated the password.
- **Claimed a keyboard behaviour it had not tested.** It reported that focus stayed in the deal panel after testing only open and close. Final QA showed focus dropped out after every save. Fixed and re-checked.
- **Passing build, broken screen.** The manager's total broke mid-number on a phone. Only the rendered screenshot showed it.
- **Unpinned package.** It resolved to a version needing .NET 11, and the restore failed.

## How I verified the work

- 108 automated tests on the rules: every stage pair and each day limit at its boundary.
- A refusal script: 16 invalid or unauthorized requests, all rejected with history unchanged, locally and in production.
- Manager totals matched a separately written SQL query.
- Every form submitted in a real browser against a disposable database; totals reconciled before and after.
- Persistence: data survived a new container, a database restart and production redeploys.
- Screens checked at 320 to 1280 px.

Claude Code ran these checks and recorded them in the journal. I reviewed the live application and the verification results, and used ChatGPT as an independent reviewer of the evidence.

## What I did without AI

I selected the track, directed the technical workflow, approved architecture and product decisions, reviewed the live application, directed the design process, configured the infrastructure, rotated the database credentials and reviewed the verification results. AI advised on several of these; the decisions were mine. The repository code was written with AI.

I would not blindly trust AI-generated business logic, security-sensitive changes, database operations or deployment claims without appropriate verification.

## Full history

- **Claude Code:** redacted transcripts of all four sessions, with a list of redactions, attached to the submission.
- **Google Stitch:** [exported screens and design system](ai-history/stitch/).
- **ChatGPT and Gemini:** not full exports. A reconstructed summary (ChatGPT) and a curated record with excerpts (Gemini) are sent with the submission.

The [build journal](JOURNAL.md) was written as the work happened.
