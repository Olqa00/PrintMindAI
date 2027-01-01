# AI-assisted development log

## PM-019 — Background composition

Codex implemented manual and color-assisted masking, local patterns, library photo compositing, version history and review. Applied 20270101163750_AddBackgroundSettings to local PostgreSQL. EF reported no pending model changes. Linux Release build, formatting, MSTest and frontend results are recorded in [ADR 020](decisions/020-backgrounds.md). Local readiness returned 200 and OpenAPI exposed both routes. The library was empty. UI tests used a simulated canvas. No real print photo review, user approval of an output, segmentation model or paid service was involved.

## PM-018 — Local hardening

Codex added request checks, validated resource settings, restricted simulation input, adjusted mobile controls and added regression tests. Linux SDK and PostgreSQL tests, Vitest and browser measurements are recorded in [the checklist](HARDENING.md). The live proxy check caught a Host rewrite missed by the test server. Explicit Vite proxy options fixed it. No human review claimed. No remote AI calls or new dependencies.

Purpose: factual record of how AI assisted development, what the developer independently checked, and what changed. This is portfolio evidence; do not write imagined test results or reviews.

## Initial planning entry

- Activity: project ideation, prioritization and preparation of the starter documentation.
- AI tool: ChatGPT.
- AI contribution: proposed PrintMind AI, its architecture and product modules, drafted this starter package and suggested a safe manual-first MakerWorld strategy.
- User input: selected the 3D-printing idea, requested MakerWorld integration and photo enhancement/listing generation, and agreed to prepare a Codex starter pack.
- Verification: package structure/content checks during preparation only. No application implementation, provider call, test execution or real model evaluation has occurred.
- Pending human review: exact MVP, architecture, tool versions, data rights, access, provider/storage selection and cost limits.

## 2026-12-19 — PM-001 audit and decisions

