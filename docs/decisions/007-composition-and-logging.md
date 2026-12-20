# ADR-007 — Composition and local request logging

- Status: Accepted
- Decision owner: Project owner

## Decision

Keep HTTP-specific requests and responses with JSON and validation attributes in Api/Contracts by feature. Application defines inbound service interfaces and outbound ports. Domain owns business rules. Program composes AddApplication and AddInfrastructure. Application permits two direct packages, Microsoft.Extensions.DependencyInjection.Abstractions and Microsoft.Extensions.Logging.Abstractions. Domain remains package-free.

Use ILogger in API middleware for request summaries. Opt into the standalone Aspire dashboard via OpenTelemetry. Export request summaries, sanitized errors, application outcomes and repository diagnostics. Record successful mutations after persistence. Use the ASP.NET Core activity trace ID across layers. Handle unexpected failures centrally with one error event and a generic ProblemDetails response. The exporter excludes raw URLs, bodies, headers, exception messages and stacks and other framework categories. Keep browser token authentication and require a separate ingestion key.

## Consequences

Application takes a narrow dependency on DI and logging abstractions. Registration and dependency tests cover the boundary. Logging is local and transient. This is diagnostic information, not an inventory audit trail. See [local setup](../LOCAL_DATABASE.md).
