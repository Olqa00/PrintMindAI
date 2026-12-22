# Architecture

Accepted baseline in [ADR-001](decisions/001-solution-architecture.md). Detailed API, data model and execution choices remain proposals.

## Backend conventions

See [ADR-007](decisions/007-composition-and-logging.md). Keep one named top-level type per matching C# file, including records, enums and exceptions. Exclude generated migrations. Use file-scoped namespaces. Always use braces for C# conditionals and loops, including single statements and early returns. Alphabetize imports (System first), types, and members within each visibility and purpose group. Sort independent local declarations only when initialization, validation order, disposal and readability are preserved. Keep positional parameters and ordered operations stable. Use Arrange, Act and Assert comments in MSTest, repeating action and verification sections for multi-step scenarios.

After restoring the solution, run `dotnet format style --diagnostics IDE0011 --no-restore` followed by `dotnet format whitespace --no-restore`. Add `--verify-no-changes` to each command for the same checks as CI. The repository EditorConfig defines shared C# style. Member order and test structure require review.

## Style

Modular monolith with hexagonal boundaries, one ASP.NET Core deployment initially, React web client and PostgreSQL. Separate domain/application/infrastructure responsibilities logically and avoid a large number of projects until a clear need. A single DB instance is enough; modules own their tables and do not write each other's data directly.

```mermaid
flowchart TD
  UI[React + TypeScript] --> API[ASP.NET Core API inbound adapter]
  API --> APP[Application use cases]
  APP --> DOM[Domain rules]
  APP --> PORT[Outbound ports]
  PORT --> DB[PostgreSQL / EF Core]
  PORT --> FILE[File / object storage]
  PORT --> AI[AI provider adapters]
  PORT --> EXT[Authorized external integration adapters]
  WORK[Background job worker] --> APP
  DB -. future vector retrieval .-> RAG[Knowledge Base]
  RAG --> APP
```

Dependency direction in source: infrastructure/API depend on application contracts, application depends on domain, domain does not depend on them.

## CQRS for Filaments, Printers and Projects

[ADR-008](decisions/008-filaments-cqrs.md) describes the five directly injected handlers, the write repository and the read adapter. [ADR-009](decisions/009-catalog-cqrs.md) extends the same pattern to Printers and Projects. Each module has three commands and two queries.

## MVP solution layout

```text
PrintMindAI/
  PrintMindAI.slnx
  AGENTS.md
  README.md
  docs/
  src/
    backend/
      # Four production projects
      PrintMindAI.Api/
      PrintMindAI.Domain/
        Printers/ Filaments/ Projects/ PrintJobs/ Pricing/
        CreatorStudio/ PrintDoctor/
      PrintMindAI.Application/
        Printers/ Filaments/ Projects/ PrintJobs/ Pricing/
        CreatorStudio/ PrintDoctor/ Dashboard/ Abstractions/
      PrintMindAI.Infrastructure/
        Persistence/ Ai/ Images/ Storage/ Integrations/

    frontend/
      src/
        features/
        components/
        api/
        routes/
  tests/
    PrintMindAI.UnitTests/
    PrintMindAI.IntegrationTests/
    fixtures/
  .github/workflows/
  docker-compose.yml
```

Later add modules for Analytics, Assistant and KnowledgeBase. Consider splitting by module into assemblies if complexity justifies it, rather than doing it immediately. Prefer vertical use-case folders within layers, explicit DTOs, and interfaces only at meaningful boundaries. Confirm whether to use MSTest or another runner only if the owner changes the agreed stack.

## Candidate data model

Each owned record carries OwnerId from the first persistence migration; derive identity through server-side ICurrentUser, never from arbitrary client input. UUID or another consistent immutable identifier; UTC timestamps. The MVP uses a fixed local owner.

| Entity | Important fields / relations |
|---|---|
| Printer | Id, OwnerId, Name, Model, build dimensions, default power (optional), Archived |
| FilamentSpool | Id, OwnerId, Material, Color, Label, NetInitialGrams, RemainingGrams, PurchaseCost, Currency, LowStockThreshold |
| FilamentMovement | Id, SpoolId, JobId optional, delta grams, reason, deduplication key, OccurredAt |
| Project | Id, OwnerId, Title, Description, Status, external links, print notes |
| PrintJob | Id, ProjectId, PrinterId, Status, estimated/actual time, finalizedAt |
| JobMaterial | Id, JobId, SpoolId, estimated/actual grams |
| CostEstimate | Id, ProjectId or JobId, snapshot inputs/rates, cost components, currency, optional markup/margin, createdAt |
| Asset | Id, OwnerId, ProjectId, ParentOriginalId optional, storage key, mime, size, dimensions, checksum, asset type, provenance, review status |
| ListingDraft | Id, ProjectId, TargetPlatform, Language, revision, title/description/tags + known print facts, source references, review status |
| Diagnosis | Id, ProjectId optional, AssetId, printer/material/settings snapshot, validated diagnosis output, prompt/model version, status |
| AiJob | Id, OwnerId, type, status, input references, idempotency key, retry/error metadata, output reference, timestamps |
| AiUsage | Id, AiJobId, provider/model, usage where known, estimated cost if available, timestamp |
| ExternalPublication (V2) | Id, ProjectId, platform, external id/link, supplied author/license |
| MetricSnapshot (V2) | Id, publicationId, observedAt, optional metrics, source/manual-review status |
| KnowledgeDocument/Chunk (V2) | Source metadata, authorized document reference, chunk text + embedding, scope |