- Codex reviewed the planning files, compared local tools with official releases and proposed the MVP boundaries. The owner explicitly approved scope, architecture, local access, file storage and the zero-cost AI approach. No independent code review is claimed.
- Windows x64. dotnet --info reported runtimes 8.0.19 and 10.0.15. dotnet --list-sdks returned no SDK. Git, Node.js, npm and Docker were unavailable on PATH. Some registry entries were inaccessible. No .git directory was present.
- Audit references, not pins: [.NET SDK 10.0.405](https://dotnet.microsoft.com/en-us/download/dotnet/10.0), [Git for Windows 2.56.1(2)](https://git-scm.com/install/windows), [Node 26.15.1 and npm 11.21.3](https://nodejs.org/en/download/archive/v26.15.1), [Docker Desktop 4.103.0](https://docs.docker.com/desktop/release-notes/), [PostgreSQL 18.7](https://www.postgresql.org/support/versioning/).
- Recorded ADRs 001–004 and 006 and aligned the planning documents. Job execution remains open. No application code, installation, build, application tests, live AI evaluation or publication. PM-002 requires separate approval.

## 2026-12-19 — PM-002 solution skeleton and manual CI

- The owner approved setup, free tools and phased pushes to the existing repository. Codex reused main and origin, installed Git 2.56.1.windows.2, .NET SDK 10.0.405 and Node 26.15.1 with npm 11.21.3. No independent review is claimed.
- Changes cover repository defaults, six .NET projects, health and error handling, React status UI with a Vite proxy, starter tests, manual CI and setup instructions.
- Fixed NU1605 by matching Microsoft.NET.Test.Sdk 18.4.0 to MSTest 4.3.3. dotnet restore and dotnet build -c Release succeeded. The verified build had zero warnings and errors.
- dotnet test --no-restore passed 2 dependency and 2 HTTP tests in Debug. Release test attempts hit Windows Code Integrity 0x800711C7 loading local assemblies. Release tests remain unverified. No policy changes made.
- npm ci, npm run lint, npm test (3 passed) and npm run build succeeded. HTTP checks returned 200 for the Vite page and Healthy via direct and proxied /health.
- No live provider calls, hosting or remote CI runs. PM-003 awaits approval.

## 2026-12-19 — PM-003 persistence and access

- The owner installed Docker Desktop and requested phased pushes on develop only. Codex configured Compose, EF Core, local secrets, scoped identity, readiness, the empty baseline migration and tests. No human code review is claimed.
- wsl -l -v showed docker-desktop running on WSL 2. Docker Engine 29.10.2 and Compose 5.8.1 served PostgreSQL 18.7 on 127.0.0.1:5432.
- Windows builds succeeded but native integration tests and database updates encountered Code Integrity 0x800711C7. No security settings changed. Used the official Linux SDK 10.0.405 image for verification.
- Linux dotnet build -c Release produced zero warnings and errors. dotnet test --no-build -c Release excluding Docker passed 2 unit and 4 integration tests. A separate dotnet vstest Docker category run passed 1 Testcontainers test with a disposable database.
- The first database update probed the absent history table before creating it. Applying Baseline succeeded. The second update reported no pending migrations. Recreating the Compose container with the same volume preserved one history row. The API listened on 127.0.0.1:5080 and GET /health/ready returned 200.
- No domain tables yet. Verify row ownership with the first persisted feature. No remote CI or paid provider calls. PM-004 awaits approval.

## 2026-12-19 — PM-004 responsive workspace

- The owner approved both themes, dark by default, and free frontend dependencies. Codex implemented nine routes, responsive navigation, shared UI controls, theme storage, live health checks and a decorative SVG illustration. Business features remain planned.
- The frontend uses React Router, Lucide, Tailwind and shadcn CSS with local components. npm run lint passed. npm test passed 9 tests in 2 files. npm run build passed with module directive warnings from React Router and Lucide.
- Browser checks covered desktop and 390 x 844 layouts, theme persistence, mobile navigation, Escape focus return, offline API and live connectivity. Fixed initial focus scrolling the header offscreen and a wrapping mobile brand. Tests shim missing jsdom dialog methods. No physical device testing or independent human review claimed.
- No AI service calls or remote CI runs. Next issue pending approval is PM-005.

## 2026-12-19 — PM-005 printer management

- The owner approved manual entry, an editable A1 mini preset, local migration and phased develop pushes. Codex implemented domain validation, scoped use cases, EF mapping and migration, API contracts, React forms, tests and documentation.
- The [Bambu Lab A1 mini Quick Start Guide, page 22](https://cdn1.bambulab.com/documentation/Quick%20Start%20Guide%20for%20A1%20mini%20Combo.pdf#page=22) confirms 180 × 180 × 180 mm. Average power remains unspecified. No automatic seeding.
- Applied AddPrinters locally. A repeat update reported no pending migrations. Checked the migration history and an empty printer list. ArchivedAtUtc determines archive status. Archives remain readable. Testing historical job links awaits PM-008.
- Linux Release build passed with zero warnings and errors. dotnet test passed 7 unit tests. dotnet vstest passed 8 integration tests including Testcontainers, invalid requests and foreign-owner access. npm run lint, npm test (12 passed) and npm run build succeeded with existing use client warnings.
- Windows compiled the API but Code Integrity blocked native Debug and Release startup. Used the Linux build via a Docker port bound to host loopback. Browser checks used disposable PostgreSQL for preset creation, reload, editing, mobile light-mode details and archive confirmation. Removed test containers. Verified the development proxy returned HTTP 200 and an empty list against the local database.
- No paid AI calls, remote CI runs or independent human review claimed. PM-006 awaits approval.

## PM-006 — Filament inventory (2026-12-19)

- Implemented spool validation, owner-scoped persistence, HTTP contracts, searchable inventory, filters, stock summaries and metadata editing. Stock movements remain planned for PM-008.
- Applied 20261219185300_AddFilamentSpools locally with dotnet ef database update. A repeat run had no pending migrations.
- Linux SDK container (Windows Code Integrity limitation): Release build with no warnings or errors, dotnet test 14/14 unit tests, dotnet vstest 11/11 integration tests including PostgreSQL Testcontainers.
- npm run lint, npm test (17/17) and npm run build succeeded. Vite reported use client directive warnings in dependencies.
- Verified creation, reload, price per kg, low stock and metadata editing in the browser against a disposable database. Local preview returned HTTP 200 for printers and empty filament inventory after switching to the development database.
- No paid AI calls or new dependencies. Remote CI and independent review remain unverified.

## PM-007 — Project catalog (2026-12-20)

- Added project validation, owner-scoped operations, persistence, HTTP API, React catalog, filters, remix attribution and filename metadata. Links are never fetched automatically.
- Applied 20261219193329_AddProjects locally via dotnet ef database update. A second run found no pending migrations.
- Linux SDK Release build passed with zero warnings and errors. dotnet test passed 26 unit cases. dotnet vstest passed 14 integration cases with PostgreSQL Testcontainers including archive and owner isolation.
- Browser on disposable storage verified remix creation, reload, attribution, filenames and the archive prompt. Archive completion was verified via API tests.
- Removed emitted JS copies and configured noEmit. After providing missing jsdom dialog methods in the test, npm test passed 21 cases. ESLint and npm run build passed.
- No new dependencies or paid calls. Remote CI and independent review unverified.

## Backend conventions and diagnostics after PM-007

- Preserved the existing owner changes in a separate commit. Split C# types, introduced application interfaces and registration, updated EditorConfig, and marked Arrange, Act and Assert phases in MSTest and Vitest.
- The initial PostgreSQL tests detected a model mismatch. The local filament endpoint returned 500 because two mass properties had lost private setters during the earlier cleanup. Restored setters, explicitly configured both properties and asserted persisted weights. No new database migration was needed.
- Linux SDK Release build passed with zero warnings and errors. The whitespace check, 29 unit cases and 14 PostgreSQL/API integration cases passed. Frontend lint, 21 tests and production build passed.
- A temporary Aspire instance received the request event and elapsed time without the query marker. The local dashboard, database readiness and three catalog endpoints responded with HTTP 200 after the fix. No paid calls, remote CI result or human review claimed.

## Required C# braces

- Applied IDE0011 to 41 single-statement branches and loops in 15 C# files, excluding generated migrations. Confirmed that the remaining non-whitespace source text was unchanged.
- Added the style check to manual CI and documented the convention. The local IDE0011 and whitespace checks passed in the Linux SDK container. Release build passed with zero warnings and errors, along with 29 unit and 14 integration tests.

## Structured logging across layers

- Added the approved Logging.Abstractions dependency, injected typed loggers in three services and repositories, configured logging levels and centralized unhandled exceptions. Domain is unchanged.
- The initial check found missing trace correlation and repository events. After adjusting logging levels and rebuilding, a temporary Aspire dashboard received three events under a single trace ID for each successful create across all three modules. Repeated archive produced only the request event for printers and filaments. The test marker in input and query strings was absent.
- Normalized the ProblemDetails trace ID after a test showed an activity ID mismatch. Verified one sanitized error event for a simulated unhandled exception.
- Linux SDK Release build succeeded with no warnings or errors. IDE0011 and whitespace checks passed. All 29 unit and 16 integration tests passed with PostgreSQL Testcontainers. No paid calls, remote CI runs or independent review claimed.

## Filaments CQRS pilot

- Replaced FilamentService with three command handlers and two query handlers, scoped registrations, a dedicated no-tracking read port, and spool snapshots. Kept the shared database, routes, module ownership and HTTP contracts. No new packages or schema migrations.
- Fixed nullable registration test types. Linux SDK Release rebuild with warnings treated as errors passed. The two formatting checks, 35 MSTest unit cases, 18 integration cases with PostgreSQL Testcontainers and 5 targeted Vitest cases passed.
- Compared active and archived inventory JSON before and after the local API update using in-memory digests. Both matched. Database readiness, all three catalog routes and Aspire responded with HTTP 200.
- No paid calls, remote CI runs or independent review claimed. Other modules await explicit approval.

## CQRS rollout for Printers and Projects

- Replaced both services with ten scoped handlers. Added owner-filtered, no-tracking readers and snapshots. Preserved PATCH power semantics, remix attribution, attachment names and idempotent archiving. No additional packages or database migrations.
- The Linux SDK Release rebuild with warnings treated as errors succeeded. The two formatting checks, 44 unit tests, 20 integration tests with PostgreSQL Testcontainers, 21 Vitest tests, ESLint and the frontend production build passed.
- Compared in-memory digests for the three active lists and three archives before and after the local API update. All six responses matched. Readiness and Aspire responded with HTTP 200.
- No remote CI run, paid calls or independent review claimed. PM-008 awaits approval.

## PM-008 — Print jobs and auditable stock

- Implemented approved lifecycle, CQRS handlers, transactional row locks, job and movement API, React editor, finalization and corrections. Applied migration 20261220191141_AddPrintJobsAndMovements locally, repeated the update and verified the history.
- Linux SDK container Release build passed with warnings as errors. dotnet format whitespace and IDE0011 checks passed. MSTest passed 54 unit and 23 integration tests including PostgreSQL concurrent retry, competing jobs and insufficient second spool.
- npm run lint, npm test (23 passed) and npm run build passed. Vite reported dependency use client warnings. Local API returned 200 for readiness and jobs. Six active/archived catalog JSON digests matched before and after the API update. Browser smoke covered the empty job list and editor without submitting local data. Browser end-to-end writes and remote CI were not verified.
- No paid calls or independent review claimed. PM-009 awaits approval.

## PM-009 — Cost calculator

- Added manual and job-based calculations, per-currency settings, per-printer wear, explicit snapshots and history. No currency conversion. Current spool and printer defaults can differ from historical inputs. Reviewed rounding against FR-05 and corrected early component rounding before release.
- Applied 20261220192519_AddPricing locally, repeated the update and verified migration history. Release build with warnings as errors passed in the Linux SDK container. dotnet format verified imports, whitespace and IDE0011 after correcting import order.
- MSTest passed 65 unit tests. PostgreSQL Testcontainers passed 27 integration tests before the rounding correction. All five integration cases matching Pricing passed again after the correction. Local preview confirmed two 0.004 USD costs sum to 0.01 USD displayed. Catalog, job and pricing reads matched across the last API update.
- npm run lint, npm test (25 passed) and npm run build succeeded with dependency use client warnings. Browser previews returned 26.00 PLN for 30% markup and 28.57 PLN for 30% margin on a 20 PLN example without persisting user data. Saves verified via integration tests. No paid calls, remote CI run or independent human review claimed. PM-010 awaits approval.

## PM-010 — Dashboard

- Added the scoped CQRS query, EF Core read projections, API, React filters, metrics, quick actions and operational lists. Installed MIT-licensed Recharts 3.11.3 and matching react-is 19.3.1. No database migration. The reader aggregates owner-scoped job and pricing JSON in memory, which needs profiling before large deployments.
- Linux SDK container Release build passed with warnings as errors. dotnet format verified whitespace and IDE0011. MSTest passed 71 unit and 28 PostgreSQL integration tests, including competing snapshot prices, owner isolation, missing currency and invalid filters. Local API returned 200 and existing catalog, job and pricing responses matched across the update.
- Corrected optional editor state after TypeScript diagnostics. npm run lint, npm run build and npm test (27 passed) succeeded. Vite reported dependency use client warnings. Browser checks covered local empty activity, all time, EUR, light and dark themes, 375px layout and opening a new job without saving. Populated activity tested with test fixtures, no visual check of populated charts on the owner's empty job history.
- No paid calls, fabricated AI events, remote CI run or independent human review claimed. PM-011 awaits approval.

## PM-011 — Local Creator Studio

- Implemented local image storage, project and job assignment, automatic and manual covers, trash, restore, purge and immutable originals with separate PNG thumbnails. Installed SkiaSharp 4.159.0 and Linux native assets. Applied 20261220201218_AddMediaLibrary and verified PostgreSQL migration history after restart.
- Linux SDK Release build with warnings as errors and dotnet format checks passed. MSTest passed 81 unit and 31 integration tests after restarting Docker. Media tests used isolated temporary directories and PostgreSQL. Tested JPEG, PNG, WebP, byte preservation, corrupt input, limits, cover replacement, owner restrictions and purge confirmation.
- npm run lint and npm run build passed with existing use client warnings. A Dashboard test exceeded five seconds during restart. All 29 tests passed with two workers and again with default npm test. Verified the loopback Vite route, readiness, library and limits via HTTP, writable host bind mount and matching API assembly checksum. No manual browser upload to the owner's library. No remote CI, independent review or paid AI calls claimed.
- Storage is local and requires coordinated backups. Trash has no automatic expiry. PM-012 awaits approval.

## PM-012 — Local image editor

- Codex implemented versioned edits, Canvas previews, SkiaSharp rendering, review, cover selection and export. Applied AddImageEdits to local PostgreSQL. No external image processing, model calls or MakerWorld retrieval.
- Linux Docker Release build with warnings as errors, whitespace and brace checks passed. MSTest passed 85 unit and 34 integration tests. Two logging tests initially failed because the disposable test environment omitted appsettings.json. Restoring that file and running the entire integration suite resolved both failures.
- Frontend lint and production build succeeded with dependency build warnings. Vitest passed 32 tests. Local readiness and gallery endpoints responded successfully.
- Synthetic images verify pixel operations and export. The local gallery was empty. Visual review on real prints remains pending. Each saved render consumes additional disk space. Background removal is deferred.

## PM-012A — Project photo input

Codex added local paste, drop and file selection with preview and a separate upload after project save. Existing covers are preserved. No URL retrieval. ESLint, production build and seven project tests passed. Browser clipboard behavior on real photos still needs human review.

## PM-013 — Local AI simulations

- Codex implemented listing and diagnosis ports, strict local fixtures, development-only CQRS diagnostics, structured logs and owner-scoped metadata history. Applied 20261221122637_AddAiOperations locally. EF reported no pending model changes.
- Linux Docker Release build with warnings as errors, whitespace and IDE0011 checks passed. MSTest passed 86 unit and 39 integration tests. Both capabilities exercised success, malformed JSON, invalid schema, refusal and timeout against disposable PostgreSQL. Production routes returned 404 and unsafe configuration failed startup.
- ESLint and frontend build passed with existing dependency directive warnings. One dashboard test exceeded five seconds under concurrent load. All 37 Vitest tests passed with one worker and the unchanged timeout. Production JS contained neither diagnostic path.
- Local Development API and Vite proxy returned 200 for history. An unsupported Live scenario returned 400. The dashboard links to simulation history in development. Structured log delivery to the Aspire UI was not visually verified.
- No live provider, credentials, external image processing or paid calls. Model quality remains unevaluated. Diagnostics report terminal status only. The external quota is zero, local simulation runs are unmetered.

## PM-014 — MakerWorld listing drafts

- Codex added local English and Polish templates, project and photo selection, editable print job facts, Markdown preview, version comparison, restoration and review. Applied 20261221124340_AddListingDrafts locally. EF reported no pending model changes.
- Linux Docker Release build with warnings as errors, whitespace and IDE0011 checks passed. The first integration binary lacked the new listing test. After a non-incremental build the targeted lifecycle passed and the full suites passed 90 unit and 40 integration tests.
- ESLint, production build and 42 Vitest tests passed. Dependency directive warnings remain. Local listings API and Creator Studio returned HTTP 200. No manual publication review or browser verification on real projects.
- No live provider, image analysis, translation or publication. Synthetic fixtures validate behavior only. Human judgment is required before accepting any text. Export remains in PM-015.

## PM-015 — Publication review and export

- Codex added local draft and approved downloads, attribution and version checks, gallery ordering, image encoding, individual documents, ZIP and metadata history. Applied 20261221173923_AddPublicationExports locally. No pending EF changes. No external calls, AI generation, new libraries or publishing.
- Linux Docker Release build with warnings as errors passed. 95 unit tests passed. The first integration run passed 40 tests and failed the new publication case. The test client sent both media and publication header values. After correcting that fixture, both publication tests passed in a targeted run, including the added standalone document and JPEG/WebP case. The other 40 were not rerun after this test-only change.
- ZIP assertions covered ordered PNG dimensions, safe paths, attribution, manifest and history. Frontend lint and production build passed with existing dependency warnings. Under parallel load one dashboard test timed out. A repeat with the unchanged timeout passed 45 Vitest tests.
- Local API history and Creator Studio returned HTTP 200. No manual browser review of drag gestures or real publication assets. History records preparation only. Local approval does not establish licensing rights or platform compliance.

## PM-016 — Local Print Doctor

- Codex implemented reported evidence, optional print job context, local photo references, versioned attempts and bilingual reports. Applied 20261221175909_AddDiagnosisRevisions locally. No pending EF changes.
- Reviewed the public Simplify3D print quality guide and Prusa elephant foot documentation linked from ADR 018 and individual rules. Rules v1 uses reported categories and selected settings. The owner assesses relevance. No pixel analysis, real model, paid service or change to device settings.
- Linux Docker Release build with warnings as errors, whitespace and IDE0011 checks passed. MSTest passed 116 unit and 43 integration tests including a PostgreSQL case lifecycle. Frontend lint and production build succeeded with existing dependency directive warnings. After fixing independent reanalysis to retain manually entered printer and material, 50 Vitest tests passed.
- Development API and Print Doctor page returned HTTP 200. Automated cases verify behavior on synthetic data. No manual browser review or real print diagnostic accuracy evaluation. PM-017 remains pending approval.

## PM-017 — Offline evaluation and Development history

- Codex added a dedicated MSTest project with 22 synthetic predicates. Both normal local runs passed 22/22. No live model or paid requests. A negative control in a disposable copy changed the expected title prefix. L01, L03, L04 and L05 failed and the process exited with code 1. This control was excluded from normal history.
- Exercised private mode with two synthetic examples outside the checkout. Both passed. A separate CI-mode run ignored an intentionally nonexistent private input directory. No owner fixtures used.
- Applied 20261221184504_AddEvaluationHistory to local PostgreSQL. Imported two synthetic reports through the Development API and read back 22 successful checks per run. Original report files remain ignored. No human scores or manual visual verification.
- Release build, whitespace and brace checks passed in Linux Docker. Local MSTest passed 116 unit tests, 45 integration tests and one offline evaluation test. Frontend lint, build and 52 Vitest tests passed with existing bundler directive warnings. The first public workflow passed on [phase 9](https://github.com/Olqa00/PrintMindAI/actions/runs/51027209302).
- This suite measures repeatable behavior on small synthetic inputs. It does not assess real model accuracy, image understanding or human usefulness.

## Entry template (copy for each meaningful task)

### YYYY-MM-DD — PM-XXX: task title
- Problem / desired outcome:
- AI tool and model if known:
- Useful prompt/context:
- AI proposal or changes made:
- Alternatives considered:
- What I personally verified:
- Problems I discovered and corrected:
- Decisions accepted/rejected and why:
- Files/commit/PR:
- Test commands and observed output:
- AI evaluation evidence (if applicable):
- Remaining risks and unknowns:
- Next step:

## Suggested reflection questions

- What did the agent accelerate, and what still required my own expertise?
- Did its proposal include unsupported assumptions or security bugs?
- How did I validate domain rules, test quality and architecture?
- Which task was improved by multimodal AI versus deterministic code?
- How did I handle AI failures, privacy and cost trade-offs?

Do not attach private prompts, credentials, source images without rights, confidential employer code or misleading performance claims. Use real examples from this project, not fabricated professional achievements.
