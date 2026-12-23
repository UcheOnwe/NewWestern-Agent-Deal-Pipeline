# Video production handoff

For a fresh session. Application development is finished: do not change code or features.

## State
- Live: https://deal-pipeline-tlxm.onrender.com (first load after 15 idle minutes takes about a minute).
- Code: `main`, application last changed in `dc3d2bf`; tag `checkpoint-e`. Repository is private.
- 108 tests pass. Verification: `docs/CHECKPOINT_E.md`.
- Build window: 2026-12-23 09:45 to 2026-12-24 09:45 CST. The video should be made and sent inside it.

## Requirement
3 to 5 minutes, screen recording with the owner's own voice, as an unlisted YouTube, Loom or similar link. Cover:
1. User and problem in the owner's words, about 30 seconds (`docs/DECISION_LOG.md`).
2. Core flow live on the deployed URL, not slides.
3. One decision to be proud of and one cut.
4. One place the AI was wrong and how it was caught (`docs/AI_LOG.md`).
5. What comes next: authentication and roles; API tests and error logging; search, filters and pagination.

## Workflow the owner wants
1. Write a natural narration script and a matching shot list.
2. The owner records the narration.
3. Use the recording to time screen captures, edits, transitions and light annotations.
4. Focus on the live application, business value, implementation and verified results.

## Demo data
- Live changes persist and are visible to reviewers; there is no reset. Plan which synthetic deal to change
  on camera and rehearse on a local copy (`README.md`).
- Alerts depend on dates relative to the seed day, so take counts from the screen, not from documents.
- Claim only what is recorded: not tested on a real phone, Firefox, Safari or a screen reader; no sign-in.

## Remaining after the video
Add the link to `README.md`, finalize working hours, grant reviewer access, send the submission.
The owner keeps the local checklist at `submission/CHECKLIST.md`.