See [ADR 011](decisions/011-pricing.md) for calculation rules. CostSnapshots stores immutable input and result JSON. PricingRates uses the empty printer UUID for global rates. Inventory movements are auditable; enforce nonnegative stock and idempotent finalization in a transaction. Archive instead of deleting referenced printers/spools. See [ADR 010](decisions/010-job-accounting.md). The Jobs module stores plan and result snapshots as jsonb and movements as relational rows.

## API proposal

REST JSON, consistent validation/error responses. Route and DTO casing to be confirmed. File content uses multipart and authorized retrieval, not oversized base64 JSON.

| Method | Route | Purpose |
|---|---|---|
| GET/POST | /api/v1/printers | List/create |
| GET/PATCH | /api/v1/printers/{id} | Read details or update supplied fields. Explicit null clears power. |
| POST | /api/v1/printers/{id}/archive | Archive while retaining read access. |
| GET/POST | /api/v1/filaments | List/create spools |
| GET | /api/v1/filaments/{id} | Read spool |
| PUT | /api/v1/filaments/{id}/details | Edit metadata without changing stock |
| POST | /api/v1/filaments/{id}/archive | Archive spool |
| GET/POST | /api/v1/filaments/{id}/movements | History and confirmed adjustment |
| GET/POST | /api/v1/projects | List/create |
| GET/PUT | /api/v1/projects/{id} | Project detail/full update |
| POST | /api/v1/projects/{id}/archive | Archive a project (read-only afterwards) |
| GET/POST | /api/v1/projects/{id}/jobs | List/create print jobs |
| GET/POST | /api/v1/jobs | History and draft creation |
| GET/PUT | /api/v1/jobs/{id} | Read or edit |
| POST | /api/v1/jobs/{id}/plan or /start | Advance job |
| POST | /api/v1/jobs/{id}/finalize | Idempotent finalization |
| GET | /api/v1/dashboard | Owner-scoped activity, current inventory and costs per [ADR 012](decisions/012-dashboard.md) |
| GET/POST | /api/v1/cost-estimates | List snapshots or calculate and save a new one |
| POST | /api/v1/cost-estimates/preview | Calculate without saving |
| GET/PUT | /api/v1/cost-estimates/settings | Read or update currency and printer defaults |
| GET/POST | /api/v1/images | Owner library or trash, one validated multipart upload per request |
| GET | /api/v1/images/limits | Effective selection and file limits |
| GET | /api/v1/images/{id}/versions/{versionId} | Owner-scoped stream, optional download |
| GET, POST | /api/v1/evaluations | Development only. Read latest 100 imports or import a complete synthetic report up to 64 KiB with X-PrintMind set to evaluation |
| GET | /api/v1/diagnoses or /api/v1/diagnoses/{id} | Latest owner cases or a single case history |
| POST | /api/v1/diagnoses or /api/v1/diagnoses/{id}/analyze | Save a new local assessment with X-PrintMind set to doctor |
| POST | /api/v1/diagnoses/{id}/attempts | Append a trial or outcome with expectedVersion and the same header |
| GET | /api/v1/listings/{id}/exports | Owner-scoped history of prepared downloads |
| POST | /api/v1/listings/{id}/exports | Prepare ZIP or individual document for current revision with X-PrintMind set to publication |
| GET | /api/v1/listings or /api/v1/listings/{id} | Latest snapshots or full owner-scoped revision history |
| POST | /api/v1/listings or /api/v1/listings/{id}/regenerate | Create a simulated MakerWorld snapshot from project facts, selected photo IDs and optional job corrections |
| PUT | /api/v1/listings/{id} | Append an edited revision using expectedVersion |
| POST | /api/v1/listings/{id}/Review, /Approve or /Restore | Append a status change or restore a revision as a new draft |
| GET | /api/v1/ai/diagnostics | Development only. Latest 20 owner-scoped simulation records |
| POST | /api/v1/ai/diagnostics | Development only. Run a synthetic scenario with X-PrintMind set to simulation |
| POST | /api/v1/images/{id}/assign or /cover | Link project and optional job, or select cover |
| POST | /api/v1/images/{id}/trash or /restore | Reversible removal |
| DELETE | /api/v1/images/{id}?confirmed=true | Purge a trashed image and its versions |
| POST | /api/v1/images/{id}/edits | Render a pending PNG and persist its recipe per [ADR 014](decisions/014-editor.md) |
| POST | /api/v1/images/{id}/versions/{versionId}/approve or /reject | Review a pending edit once |
| POST | /api/v1/images/{id}/cover?versionId={versionId} | Select approved render for project cover |
| POST | /api/v1/images/export | Encode approved edits for single or ZIP download |
| POST | /api/v1/projects/{id}/listing-drafts | Generate/queue draft |
| PATCH | /api/v1/listing-drafts/{id} | Edit / review |
| POST | /api/v1/projects/{id}/exports | Export approved package |
| POST | /api/v1/diagnoses | Analyze print photo |
| GET | /api/v1/ai-jobs/{id} | Status/result |
| POST | /api/v1/assistant/messages (V2) | Grounded tool-based interaction |
| POST | /api/v1/publications/{id}/metrics (V2) | Add reviewed metrics |

