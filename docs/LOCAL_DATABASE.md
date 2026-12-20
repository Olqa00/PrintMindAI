# Local PostgreSQL

Use Docker Desktop with Linux containers (WSL 2 on Windows), Compose and the .NET SDK in global.json. Run commands at the repository root. No AI credentials are required.

## First setup

For a fresh clone only, generate a unique local password and configure both Compose and the API in PowerShell. Skip this step if configured. The local development role initializes the cluster and has administrative privileges. Do not reuse it for hosting.

```powershell
if (Test-Path .env) { throw "Local settings already exist" }
$bytes = New-Object byte[] 32
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
$password = [BitConverter]::ToString($bytes).Replace('-', '')
Set-Content .env "POSTGRES_PASSWORD=$password" -Encoding ascii
@{ 'ConnectionStrings:PrintMind' = "Host=127.0.0.1;Port=5432;Database=printmindai;Username=printmindai;Password=$password;Timeout=3" } |
  ConvertTo-Json | dotnet user-secrets set --project src/backend/PrintMindAI.Api
Remove-Variable password, bytes
```

Keep .env and user secrets private. Both are local plaintext. Changing .env does not rotate a password in an existing volume.

## Start and verify

```powershell
docker compose up -d --wait
dotnet tool restore
dotnet restore
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet ef database update --project src/backend/PrintMindAI.Infrastructure --startup-project src/backend/PrintMindAI.Api
dotnet test
dotnet run --project src/backend/PrintMindAI.Api
```

The Development profile loads user secrets. The API listens on 127.0.0.1:5080. GET /health checks liveness. GET /health/ready checks database connectivity (200 or 503), not migration status. Migrations are explicit. The baseline creates migration history only. AddPrinters creates the first business table, with a composite owner/archive index and positive dimension and power checks. AddFilamentSpools adds owner-scoped inventory with mass and price constraints. AddProjects stores project metadata and indexes owner and archive time. The local API preview container printmindai-api, if present, is a snapshot of the post-PM-007 diagnostics build. Stop it with `docker stop printmindai-api` before using port 5080 for another API build. Use `docker start printmindai-api` to restart that snapshot after starting PostgreSQL. The development server proxies /api and /health to loopback.

The API resolves a fixed local owner from ICurrentUser. This mode provides no login or isolation between local machine users. Do not expose it on a network. Apply owner filtering to each future owned entity and test it before release.

Use `docker compose stop` to stop PostgreSQL while retaining its named volume. Back up data before destructive operations. The container uses /var/lib/postgresql for PostgreSQL 18. The integration suite creates a separate disposable PostgreSQL container. Without Docker run `dotnet test --filter "TestCategory!=Docker"` and explicitly report the missing coverage.

## Local structured logs

For the existing Docker preview, start PostgreSQL, then run `docker start printmindai-dashboard printmindai-api`. The two containers share their original ingestion key. Restart them together. Open http://127.0.0.1:18888 and use the login link from the dashboard container logs in Docker Desktop. Treat the link as a secret. In Structured Logs, filter by PrintMindAI.Api. For a successful create, update or archive operation, match the X-Trace-Id response header to the trace ID on the repository, service and HTTP log records. Include Debug events to see repository writes. Repeated archive requests do not create a second success event. Unhandled failures produce one sanitized error with the exception type and trace ID.

The API appsettings.json file sets Logging:LogLevel for general logging and Logging:OpenTelemetry:LogLevel for the dashboard. Service reads are Debug and disabled by default. Keep framework and SQL diagnostics out of the export. Never add user input, request bodies, raw URLs, credentials or exception messages to these events.

Data is held in memory and expires on restart.

For a new native API session, stop the preview API first. Run `.\scripts\Start-Dashboard.ps1` from the repository root before starting the API in the same PowerShell window. This opts into OTLP and generates a session key outside the repository. Starting from a fresh shell can rotate this key and recreate the dashboard, so a previous container preview must be reconfigured with the matching key. To disable export in a new shell just omit the script. No dashboard is required by CI.

The browser and native gRPC ports bind to loopback. The Docker API uses the internal dashboard service address. Never expose the local unauthenticated application or the dashboard to a public network.
