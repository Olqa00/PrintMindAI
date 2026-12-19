# PrintMind AI

An AI-powered workspace for 3D-printing creators: manage projects and filaments, estimate printing costs, diagnose print failures, and prepare model listings with AI-assisted image and text tools.

**Status:** PM-001 complete / pre-implementation. Features described here are planned, not claims of a working product.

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

This is a documentation starter; no executable application exists yet. See [START_HERE.md](START_HERE.md) for setup and [AGENTS.md](AGENTS.md) for collaboration rules. The audit is complete. PM-002 (solution skeleton and CI) awaits approval in [the backlog](docs/BACKLOG.md).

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
