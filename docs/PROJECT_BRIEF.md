# Project brief

Status: MVP scope approved on 2026-12-19 (FR-01 through FR-12). Later releases remain proposals.

## Problem

3D-printing creators often use separate tools to track printers/materials, plan jobs, estimate costs, diagnose defects and prepare listings. Preparing photos, writing multilingual descriptions and assembly instructions, and understanding publication performance takes time. PrintMind AI brings these workflows together without pretending to replace a slicer or expert judgment.

## Target users

- Hobbyists: track material and project history; estimate cost; troubleshoot prints.
- Model designers: prepare accurate, attractive listings; manage revisions and analyze performance.
- Small-volume makers: estimate material requirements and costs, plan work, reuse content across publishing channels.

Initial persona: a maker using an English-language interface with one Bambu Lab A1 mini and AMS, PLA/PETG spools, local models and previously published MakerWorld projects. Demo data can describe a modular spice rack, LED lantern or mini seasonal tree. Use original or authorized assets only.

## Goals

1. Deliver a useful web application with deterministic data and calculations.
2. Demonstrate several distinct AI capabilities rather than adding only a chatbot.
3. Make outputs traceable, editable and reviewable; never fabricate missing inputs.
4. Produce a portfolio-quality repository with architecture, tests, AI evaluation and documented development decisions.

## Functional map

| Area | Value | Release |
|---|---|---|
| Print management | Printers, projects, print jobs | MVP |
| Filament inventory | Spools, colors, quantities, usage history | MVP |
| Cost calculator | Deterministic estimates and cost breakdown | MVP |
| AI Creator Studio | Image enhancement, description drafts, listing export | MVP (thin version) |
| AI Print Doctor | Multimodal diagnostic hypotheses | MVP (thin version) |
| AI Creator Studio advanced | Generated backgrounds, batch galleries, tags, multilingual content, instruction builder, publication review | V2 |
| AI Assistant | Function calls to real project, inventory, and pricing data | V2 |
| Creator Analytics | Manual metrics, screenshots with review, charts and AI insights | V2 |
| Knowledge Base | RAG with source citations and retrieval evaluation | V2 |
| Integrations | 3MF metadata import and external model links | V2 (link in MVP) |
| Optimizer / idea generator | Parameter suggestions and inventory-aware model ideas | V2/V3 |
| External sync / printer monitoring | Automated catalog/statistics sync, print status | V3, only if permission and supported access established |

## Distinctive user journeys

1. Create a project, add authorized photos, choose image improvements, compare to original, receive a grounded English MakerWorld listing draft, edit it and export the package.
2. Upload a failed print photo; choose printer, filament and optional actual settings; receive probable causes, evidence, uncertainty, missing information and suggested corrective tests.
3. Ask the assistant: “Can I print ten Christmas lanterns with my white PETG, and what will they cost?” It calls inventory, print estimates and cost tools. If any inputs are absent, it asks rather than guessing.
4. Enter periodic MakerWorld statistics for owned models or review screenshot extraction, compare trends and generate actionable suggestions supported by the numbers.

## MVP boundary

The MVP is intentionally narrower than a commercial SaaS: one local owner on loopback only, manual project input, labeled deterministic AI fakes, single-image processing and simple exports. Real provider calls are disabled. The additional spending limit is USD 0.

No direct publishing, payment processing, automated printer control, 3D geometry generation, scraping or unofficial API reliability promise. No claim that listing scores predict MakerWorld ranking. Do not store or redistribute models outside permission.

## Success criteria

- Complete the first two user journeys end-to-end.
- Demonstrate costs and inventory using verified backend calculations.
- Report positive and negative tests. Record real model quality as unevaluated until separately authorized and measured.
- Keep original image assets intact and require review of generated content.
- Show a usable English-language UI and explain how to run it.
- Track limitations and what the human independently verified.

## Remaining decisions

- Revisit authentication before any public deployment.
- Exact SDK versions, frontend styling, image processing library and retention.
- Possible future OpenAI models and billing verification before requesting live access.
- Whether to deploy a public mock/demo, a private live system, or both.
- Final naming and licensing after availability/rights review.
