# ADR-007 — Composition and local request logging

- Status: Accepted
- Decision owner: Project owner

## Decision

Keep HTTP-specific requests and responses with JSON and validation attributes in Api/Contracts by feature. Application defines inbound service interfaces and outbound ports. Domain owns business rules. Program composes AddApplication and AddInfrastructure. Only Microsoft.Extensions.DependencyInjection.Abstractions is allowed as a direct Application package. Domain remains package-free.

Use ILogger in API middleware for request summaries. Opt into the standalone Aspire dashboard via OpenTelemetry. Export only the request logger category with method, route template, response status and elapsed time. The exporter excludes raw URLs, bodies, headers, exception details and other framework categories. Keep browser token authentication and require a separate ingestion key.

## Consequences

Application takes a narrow dependency on DI abstractions. Registration and dependency tests cover the boundary. Logging is local and transient. This is diagnostic information, not an inventory audit trail. See [local setup](../LOCAL_DATABASE.md).
