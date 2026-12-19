# ADR-004 — AI provider and zero additional spend

- Status: Accepted
- Date: 2026-12-19
- Related issue: PM-001
- Decision owner: Project owner

## Context
The owner requires zero incremental cost. Subscription coverage for API use is unverified.

## Options and decision
The additional spending limit is USD 0. Use only labeled deterministic fakes in development, demos and CI. Disable real provider calls, including retries. OpenAI is the intended first provider. No credentials or external image transfers are required.

## Consequences
A live integration requires separate approval and verified billing terms. Never infer API entitlement from a subscription. Any change to the zero-cost limit requires explicit owner approval.

## Verification
PM-013 will test that default execution cannot call a provider. PM-017 will separate simulated outcomes from real evaluation evidence.
