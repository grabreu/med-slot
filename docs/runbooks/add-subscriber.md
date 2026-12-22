# Add a subscriber

> **Status:** tested on 2026-12-22

To start alerting a new person. Requires `az login` with permission to read and write secrets in the shared Key Vault. Run the steps in the same PowerShell window.

## Steps

1. Ask the person to open the bot in Telegram and send it any message. The bot cannot reach them before that.

2. Ask the person to open [@userinfobot](https://t.me/userinfobot), a third-party bot, press **Start** and send you the `Id` it replies with. That is their `TelegramChatId`.

3. Download the current list to a file outside the repository:

   ```powershell
   $file = Join-Path $env:TEMP 'subscribers.json'
   az keyvault secret download --vault-name kv-grabreu-prd-brs --name med-slot-subscribers --file $file
   ```

4. Generate an id for the new person:

   ```powershell
   [guid]::NewGuid()
   ```

5. Open the file and add an object to the array. Property names are case-sensitive, the CPF is a text with all 11 digits, and the birth date is `yyyy-MM-dd`:

   ```powershell
   notepad $file
   ```

   ```json
   {
     "Id": "00000000-0000-0000-0000-000000000001",
     "TelegramChatId": 123456789,
     "Cpf": "00000000000",
     "BirthDate": "2000-01-31",
     "IsActive": true
   }
   ```

6. Check that the file is still valid JSON. It must list everyone without errors:

   ```powershell
   Get-Content $file -Raw | ConvertFrom-Json | Format-Table Id, IsActive
   ```

7. Upload the new version:

   ```powershell
   az keyvault secret set --vault-name kv-grabreu-prd-brs --name med-slot-subscribers --file $file --output none
   ```

8. Delete the file:

   ```powershell
   Remove-Item $file
   ```

9. The job picks up the new version [within 30 minutes](https://learn.microsoft.com/en-us/azure/container-apps/manage-secrets). After that, check that a run logs one more active subscriber and no failure.
