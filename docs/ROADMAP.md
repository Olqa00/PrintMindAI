# Roadmap

PM-001 completed the decision audit. PM-002 delivered the local skeleton. PM-003 passed locally in Linux containers. Native Windows Code Integrity still blocks some assemblies. Automated public CI was enabled in PM-017. PM-004 delivered the responsive shell. PM-005 delivered printer management. PM-006 delivered filament inventory. PM-007 delivered the project catalog. PM-008 delivered print jobs and stock accounting. PM-009 delivered the cost calculator. PM-010 delivered the dashboard. PM-011 delivered the local media library. PM-012 delivered the local versioned photo editor. PM-012A delivered project photo paste and drop. PM-013 delivered local AI simulations and development diagnostics. PM-014 delivered versioned MakerWorld listing drafts. PM-015 delivered local publication review and downloads. PM-016 delivered local Print Doctor cases. PM-017 delivered the offline evaluation harness. PM-018 completed [local hardening](HARDENING.md). Public deployment remains blocked. PM-019 delivered [local background composition](decisions/020-backgrounds.md). PM-020 awaits approval. The MVP uses labeled simulations with a USD 0 additional spending limit. Real AI evaluation requires a separate decision and is outside the current plan. Planning baseline: 8 weeks, 10–15 hours/week (~80–120 hours total), adjustable. This is a target, not a promise: use an end-to-end thin slice, defer V2 items rather than ship a broken or poorly evaluated MVP. Work on one small reviewed issue at a time.

The initial conversation proposed core management first, then Print Doctor, Assistant, RAG and product tools. Since Creator Studio became a flagship feature later, this roadmap deliberately brings its first working slice forward. The earlier features remain in the backlog, not silently removed.

| Week | Outcome | Main issues |
|---|---|---|
| 1 | Review requirements, choose access model, scaffold approved solution, PostgreSQL, CI baseline, shell UI | PM-001–004 |
| 2 | Printers, material spools and projects; validated CRUD and integration tests | PM-005–007 |
| 3 | Print jobs, stock accounting, cost calculator and simple dashboard | PM-008–010 |
| 4 | Creator Studio: safe photo upload, original/derived versions, deterministic image enhancement | PM-011–012 |
| 5 | AI adapter + validated listing draft, review/export; AI Print Doctor thin slice, prepare evaluation fixtures | PM-013–016 |
| 6 | Test/evaluate both flagship flows, error states, secure local/demo behavior, documentation | PM-017–018 |
| 7 | Stretch: generated backgrounds or creator metrics and/or tool-calling assistant; choose based on actual progress | PM-019–022 |
| 8 | Freeze MVP, release readiness, demo video, portfolio README; only stretch if all MVP gates pass | PM-023, optional later issues |

## Release gates

- **G0:** product owner accepts scoped MVP, ADRs for access, structure, image storage and AI budget; local tools verified.
- **G1:** reproducible skeleton, database migrations, CI builds, basic data tests.
- **G2:** cost and stock logic tested; a project/job can be created and viewed; no fake dashboard statistics unless labeled demo.
- **G3:** upload/processing pipeline and original-preserving edit, listing draft review/export, diagnosis (provider or clearly marked mock); safe error handling and validation.
- **G4:** documented AI evaluation, limits/ownership review, reproducible demo and portfolio evidence. If real AI was not approved/run, explicitly mark that limitation.
- **G5 (V2):** optional richer Creator Studio, analytics, real-data assistant + RAG, and authorized imports; gated by quality and budget.

## V2 / V3 sequence

After MVP: PM-019 generated backgrounds; PM-020 advanced content/instructions; PM-021 metrics; PM-022 assistant; PM-024 knowledge base; PM-025 3MF import; PM-026 ideas/optimization; PM-027 permitted integration research. Choose priority based on user feedback and effort instead of building all at once.

## Portfolio presentation

A 2–3 minute demo: create a project, show inventory and cost, improve a sample photo and review an AI listing, diagnose a failed print with explicit uncertainty. Include one real controlled failure, test summary and honest explanation of AI/human collaboration.

Keep demo fixtures synthetic or owned/authorized. No secrets, private account metrics or unlicensed models in a public repo. Consider a public fake-provider demo and optional private live AI installation; clearly distinguish them.
