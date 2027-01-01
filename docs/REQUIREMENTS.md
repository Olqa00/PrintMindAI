# Functional and non-functional requirements

Status: MVP scope approved on 2026-12-19. FR-08 uses labeled simulations. FR-10 uses sourced local rules and a separate simulation. Real model quality remains unverified. MVP = initial demonstrable release; V2+ = follow-up, not a prerequisite for the first release. Requirement IDs remain stable as details evolve.

## Functional requirements

| ID | Stage | Requirement | Acceptance criteria |
|---|---|---|---|
| FR-01 | MVP | Printer management | Create, edit and archive a named printer with manufacturer, model, positive build dimensions in mm and optional positive average power in W. Allow manual entry and an editable A1 mini preset. Keep archived printers read-only and preserve history for future jobs. |
| FR-02 | MVP | Filament inventory | Add spool with material, color, price, initial and remaining mass; prevent negative stock; show low-stock threshold. Each spool has its own identity. Allow custom manufacturers and materials, optional location and opening date. Price is optional (PLN default, EUR or USD, no conversion). Flag positive stock at or below the threshold in grams (default 20% of initial mass). Count empty spools separately. |
| FR-03 | MVP | Material movements | Record a usage/adjustment event with timestamp and reason; update stock transactionally; repeating the same finalized job must not deduct twice; distinguish estimate vs actual. Planning warns without reserving stock. Historical runs require a stock choice. Manual adjustments require a reason and confirmation. |
| FR-04 | MVP | Projects and jobs | Manage projects (Idea, In progress, Ready to print, Completed, Archived), own designs, third-party designs and remixes with optional original links, author, license and attachment filenames. Recognize MakerWorld, Printables, Thingiverse, Cults3D and other HTTPS sources without fetching; select printer and one or multiple spools per job; store planned vs actual duration/mass; failed/canceled jobs may consume material. Copies share one project. Whole-run totals include any optional model, support and purge breakdown. |
| FR-05 | MVP | Cost estimation | Calculate material per spool, energy, per-hour wear, optional labor and packaging; show separate components, currency and assumptions; distinguish cost from sales price and markup from margin. Missing costs are flagged and block sale prices. Support manual and job-based previews, explicit immutable snapshots, global energy and labor rates and per-printer wear. Use one of PLN, EUR or USD per estimate without conversion. |
| FR-06 | MVP | Creator Studio upload | Paste, drop or select a single project photo on create/edit. Upload authorized JPG/PNG/WebP under configurable limits; validate actual format and dimensions; isolate storage by owner; keep immutable original; list versions and preview. Support independent photos, optional project and matching job, automatic first cover with manual override, restore and confirmed permanent deletion. See [ADR 013](decisions/013-media.md). |
| FR-07 | MVP | Image enhancement | Crop and adjust brightness/contrast, resize/export; when background removal is available, retain foreground using mask; compare original/output and approve or reject edited versions. Use local Canvas preview, authoritative PNG rendering, named browser presets and approved single or ZIP export. Background removal remains deferred. No change to printed structure. |
| FR-08 | MVP | AI listing draft | Generate title, short/long description, tags, known technical details and optional assembly notes from project facts, selected photos and target platform; mark missing facts; edit, approve and regenerate; persist provenance and draft status. MakerWorld templates in English and Polish retain input text verbatim. Compare and restore earlier revisions. See [ADR 016](decisions/016-listings.md). |
| FR-09 | MVP | Publication package | Export approved text and selected images as ZIP/Markdown or platform-specific copyable fields; include license/attribution when provided; no automatic publication. Generate safe filenames. Allow separate labeled text and DRAFT packages, original or approved photo versions, drag ordering and history of prepared downloads. See [ADR 017](decisions/017-publication.md). |
| FR-10 | MVP | AI Print Doctor | Attach 1–5 local photos and optionally a job. Record user-reported symptoms, photo relevance, settings, missing information and bilingual checks. Abstain on ambiguous evidence. Preserve reanalysis, trials, outcomes and feedback. No pixel analysis. See [ADR 018](decisions/018-print-doctor.md). |
| FR-11 | MVP | Dashboard | Show stored projects, current inventory warnings and recent jobs/AI work, with empty and error states; derive values from stored data. Filter activity by UTC day and currency. Exclude cancellations from success rates. Count the latest complete actual cost once per job and show missing costs separately. |
| FR-12 | MVP | Access model | MVP binds to loopback with one server-resolved local owner. A public deployment requires authentication, server-checked resource ownership for all data/file URLs and isolation tests. No unauthenticated public live AI endpoint. |
| FR-13 | V2 | Generated backgrounds | Use approved mask + generated backdrop; choose minimalist/seasonal/lifestyle/custom style, preview variations and preserve foreground; flag generative background; reject unacceptable results; never overwrite original. |
| FR-14 | V2 | Advanced listings | Platform templates (MakerWorld, Printables, Etsy, Vinted, optional social), EN/PL and additional languages; check required fields; review suggestions and internal completeness score with rubric. |
| FR-15 | V2 | Instruction builder | Generate steps from owner-provided assembly facts, parts and appropriate views; require confirmation of sequence and quantities; export Markdown/PDF; no invented assembly or misleading illustrations. |
| FR-16 | V2 | Creator analytics | Record dated manual/CSV metrics per publication (downloads, prints, likes, boosts, views if supplied); report period differences and missing data; OCR/vision screenshot extraction must be reviewed before saving; do not infer missing metrics. |
| FR-17 | V2 | Real-data assistant | Read-only allowlisted tools for inventory, project estimates and cost; use server-derived owner scope; ask for missing inputs; show calculation provenance; never let a model generate financial totals as source of truth. |
| FR-18 | V2 | Knowledge base | Ingest authorized technical documents with title, URL/version or local source and chunk metadata; retrieve relevant passages; answer with valid sources; abstain when evidence absent. |
| FR-19 | V2 | External model import | Save or validate MakerWorld model link and optional manually provided author/license; import authorized 3MF metadata where actually present; validate archive safety; manual fallback for unsupported profiles. No API sync assumed. |
| FR-20 | V2/V3 | Idea generator and optimizer | Recommend ideas based on owned inventory, printer capability and season; analyze actual slicer results and suggest experiments; label estimates; avoid implying support for all settings or geometry. |
| FR-21 | V3 | External sync and printer status | Only after official access/permission, device compatibility and privacy/rate-limit review; read-only first; no auto-publishing or machine control by default. |

