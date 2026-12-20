# PrintMind AI

An AI-powered workspace for 3D-printing creators: manage projects and filaments, estimate printing costs, diagnose print failures, and prepare model listings with AI-assisted image and text tools.

**Status:** PM-010 dashboard, cost calculator, print jobs and stock accounting, project catalog, filament inventory, printer management, responsive workspace shell, local persistence and API health checks. Use the top bar to switch themes. Dark mode is the default. The [Dashboard](http://127.0.0.1:5173/) combines current inventory and active printers with print history. Select a UTC period and currency. Charts appear after the first finalized job. Costs use the latest complete actual estimate per job in the selected currency. Refresh to see changes. AI operations are planned. Open [Projects](http://127.0.0.1:5173/projects) to manage designs and remixes. Archiving is read-only and has no restore action. Attachment names are metadata only. Open [Printers](http://127.0.0.1:5173/printers) to add a device manually or edit the A1 mini preset. Open [Filaments](http://127.0.0.1:5173/filaments) to register, search, edit or archive spools. Leave remaining grams blank for a full spool or enter zero for an empty one. Open [Print jobs](http://127.0.0.1:5173/print-jobs) and save a draft with whole-run estimates. Choose Plan and Start printing for a live run or Record a past print on a draft. Confirm actual usage once. View movements and make signed corrections under Filaments → Details. Keep spools active until all runs using them are finalized. Archived spools cannot accept usage or adjustments.

Open [Cost calculator](http://127.0.0.1:5173/cost-calculator) for manual estimates or select a job. Compare planned quantities with actuals after finalization. Estimates use current spool prices and printer power until explicitly saved. Review them before valuing past prints. Save rate defaults separately from snapshots. Energy and labor defaults apply per currency, wear applies per printer and currency. Enter zero for explicitly free components. Blank unknown rates can block pricing. No automatic exchange rates or taxes are applied.

## Why this project?

The product is inspired by the practical workflow of a maker using a Bambu Lab A1 mini, Bambu Studio and MakerWorld — including the time spent managing filament, troubleshooting prints and preparing appealing images and accurate English descriptions.

It is also a portfolio project demonstrating .NET backend architecture, web development, automated tests and responsible use of multimodal and generative AI.

## Product areas

- Projects, printers, filament inventory and print jobs
- Deterministic print cost estimation
- AI Print Doctor: evidence-based troubleshooting hypotheses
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

The [CI workflow](.github/workflows/ci.yml) is manual only. It tests Release with `dotnet test -c Release --no-build` after building. Local Debug tests passed during PM-002. Windows Code Integrity blocked Release test assembly loading (0x800711C7) on the development machine. See [verification notes](docs/AI_DEVELOPMENT_LOG.md). Do not disable system protections.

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
