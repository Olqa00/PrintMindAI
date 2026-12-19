# ADR-001 — Solution architecture

- Status: Accepted
- Date: 2026-12-19
- Related issue: PM-001
- Decision owner: Project owner

## Context
Keep the backend easy to review while separating business rules from adapters.

## Options and decision
Use a modular monolith with hexagonal boundaries. Keep four production projects and two MSTest projects. Use .NET 10 LTS, EF Core 10, PostgreSQL 18 and React with TypeScript and Vite. See [the layout](../ARCHITECTURE.md).

## Consequences
Separate assemblies per module would add overhead now. Folder boundaries require review. Confirm exact SDK and package pins before scaffolding.

## Verification
PM-002 will check references, builds and starter tests. The audit found runtimes but no SDK.
