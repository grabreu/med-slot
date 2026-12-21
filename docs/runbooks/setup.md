# Set up the infrastructure

> **Status:** tested on 2026-12-21

Once, to take the project from nothing to a deployable worker. Follow the steps in order, from the repository root. Terraform does not set the deploy secrets.

## Steps

### Before the first apply

1. Apply Terraform (see Run in [`infra/README.md`](../../infra/README.md)).

### Deploy secrets

1. Before the first deploy, set the secrets the deploy job logs in with, in the `prd` environment of the repository:

   ```powershell
   gh secret set AZURE_CLIENT_ID -e prd -b (az identity show -n id-med-slot-cd-prd-brs -g rg-med-slot-prd-brs --query clientId -o tsv)
   gh secret set AZURE_TENANT_ID -e prd -b (az account show --query tenantId -o tsv)
   gh secret set AZURE_SUBSCRIPTION_ID -e prd -b (az account show --query id -o tsv)
   ```
