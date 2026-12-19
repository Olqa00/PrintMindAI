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

The Development profile loads user secrets. The API listens on 127.0.0.1:5080. GET /health checks liveness. GET /health/ready checks database connectivity (200 or 503), not migration status. Migrations are explicit. The baseline creates migration history only. Add entity mappings with the first domain feature.

The API resolves a fixed local owner from ICurrentUser. This mode provides no login or isolation between local machine users. Do not expose it on a network. Apply owner filtering to each future owned entity and test it before release.

Use `docker compose stop` to stop PostgreSQL while retaining its named volume. Back up data before destructive operations. The container uses /var/lib/postgresql for PostgreSQL 18. The integration suite creates a separate disposable PostgreSQL container. Without Docker run `dotnet test --filter "TestCategory!=Docker"` and explicitly report the missing coverage.