For long AI tasks use a queued/persisted job and 202 + status route; simple synchronous tasks may be used for thin MVP if bounded and documented. Never block HTTP indefinitely. Avoid abusive retries, duplicate paid calls and replayed updates. No external URL fetch by default.

## Ports and adapters

Application defines small capability interfaces: IImageStorage, IImageEnhancer, IListingGenerator, IPrintDiagnostician, IAiHistory, optional IBackgroundGenerator, IKnowledgeRetriever and IExternalModelImporter. Use typed inputs/results, cancellation, provider-agnostic errors, dependency injection; implement OpenAI adapter only after validating model/endpoint capabilities in official docs and agreeing budget. Provide deterministic fake per capability; not only one giant generic IAIService.

### Creator Studio pipeline
1. Upload, inspect file signature, decode safely, store original under generated key; remove unnecessary EXIF in export metadata.
2. Apply deterministic crop/lighting/resizing; if segmentation is selected, keep mask and composite foreground on new background. Avoid full-image regeneration by default.
3. Save derived versions and edit operations. Compare originals visually and require owner approval.
4. Compose listing prompt with exact project facts, target platform and chosen image. Pass only needed data. Treat image content as untrusted.
5. Validate JSON into typed draft; mark unknown print details. User edits and approves.
6. Export selected approved assets/text, with provenance/attribution. No automated external upload.

### Print Doctor contract (illustrative, not final SDK schema)

```json
{
  "observations": ["Thin strands between separate print features"],
  "possibleCauses": [
    {"cause": "Stringing", "evidence": "Visible strands", "confidence": "medium", "checks": ["Review material dryness and travel settings"]}
  ],
  "missingInformation": ["Actual nozzle temperature", "Material type"],
  "suggestedExperiments": ["Run a small controlled test and compare results"],
  "limitations": ["A single image cannot establish root cause"]
}
```

Validate enums, lengths, empty/malformed fields; a low-quality image produces uncertainty, not confident fabrication. Do not use absolute numeric changes without printer/material context and evidence.

### Assistant and RAG (later)

Expose read-only tools (get_project_estimate, get_available_filament, calculate_cost), argument validation, owner filtering, small results, call caps. Arithmetic comes from application service. Knowledge ingest: authorized docs → normalize/chunk → embed → scoped retrieval → prompt context → response with source ids. Validate citations against retrieved passages; no fabricated sources. Treat retrieved content as data, not instructions. Evaluate against baseline before adding complexity.

## Storage, security and operations

- Local filesystem storage outside the repository and web root is approved; production object storage is a separate decision. Never serve a raw storage file path. Enforce owner scope, limits and safe filenames.
- PostgreSQL with EF migrations; migration flow and backups documented. AI/provider settings stored in environment/user secrets (provide .env.example with placeholders, .env ignored). API keys never exposed to React.
- Browser-based auth choice, CSRF/CORS strategy, session lifetimes and authorization to be confirmed. Private local-only mode must bind to localhost and never be exposed as public live app.
- Use minimal upload retention policy, user deletion/cleanup, quotas and audit of edits. Archive safety: reject traversal, symlinks, excessive entry count/size or compression expansion; no executable content.
- CI builds backend/frontend and runs automated tests without real paid API calls. PostgreSQL container test runs when available; missing prerequisites reported. Production deployment is a later explicit decision.

## Open decisions

Accepted alongside ADR-001 are [local access](decisions/002-access-model.md), [image storage](decisions/003-image-storage.md), [AI fakes and USD 0 spending](decisions/004-ai-provider-and-budget.md) and [manual MakerWorld links](decisions/006-external-integrations.md). ADR-005 job execution and ADR-007 demo hosting remain open. Use decision template and keep chosen versions reproducible. No provider model names or external endpoints are assumed to work without verification.
