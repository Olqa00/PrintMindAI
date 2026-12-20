# ADR-009 — CQRS for Printers and Projects

- Status: Accepted
- Decision owner: Project owner
- Based on [ADR-008](008-filaments-cqrs.md)

## Decision

Replace the printer and project services with directly injected scoped handlers. Each module exposes Create, Update and Archive commands plus GetById and List queries. Keep HTTP contracts in the API. Use the existing messaging abstractions and a single PostgreSQL database.

The write repositories load entities scoped to the current user. The read adapters apply the owner filter before materialization, use AsNoTracking, and return snapshots. Printer lists sort by name and ID. Project lists sort by most recent update and then ID. Archived details remain accessible to their owner.

## Compatibility

- Printer PATCH preserves omitted fields. Explicit null clears the optional power value.
- Project PUT replaces editable details. Snapshots copy attachment names to avoid sharing the mutable domain array.
- Repeating an archive succeeds without writing again. Editing an archived entity returns HTTP 409.
- The API retains existing routes, request and response types, trace correlation and validation behavior. No schema change is required.

## Consequences

The application now has 15 explicitly registered handlers. The extra files make the read and write dependencies distinct. Integrations should depend on module contracts rather than accessing another module's EF sets. Cross-module coordination for print jobs remains subject to a separate decision.
