# PrintMind AI

## Local backgrounds

With the PM-019 migration applied, open Creator Studio → Photo Library, select a photo and choose **Replace background**. Add a second authorized library photo for Custom or use one of twelve procedural designs. Nothing is sent to an AI service.

Paint the print in teal. Color selects matching pixels across the entire image. For a uniform backdrop select its color and invert the selection. Check holes and thin parts with zoom and pan. Approve the mask, pick a design and save for review. Reopen the photo, compare the final PNG against the original and approve or reject it. Only approved versions can be exported. Use **Reopen mask and background** for another version.

The binary mask uses at most 2048 pixels on its longest edge. Fine edges may look jagged. Preview colors can differ from the final render. Choose PNG without resizing for lossless export. Removing a custom source leaves the saved PNG intact but requires a replacement for new edits. Unsaved masks are lost on close. See [ADR 020](docs/decisions/020-backgrounds.md).

An AI-powered workspace for 3D-printing creators: manage projects and filaments, estimate printing costs, diagnose print failures, and prepare model listings with AI-assisted image and text tools.

**Status:** PM-017 offline evaluation, Print Doctor, publication downloads, versioned listing drafts, local AI simulations, project photo paste and drop, photo editor, local media library, dashboard, cost calculator, print jobs and stock accounting, project catalog, filament inventory, printer management, responsive workspace shell, local persistence and API health checks. Use the top bar to switch themes. Dark mode is the default. The [Dashboard](http://127.0.0.1:5173/) combines current inventory and active printers with print history. Select a UTC period and currency. Charts appear after the first finalized job. Costs use the latest complete actual estimate per job in the selected currency. Refresh to see changes. Development only: open [AI diagnostics](http://127.0.0.1:5173/ai-diagnostics) from Settings with both Vite and the Development API running. Choose a capability and scenario, then run a synthetic sample. The history shows the latest 20 persisted operations. No credentials, external calls or model evaluation. The API rejects nonzero AI budgets, live mode and external calls. Open [Creator Studio](http://127.0.0.1:5173/creator-studio) → Listing Generator. Choose English or Polish, an active project and one to ten project photos. Optionally select a print job and correct its estimates and actuals. The simulated template preserves supplied text without translation or image analysis. Save edits explicitly before changing views. Send a saved description to review, then confirm approval locally. Drafts offers section comparison and restoration as a new version. Regeneration uses current project data and submitted technical fields. Open Publication to select a listing. Choose originals or approved edits, drag to reorder or use the buttons. The first image is the cover. Download a labeled DRAFT or a locally APPROVED file. Only ZIP includes images. Choose JPEG, PNG or WebP and optional maximum edge. PNG ignores quality. The 256 MiB ZIP limit applies to the complete archive. History records preparation, not confirmation of a browser save. No publishing or automatic platform validation. Open [Projects](http://127.0.0.1:5173/projects) to manage designs and remixes. Archiving is read-only and has no restore action. Attachment names are metadata only. Paste or drop a local JPG, PNG or WebP in the form. Saving uploads it after the project is saved. The first photo becomes the cover. Check Creator Studio before retrying an interrupted upload. Open [Printers](http://127.0.0.1:5173/printers) to add a device manually or edit the A1 mini preset. Open [Filaments](http://127.0.0.1:5173/filaments) to register, search, edit or archive spools. Leave remaining grams blank for a full spool or enter zero for an empty one. Open [Print jobs](http://127.0.0.1:5173/print-jobs) and save a draft with whole-run estimates. Choose Plan and Start printing for a live run or Record a past print on a draft. Confirm actual usage once. View movements and make signed corrections under Filaments → Details. Keep spools active until all runs using them are finalized. Archived spools cannot accept usage or adjustments.

Open [Cost calculator](http://127.0.0.1:5173/cost-calculator) for manual estimates or select a job. Compare planned quantities with actuals after finalization. Estimates use current spool prices and printer power until explicitly saved. Review them before valuing past prints. Save rate defaults separately from snapshots. Energy and labor defaults apply per currency, wear applies per printer and currency. Enter zero for explicitly free components. Blank unknown rates can block pricing. No automatic exchange rates or taxes are applied.

## Local photo storage

Open [Creator Studio](http://127.0.0.1:5173/creator-studio) to select or drop up to ten authorized photos. Each file uploads separately. Check the per-file errors after a partial upload. Link a photo to a project and optionally a matching print job now or later. The first active image is the default project cover. Select a different cover from its preview. Trash retains files until confirmed permanent deletion. Original downloads may include location metadata.

Apply the AddMediaLibrary migration before starting the API. On Windows the default storage root is `C:\PrintMindAIData\Storage`. Set `Media__Root` to an absolute private directory outside the web root and repository to override it. The container uses `/media-store`. Keep the mount writable only by trusted users. Back up the directory and PostgreSQL together with uploads and mutations paused.

For a new Docker setup, publish the API for linux-x64 outside the repository and set `PRINTMIND_PUBLISH_DIR` to that absolute publish directory. Optionally set `PRINTMIND_MEDIA_DIR` to a different absolute host directory. With the local PostgreSQL password configured, run `docker compose -f docker-compose.yml -f docker-compose.media.yml up -d postgres api`. Do not start a second API on port 5080. The optional Compose API service does not configure Aspire credentials.

Limits can be lowered with `Media__MaxBytes` (26214400), `Media__MaxPixels` (50000000) and `Media__MaxFiles` (10 per UI selection). Static JPEG, PNG and WebP only. The longest dimension cannot exceed 32768 pixels. The server processes one file per request. A failed permanent deletion can be retried from Trash. Files and database records are separate resources. After an abrupt shutdown check storage for orphaned files before cleanup. Never edit stored originals directly.

## Local photo editor

Open a library photo and select **Edit original**. Enter the crop in EXIF-oriented source pixels, then flip, rotate and resize. Output area must fit the original pixel count. Keep crop proportions enabled to avoid stretching. Canvas shows a reduced preview. Compare against the original using the slider or side by side. Save a version, reopen the photo and inspect the server-rendered PNG before approving or rejecting it. Reopen any edit recipe to start another version from the immutable original. Rejected edits stay in history. Delete the parent photo permanently from trash to remove all versions.

Only approved edits can be exported or used as edited project covers. Download one JPEG, PNG or WebP or select up to ten approved versions for ZIP (256 MiB encoded payload limit). JPEG uses white behind transparent pixels. Maximum edge only shrinks images. Save named color and export presets locally in this browser. Removing browser data removes those presets. No AI, segmentation, external processing or background generation runs here.

Apply the AddImageEdits migration before running this version. Backups must include the media directory. Each saved edit adds a full PNG, so check free disk space when editing high-resolution photos.

## Why this project?

The product is inspired by the practical workflow of a maker using a Bambu Lab A1 mini, Bambu Studio and MakerWorld — including the time spent managing filament, troubleshooting prints and preparing appealing images and accurate English descriptions.

It is also a portfolio project demonstrating .NET backend architecture, web development, automated tests and responsible use of multimodal and generative AI.

## Product areas

- Projects, printers, filament inventory and print jobs
- Deterministic print cost estimation
- [Print Doctor](http://127.0.0.1:5173/print-doctor) — start a case with one to five authorized local photos and an optional print job. Uploading immediately saves an independent library image. Select the main symptom and explicitly assess relevance. Rules v1 suggests checks for twelve categories and abstains if evidence is unclear. Simulation v1 only echoes reported observations. Both modes use local processing without image analysis. Report guidance is available in English or Polish. User text is preserved. Record changes for a retest and an outcome when closing a case. Reanalysis appends a version. No printer commands, stock changes or external requests. See [ADR 018](docs/decisions/018-print-doctor.md).
- AI Creator Studio: image editing, listing drafts and publication checks
- Creator Analytics: manually imported metrics and transparent AI insights
- AI Assistant: read-only tools over real application data
- Knowledge base and grounded technical answers (RAG)
- Integrations: authorized import/export, initially without a dependency on an undocumented MakerWorld API

## Technology baseline

ASP.NET Core Web API, C#, React, TypeScript, PostgreSQL, EF Core, labeled AI fakes (USD 0 additional spend, OpenAI planned only), optional pgvector in a later milestone, MSTest, Testcontainers, Docker Compose, GitHub Actions. Modular monolith / hexagonal architecture.

## Getting started

Use .NET SDK 10.0.405, Node 26.15.1 and npm 11.21.3. Follow [local PostgreSQL setup](docs/LOCAL_DATABASE.md) for migrations and database readiness. Full tests need Docker. No AI key is required. On Windows PowerShell use npm.cmd if npm.ps1 is restricted.

From the repository root, start the API in one terminal.

```sh
dotnet restore
dotnet build -c Release --no-restore
dotnet test --no-restore
dotnet run --project src/backend/PrintMindAI.Api
```

In a second terminal run the frontend checks and start Vite.

```sh
cd src/frontend
npm ci
npm run lint
npm test
npm run build
npm run dev
```

Open [the dashboard](http://127.0.0.1:5173/). Vite proxies /health to [the loopback API](http://127.0.0.1:5080/health). Stop each process with Ctrl+C. OpenAPI is available at /openapi/v1.json in Development.

The [CI workflow](.github/workflows/ci.yml) runs on pushes and pull requests targeting develop or main in this public repository. Manual dispatch is also available. Private visibility skips the jobs. Critical synthetic evaluation failures block CI. Run `dotnet test tests/PrintMindAI.EvaluationTests -c Release` locally. See [evaluation instructions](docs/AI_EVALUATION.md) and [Development history](http://127.0.0.1:5173/ai-evaluation). Local Debug tests passed during PM-002. Windows Code Integrity blocked Release test assembly loading (0x800711C7) on the development machine. See [verification notes](docs/AI_DEVELOPMENT_LOG.md). Do not disable system protections.

## Documentation

- [Project brief](docs/PROJECT_BRIEF.md)
- [Requirements](docs/REQUIREMENTS.md)
- [Architecture proposal](docs/ARCHITECTURE.md)
- [Roadmap](docs/ROADMAP.md)
- [Backlog](docs/BACKLOG.md)
- [AI evaluation](docs/AI_EVALUATION.md)
- [AI development log](docs/AI_DEVELOPMENT_LOG.md)

## Portfolio evidence (planned)

A reproducible local demo, meaningful tests and CI, a short demo recording, architectural decision records, examples of AI outputs including failures, evaluation results, and factual documentation of what AI suggested versus what the developer verified.

No license, live hosting URL or production readiness is claimed yet; choose these explicitly before public release.


## Local diagnostics

See [local structured logs](docs/LOCAL_DATABASE.md#local-structured-logs) for optional Aspire setup and [backend conventions](docs/ARCHITECTURE.md#backend-conventions) for the shared formatting profile.
