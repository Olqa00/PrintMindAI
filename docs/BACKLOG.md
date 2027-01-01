# Backlog

PM-001 and PM-002 are complete with the PM-002 verification limitation recorded below. PM-003 is complete. PM-004 is complete. PM-005 is complete. PM-006 delivered filament inventory. PM-007 delivered the project catalog. PM-008 delivered print jobs and stock accounting. PM-009 delivered the cost calculator. PM-010 delivered the dashboard. PM-011 delivered the local media library. PM-012 delivered the local versioned photo editor. PM-012A delivered local paste and drop in project forms. PM-013 delivered local AI simulations with development diagnostics. PM-014 delivered bilingual simulated MakerWorld drafts. PM-015 delivered local publication review and downloads. PM-016 delivered local Print Doctor cases. PM-017 delivered the offline evaluation harness. PM-018 completed [local hardening](HARDENING.md). Public deployment remains blocked. PM-019 delivered [local background composition](decisions/020-backgrounds.md). PM-020 awaits approval. Later issues remain planned. Creating external issues requires owner approval. Labels: mvp, v2, v3; feature, setup, quality, research. Items can be split further after scope review.

| ID | Stage | Title | Depends on | Req. |
|---|---|---|---|---|
| PM-001 | MVP | Read-only project audit and implementation decisions | — | NFR-05 |
| PM-002 | MVP | Approved solution skeleton and CI | 001 | NFR-05/07 |
| PM-003 | MVP | Persistence and access baseline | 002 | FR-12, NFR-01 |
| PM-004 | MVP | Frontend shell and design system | 002 | NFR-06 |
| PM-005 | MVP | Printer management | 003/004 | FR-01 |
| PM-006 | MVP | Filament spool inventory | 003/004 | FR-02 |
| PM-007 | MVP | Project catalog and model links | 003/004 | FR-04 |
| PM-008 | MVP | Print jobs and auditable stock accounting | 005–007 | FR-03/04 |
| PM-009 | MVP | Deterministic cost calculator | 006–008 | FR-05 |
| PM-010 | MVP | Dashboard | 005–009 | FR-11 |
| PM-011 | MVP | Secure photo upload and asset versions | 003/007 | FR-06 |
| PM-012 | MVP | Original-preserving image enhancement | 011 | FR-07 |
| PM-012A | MVP | Paste or drop a project photo | 011 | FR-06 |
| PM-013 | MVP | AI capability ports and deterministic fakes | 003 | NFR-02/03/04 |
| PM-014 | MVP | Listing drafts | 011/013 | FR-08 |
| PM-015 | MVP | Review and publication export | 012/014 | FR-09 |
| PM-016 | MVP | AI Print Doctor | 011/013 | FR-10 |
| PM-017 | MVP | AI quality evaluation | 014/016 | NFR-03 |
| PM-018 | MVP | Security, resilience and UX hardening | 003–017 | NFR-01/02/04/06/08 |
| PM-019 | V2 | Generated photo backgrounds | 012/013 | FR-13 |
| PM-020 | V2 | Advanced listings and instruction builder | 014/015 | FR-14/15 |
| PM-021 | V2 | Creator analytics and reviewed screenshot import | 007/013 | FR-16 |
| PM-022 | V2 | Real-data assistant and tool calling | 006/009/013 | FR-17 |
| PM-023 | MVP | Portfolio demo, documentation and release gate | 015–018 | NFR-07 |
| PM-024 | V2 | Knowledge base and RAG | 013/022 | FR-18 |
| PM-025 | V2 | Authorized 3MF metadata import | 007/011 | FR-19 |
| PM-026 | V2/V3 | Ideas and print optimization | 009/022/025 | FR-20 |
| PM-027 | V3 | MakerWorld/Bambu integration authorization research | 007 | FR-21 |

## Implementation cards

### PM-001 — Project audit and decisions (completed 2026-12-19)

Owner approved FR-01–12 and ADRs 001–004 and 006 in [decisions](decisions/). See [audit evidence](AI_DEVELOPMENT_LOG.md). No scaffold generated.

