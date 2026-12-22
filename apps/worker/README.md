# Worker

Requires the .NET 11 SDK and Docker. Run the commands from `apps/worker`.

## Run

Once, with a subscribers JSON file kept outside the repository (format in the [setup runbook](../../docs/runbooks/setup.md)):

```powershell
dotnet tool restore
dotnet user-secrets set "BlumenauSus:BaseUrl" (Read-Host 'Base URL, ending with /') --project src/MedSlot.Worker
dotnet user-secrets set "BlumenauSus:ClientId" (Read-Host 'Client id') --project src/MedSlot.Worker
dotnet user-secrets set "BlumenauSus:EmailDomain" (Read-Host 'E-mail domain') --project src/MedSlot.Worker
@{ Subscribers = Get-Content (Read-Host 'Path to the JSON file') | Out-String } | ConvertTo-Json | dotnet user-secrets set --project src/MedSlot.Worker
```

Then:

```powershell
dotnet run --project src/MedSlot.Worker
```

The run calls the real public health system for every active subscriber.

## Commands

```powershell
# checks
dotnet format --verify-no-changes
dotnet build
dotnet test
docker build --tag med-slot-worker .

# update packages without major bumps
dotnet outdated --upgrade --version-lock Major
```

## Deploy

A merge to `main` publishes the image to GHCR and deploys it to `prd`.
