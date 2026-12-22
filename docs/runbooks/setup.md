# Set up the infrastructure

> **Status:** tested on 2026-12-22

Once, to take the project from nothing to a deployable worker. Follow the steps in order, from the repository root. Terraform does not set the deploy secrets or create the SonarQube Cloud project.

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

### SonarQube Cloud

The worker build sends its analysis there and fails without the token.

5. In [SonarQube Cloud](https://sonarcloud.io), in the `grabreu` organization, create the project from the repository as a monorepo, with the key `grabreu_med-slot_worker`. Under **Administration**, **Analysis Method**, turn **Automatic Analysis** off.

6. Under **My Account**, **Security**, generate a token, then set it in the repository for GitHub Actions and for Dependabot (each command asks for the value):

   ```powershell
   gh secret set SONAR_TOKEN -R grabreu/med-slot
   gh secret set SONAR_TOKEN -R grabreu/med-slot -a dependabot
   ```
