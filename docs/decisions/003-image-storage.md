# ADR-003 — Image storage and editing

- Status: Accepted
- Date: 2026-12-19
- Related issue: PM-001
- Decision owner: Project owner

## Context
The creator needs accurate photos and reversible edits.

## Options and decision
Store files outside the repository and web root through IImageStorage. Store metadata in PostgreSQL. Preserve immutable originals, save edits separately and require comparison and approval before export.

## Consequences
Object storage is deferred. Local files and database metadata need coordinated backup and cleanup. Generated backgrounds belong to V2.

## Verification
PM-011 and PM-012 will test authorized reads, invalid uploads, unchanged originals and derived versions. Library and retention details remain open.
