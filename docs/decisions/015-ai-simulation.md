# ADR 015 — Local AI simulation

Accepted for PM-013. Separate listing and print diagnosis ports. Only deterministic simulations are registered. No credentials, HTTP providers, retries or external processing. Reject any configuration enabling paid or live use. The monthly external quota is zero.

Development diagnostics run bounded synthetic cases. Persist owner, operation ID, capability, simulation mode, terminal status, UTC time and elapsed milliseconds in PostgreSQL. Never store input, raw output, invented token counts or model names. Emit structured metadata to the existing logging pipeline. No inference quality claims.
