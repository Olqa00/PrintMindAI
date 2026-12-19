# ADR-002 — Local access

- Status: Accepted
- Date: 2026-12-19
- Related issue: PM-001
- Decision owner: Project owner

## Context
The initial demo has one private owner.

## Options and decision
Bind API and frontend to loopback only. Resolve a stable owner through ICurrentUser on the server. Scope records and file reads to that owner. Ignore client identity claims.

## Consequences
Account login is deferred. Anyone with local access may reach the app. No public deployment or tunnels.

## Verification
PM-003 will verify binding and owner scope, including rejection of access to another owner's data.
