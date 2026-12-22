# Set up the infrastructure

> **Status:** tested on 2026-12-21

Once, to take the project from nothing to a deployable worker. Follow the steps in order, from the repository root. Terraform does not set the deploy secrets.

## Steps

### Before the first apply

1. Create the bot with [@BotFather](https://t.me/BotFather) (`/newbot`) and keep its token. Each subscriber has to send it a message before it can reach them.

2. Create the secrets the worker reads, in the shared Key Vault. End the base URL with `/`. The subscribers come from a JSON file kept outside the repository.

   ```powershell
   az keyvault secret set --vault-name kv-grabreu-prd-brs --name med-slot-subscribers --file (Read-Host 'Path to the JSON file') --output none
   az keyvault secret set --vault-name kv-grabreu-prd-brs --name med-slot-blumenau-sus-base-url --value (Read-Host 'Base URL') --output none
   az keyvault secret set --vault-name kv-grabreu-prd-brs --name med-slot-blumenau-sus-client-id --value (Read-Host 'Client id') --output none
   az keyvault secret set --vault-name kv-grabreu-prd-brs --name med-slot-blumenau-sus-email-domain --value (Read-Host 'E-mail domain') --output none
   az keyvault secret set --vault-name kv-grabreu-prd-brs --name med-slot-telegram-bot-token --value (Read-Host 'Bot token') --output none
   ```

   The subscribers file has one object per person. Property names are case-sensitive. Delete the file afterwards.

   ```json
   [
     {
       "Id": "00000000-0000-0000-0000-000000000001",
       "TelegramChatId": 123456789,
       "Cpf": "00000000000",
       "BirthDate": "2000-01-31",
       "IsActive": true
     }
   ]
   ```

3. Apply Terraform (see Run in [`infra/README.md`](../../infra/README.md)).

### Deploy secrets

4. Before the first deploy, set the secrets the deploy job logs in with, in the `prd` environment of the repository:

   ```powershell
   gh secret set AZURE_CLIENT_ID --env prd --body (az identity show --name id-med-slot-cd-prd-brs --resource-group rg-med-slot-prd-brs --query clientId --output tsv)
   gh secret set AZURE_TENANT_ID --env prd --body (az account show --query tenantId --output tsv)
   gh secret set AZURE_SUBSCRIPTION_ID --env prd --body (az account show --query id --output tsv)
   ```