- Inspect available SDK, Git, Node.js, npm, Docker, project files without modifying or installing anything.
- Review requirements and identify conflicting or open decisions; propose versions, layer names, authorization/storage approaches and scope.
- Acceptance: present plan and high-priority questions, obtain explicit owner approval, record accepted ADRs. No code generated during initial review.

### PM-002 — Skeleton and CI (2026-12-19)

Local builds, Debug MSTest, frontend tests and HTTP smoke checks passed. Windows Code Integrity blocked Release tests. The manual-only workflow was pushed without running it. See [verification notes](AI_DEVELOPMENT_LOG.md).
- Initialize approved .NET solution and React project, repository rules, lint/build/test pipelines, example config and folder layout.
- Acceptance: backend/frontend build commands and starter tests run or blockers documented; dependency direction preserved; no secrets committed. Do not push/create external repo without approval.

### PM-003 — Persistence/access baseline (completed 2026-12-19)

See [setup](LOCAL_DATABASE.md) and [verification](AI_DEVELOPMENT_LOG.md). Linux Release passed. Native Windows integration tests remain blocked by Code Integrity.
- EF Core PostgreSQL, approved local DB/container configuration, initial migration, DB tests, chosen owner/access model.
- Acceptance: new DB can migrate; protected resources use server identity, or local-only app binds to localhost; access policy documented and tested. No public live mode without auth.

### PM-004 — Frontend shell
- Responsive sidebar, project screens skeleton, loading/empty/error UI, reusable form components and API client.
- Acceptance: meaningful navigation, accessible labels/keyboard flow, English UI, explicit demo states; no decorative filler.

### PM-005 — Printers (completed 2026-12-19)
- Create/list/update/archive; domain constraints on dimensions/power, history preservation.
- Acceptance: positive/negative CRUD tests, inaccessible resources denied under authenticated mode.

### PM-006 — Filaments (completed 2026-12-19)
- Spool record, material/color, remaining vs purchased grams, price and low stock.
- Acceptance: validated quantities/currency, low stock state, persisted round-trip; tests include negative input.

### PM-007 — Projects (completed 2026-12-20)
- Project CRUD, description, owned attachment metadata, external model URL (MakerWorld link).
- Acceptance: valid typed project data, safe link handling, no external fetch, owner scope preserved.

### PM-008 — Jobs and stock (completed locally)
- Create job with estimates and per-spool material; finalize actual consumption incl. failure/waste, maintain movement audit.
- Acceptance: transactional nonnegative changes, retry/finalize idempotency, multi-spool and insufficient-stock tests.

### PM-009 — Cost calculation (completed locally)
- Pure domain calculator and UI; material, power/time/tariff, wear, labor/packaging, markup or margin.
- Acceptance: exact decimal-based calculations; missing values flagged; test edge cases including zero, negatives and invalid margin; snapshot stored inputs.

### PM-010 — Dashboard (completed locally)
- Aggregate actual data: recent projects/jobs, low stock, cost summaries, recent AI operations.
- Acceptance: dashboard values checked against seed inputs, empty/error states, mock fixtures labeled.

### PM-011 — File pipeline (completed locally)
- Validate file signatures, content, size/dimensions; immutable original, authorized reads, version records, delete policy.
- Acceptance: reject unsafe/corrupt formats, oversized files; verify ownership, preview original, no raw path exposure.

### PM-012 — Safe image editing (completed locally)
- Crop, resize, lighting/contrast options; foreground masking/background removal only if approved library is ready, otherwise defer and label.
- Acceptance: keep original unchanged, save output version, before/after compare/reject; synthetic fixture checks for correct dimensions/pixel operations.

### PM-013 — AI adapter (completed locally)
- Define capability-specific input/result ports, deterministic fake(s), no live adapter under the USD 0 policy; timeouts, schema checks, status, usage and quota.
- Acceptance: real calls disabled, no credentials required. Simulated invalid JSON, refusal and timeout cases are handled and tested. Defer provider setup to a separately approved issue.

