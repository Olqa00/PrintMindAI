# ADR-008 — CQRS pilot for Filaments

- Status: Accepted for Filaments only
- Decision owner: Project owner

## Context

The owner wants to evaluate separate read and write use cases before extending this approach to other modules. Preserve the HTTP contract, local ownership model and PostgreSQL schema.

## Decision

Use scoped, directly injected ICommandHandler and IQueryHandler implementations in Application. Each command or query and its handler live together in a feature folder. The API maps HTTP contracts to these messages. No mediator, message broker, event store or second database is required.

| Operation | Handler | Persistence |
| --- | --- | --- |
| Create | CreateSpoolCommandHandler | IFilamentRepository |
| Update metadata | UpdateSpoolCommandHandler | IFilamentRepository |
| Archive | ArchiveSpoolCommandHandler | IFilamentRepository |
| Details | GetSpoolByIdQueryHandler | ISpoolReader |
| List and totals | GetSpoolsQueryHandler | ISpoolReader |

Every handler gets the owner ID from ICurrentUser. The write repository loads tracked entities for mutations. Commands return a snapshot or an archive outcome so the API can preserve its response without an extra database read. A repeated archive is successful without another save. A concurrent archive during an edit still produces HTTP 409.

The read adapter applies ownership, archive filtering and ordering in PostgreSQL. It maps untracked entities to SpoolView using the existing domain calculations. SpoolInventory counts empty stock separately from low stock. Response rounding stays at the HTTP boundary.

## Consequences

Each handler has one operation and one persistence port. The controller now depends on five handlers. This adds files and explicit registrations. The list still reads all matching spools and computes totals in memory. Revisit aggregate SQL and pagination if inventory size warrants them.

The original pilot was limited to Filaments. See [ADR-009](009-catalog-cqrs.md) for the approved rollout.
