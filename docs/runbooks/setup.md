# Set up the infrastructure

> **Status:** tested on 2026-12-21

Once, to take the project from nothing to a deployable worker. Follow the steps in order, from the repository root. Terraform does not set the deploy secrets.

## Steps

### Before the first apply

1. Apply Terraform (see Run in [`infra/README.md`](../../infra/README.md)).

### Deploy secrets

1. Before the first deploy, set the secrets the deploy job logs in with, in the `prd` environment of the repository:

   ```powershell
   gh secret set AZURE_CLIENT_ID --env prd --body (az identity show --name id-med-slot-cd-prd-brs --resource-group rg-med-slot-prd-brs --query clientId --output tsv)
   gh secret set AZURE_TENANT_ID --env prd --body (az account show --query tenantId --output tsv)
   gh secret set AZURE_SUBSCRIPTION_ID --env prd --body (az account show --query id --output tsv)
   ```