### PM-014 — AI listing draft (local simulation)
- Generate an editable English or Polish MakerWorld draft from known project facts and authorized photo; mark unknown features/settings.
- Acceptance: output validated, known attributes preserved, unknowns not invented; persistence/revision and user review work; test both evidence-rich and missing-context cases.

### PM-015 — Publication export (completed locally)
- Approve draft, image selection and export to Markdown/ZIP with safe names, includes attribution where applicable.
- Acceptance: unapproved items cannot be labeled publication-ready; export opens locally and contains intended assets; unsafe paths prevented. No publish API.

### PM-016 — Print Doctor (local rules and simulation)
- Submit authorized failure photo plus printer/material/settings, receive structured hypotheses, evidence, uncertainty, missing facts, suggested tests.
- Acceptance: unrelated/ambiguous photo does not lead to unsupported certainty, provider failures handled; history visible; tests with fakes and optional reviewed real evaluation.

### PM-017 — Evaluation harness (offline scope complete)
- Build fixed owned/synthetic case set; add automatic schema/grounding checks and reviewer sheet; run mock tests and real evaluation only with consent/budget.
- Acceptance: metrics, sample counts, versions, failures and limitations recorded; no made-up results.

### PM-018 — Hardening
- Review isolation, upload safety, quotas, failure recovery, prompt injection, logs, keyboard interactions, mobile layout, CI.
- Acceptance: documented checklist with actual evidence; high-severity issues fixed or release blocked, no public unauthorized AI.

### PM-019 — Background generation
- Compose an approved mask over local procedural or library backgrounds. Compare, reject and retain provenance. Real generation is deferred.
- Acceptance: foreground preserved, originals intact, disallowed distortion flagged by review, history and export use selected version. Real generation opt-in.

### PM-020 — Advanced content and instructions
- Templates for MakerWorld, Etsy, Vinted, Printables; multilingual versions, score with public rubric, assembly steps from supplied facts/photos, PDF/Markdown export.
- Acceptance: platform-specific text, accurate known facts, no invented hardware/steps, review required; no false ranking claims.

### PM-021 — Creator analytics
- Link owned publications; manual metrics/CSV and optional screenshot extraction reviewed before saving; comparative trend and AI insights.
- Acceptance: dates/definitions/units retained, missing metrics not invented, calculations in backend, AI cites relevant numbers, no scraping.

### PM-022 — Assistant
- Read-only tools (project, stock, estimate) with schema, owner scope and call cap; explain calculated results and missing inputs.
- Acceptance: “ten lanterns” scenario has correct totals from tool output, insufficient stock distinguished, cross-owner access denied, injection/unknown tool rejected.

### PM-023 — Portfolio release
- Run gate checks, documents, setup reproducibility, screenshots/demo video, honest status; optional separate private real-AI demo.
- Acceptance: actual test command/results and AI evidence visible; no secrets/unlicensed assets; record deployment limitations, obtain approval before publishing.

### PM-024 — RAG
- Ingest allowed docs, chunk/embed, pgvector retrieval, grounded responses with verifiable source references.
- Acceptance: query with answer cites valid source; absent-answer abstains; untrusted doc instructions ignored; evaluated retrieval/answer sample.

### PM-025 — 3MF import
- Upload authorized file and parse supported metadata read-only; safe archive limits; allow missing or unsupported data.
- Acceptance: safe sample imports known metadata, hostile/malformed archive rejected, no assumption all profiles include time/mass or same metadata.

### PM-026 — Optimizer and ideas
- Combine inventory and known printer limitations to recommend project ideas or controlled slicer experiments; links to owned catalog only unless authorized integration exists.
- Acceptance: explicit assumptions, unknowns and evidence; no unsupported exact settings, not a slicer replacement.

### PM-027 — External API research
- Check current official documentation and terms, contact provider if needed, confirm permission/rate limits, data rights; propose adapter and fallback.
- Acceptance: documented access decision and proof/limitations. If unavailable, keep manual workflow; no circumventing protection or assuming undocumented API access.

## Issue template

```markdown
## Goal
## Requirement IDs
## Dependencies
## Scope / out of scope
## Acceptance criteria
- [ ]
## Test plan
## Review & decisions
## Actual result / blockers
```