## Business rules

- Filament mass is stored in grams, durations in seconds or minutes with explicit conversions, price/currency independently. Keep spool capacity distinct from remaining mass.
- For each material line: material cost = used grams × cost per kg / 1,000. Use decimal. If using the spool purchase price instead, normalize by net filament mass, not spool gross weight.
- Energy kWh = mean watts × hours / 1,000; energy cost = kWh × tariff. Wear = hourly rate × hours. Optional labor/packaging are explicit. Keep unrounded component values internally; round final displayed amounts by currency.
- Sales price with markup m = cost × (1 + m). Sales price with gross margin r = cost / (1 - r), for 0 ≤ r < 1. Reject invalid inputs; distinguish user-configured prices from business advice; exclude unspecified taxes and marketplace fees with warning.
- Inventory deductions use actual consumed amount when known, including waste and failed prints; trials and planned quantities are not automatic deductions.
- Published model metrics are snapshots, not events. Compare compatible definitions and dates; a decrease is possible (corrections) and must not be forced into fabricated growth.
- Unknown values remain unknown; distinguish estimates, supplied values and derived values.

## Non-functional requirements

| ID | Requirement | Verification |
|---|---|---|
| NFR-01 | Security and privacy | Validate file content/size, reject archives with traversal/excess expansion, prevent SSRF and unauthorized file access. Keep secrets server-side. Validate DTOs. Restrict local hosts and browser origins, bound concurrent writes and JSON sizes, and review retention before production. See [local checks](HARDENING.md). |
| NFR-02 | Reliability | For provider timeouts, refusal, invalid responses and upload failures, return a user-readable outcome and retry options. Do not retry permanently invalid requests. |
| NFR-03 | AI quality | Schema validate, ground outputs, preserve image originals, provide review/approval; run documented evaluation dataset. Gate deterministic failures in CI. Keep private fixtures external and only accept synthetic history in Development. |
| NFR-04 | Cost control | Configurable upload limits, per-user request quota and estimated/actual provider token or image usage where available; record only non-sensitive metadata. Additional spending limit USD 0. The external quota is zero per owner in all environments. Development diagnostics run local simulations and retain operation metadata without prompts, photos, model names or token estimates. See [ADR 015](decisions/015-ai-simulation.md). |
| NFR-05 | Maintainability | Clear module interfaces and ports, testable domain, documented decisions, code reviewable by the owner. |
| NFR-06 | UX/accessibility | Dark default and optional light theme with browser-local preference when available. English UI, meaningful labels, keyboard-accessible controls, visible loading/errors, responsive desktop/mobile layouts. |
| NFR-07 | Delivery | Reproducible local setup, example configuration without secrets, CI build/test, migrations documented; public demo has protected AI or clearly labeled fixtures. |
| NFR-08 | Observability | Correlation ID, queryable operation status/usage, versioned prompts and non-sensitive errors; avoid logging raw uploads and secrets. |

## Demo scenario

Seed a Bambu Lab A1 mini, white PETG and green PLA, a spice-rack or lantern project, and a known-input print estimate. The user adds a photo, creates and reviews a listing, exports it; then diagnoses a separate print-failure sample. Fixtures must be explicitly labeled demo data. Show one controlled failure path (invalid image or unavailable AI) and one calculation test.
