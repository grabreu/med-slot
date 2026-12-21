# Worker

Requires the .NET 11 SDK and Docker. Run the commands from `apps/worker`.

## Run

Once:

```powershell
dotnet tool restore
```

Then:

```powershell
dotnet run --project src/MedSlot.Worker
```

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
