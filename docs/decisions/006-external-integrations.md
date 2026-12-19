# ADR-006 — Manual MakerWorld workflow

- Status: Accepted
- Date: 2026-12-19
- Related issue: PM-001
- Decision owner: Project owner

## Context
The MVP needs a publication reference without relying on third-party API access.

## Options and decision
Record a user-supplied link and known facts, attribution and license. Never fetch the URL. Export approved content locally. Defer authorized 3MF import to V2.

## Consequences
Manual entry avoids a dependency on undocumented access. Synchronization and publishing are outside the MVP.

## Verification
PM-007 will test link validation and absence of external requests. PM-027 must establish permission before integration work.
