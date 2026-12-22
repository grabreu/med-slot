resource "azurerm_resource_group" "app" {
  name     = "rg-${var.workload}-${local.suffix}"
  location = var.location

  tags = local.tags
}

resource "azurerm_user_assigned_identity" "worker" {
  name                = "id-${var.workload}-worker-${local.suffix}"
  resource_group_name = azurerm_resource_group.app.name
  location            = azurerm_resource_group.app.location

  tags = local.tags
}

resource "azurerm_role_assignment" "worker_subscribers" {
  principal_id   = azurerm_user_assigned_identity.worker.principal_id
  principal_type = "ServicePrincipal"

  role_definition_name = "Key Vault Secrets User"
  scope                = "${data.azurerm_key_vault.cloud.id}/secrets/${var.workload}-subscribers"
}

resource "azurerm_role_assignment" "worker_blumenau_sus_base_url" {
  principal_id   = azurerm_user_assigned_identity.worker.principal_id
  principal_type = "ServicePrincipal"

  role_definition_name = "Key Vault Secrets User"
  scope                = "${data.azurerm_key_vault.cloud.id}/secrets/${var.workload}-blumenau-sus-base-url"
}

resource "azurerm_role_assignment" "worker_blumenau_sus_client_id" {
  principal_id   = azurerm_user_assigned_identity.worker.principal_id
  principal_type = "ServicePrincipal"

  role_definition_name = "Key Vault Secrets User"
  scope                = "${data.azurerm_key_vault.cloud.id}/secrets/${var.workload}-blumenau-sus-client-id"
}

resource "azurerm_role_assignment" "worker_blumenau_sus_email_domain" {
  principal_id   = azurerm_user_assigned_identity.worker.principal_id
  principal_type = "ServicePrincipal"

  role_definition_name = "Key Vault Secrets User"
  scope                = "${data.azurerm_key_vault.cloud.id}/secrets/${var.workload}-blumenau-sus-email-domain"
}

resource "azurerm_role_assignment" "worker_telegram_bot_token" {
  principal_id   = azurerm_user_assigned_identity.worker.principal_id
  principal_type = "ServicePrincipal"

  role_definition_name = "Key Vault Secrets User"
  scope                = "${data.azurerm_key_vault.cloud.id}/secrets/${var.workload}-telegram-bot-token"
}

resource "azurerm_storage_account" "app" {
  name                = "st${replace(var.workload, "-", "")}${var.env}${var.location_short}"
  resource_group_name = azurerm_resource_group.app.name
  location            = azurerm_resource_group.app.location

  account_tier             = "Standard"
  account_replication_type = "LRS"

  min_tls_version                 = "TLS1_2"
  shared_access_key_enabled       = false
  allow_nested_items_to_be_public = false

  tags = local.tags
}

resource "azurerm_storage_table" "sent_alerts" {
  name               = "sentalerts"
  storage_account_id = azurerm_storage_account.app.id
}

resource "azurerm_role_assignment" "worker_sent_alerts" {
  principal_id   = azurerm_user_assigned_identity.worker.principal_id
  principal_type = "ServicePrincipal"

  role_definition_name = "Storage Table Data Contributor"
  scope                = azurerm_storage_table.sent_alerts.resource_manager_id
}

resource "azurerm_container_app_job" "worker" {
  name                         = "caj-${var.workload}-worker-${local.suffix}"
  location                     = azurerm_resource_group.app.location
  resource_group_name          = azurerm_resource_group.app.name
  container_app_environment_id = data.azurerm_container_app_environment.cloud.id

  workload_profile_name      = "Consumption"
  replica_timeout_in_seconds = 240
  replica_retry_limit        = 0

  identity {
    type         = "UserAssigned"
    identity_ids = [azurerm_user_assigned_identity.worker.id]
  }

  schedule_trigger_config {
    cron_expression          = var.worker_cron
    parallelism              = 1
    replica_completion_count = 1
  }

  secret {
    name                = "subscribers"
    key_vault_secret_id = "${data.azurerm_key_vault.cloud.vault_uri}secrets/${var.workload}-subscribers"
    identity            = azurerm_user_assigned_identity.worker.id
  }

  secret {
    name                = "blumenau-sus-base-url"
    key_vault_secret_id = "${data.azurerm_key_vault.cloud.vault_uri}secrets/${var.workload}-blumenau-sus-base-url"
    identity            = azurerm_user_assigned_identity.worker.id
  }

  secret {
    name                = "blumenau-sus-client-id"
    key_vault_secret_id = "${data.azurerm_key_vault.cloud.vault_uri}secrets/${var.workload}-blumenau-sus-client-id"
    identity            = azurerm_user_assigned_identity.worker.id
  }

  secret {
    name                = "blumenau-sus-email-domain"
    key_vault_secret_id = "${data.azurerm_key_vault.cloud.vault_uri}secrets/${var.workload}-blumenau-sus-email-domain"
    identity            = azurerm_user_assigned_identity.worker.id
  }

  secret {
    name                = "telegram-bot-token"
    key_vault_secret_id = "${data.azurerm_key_vault.cloud.vault_uri}secrets/${var.workload}-telegram-bot-token"
    identity            = azurerm_user_assigned_identity.worker.id
  }

  template {
    container {
      name   = "worker"
      image  = "ghcr.io/grabreu/med-slot-worker:f17004e006b27b9d4f66ae6e8760bc3265640c3e"
      cpu    = 0.25
      memory = "0.5Gi"

      env {
        name        = "Subscribers"
        secret_name = "subscribers"
      }

      env {
        name        = "BlumenauSus__BaseUrl"
        secret_name = "blumenau-sus-base-url"
      }

      env {
        name        = "BlumenauSus__ClientId"
        secret_name = "blumenau-sus-client-id"
      }

      env {
        name        = "BlumenauSus__EmailDomain"
        secret_name = "blumenau-sus-email-domain"
      }

      env {
        name        = "Telegram__BotToken"
        secret_name = "telegram-bot-token"
      }

      env {
        name  = "AZURE_CLIENT_ID"
        value = azurerm_user_assigned_identity.worker.client_id
      }

      env {
        name  = "SentAlerts__TableServiceUri"
        value = azurerm_storage_account.app.primary_table_endpoint
      }

      env {
        name  = "SentAlerts__TableName"
        value = azurerm_storage_table.sent_alerts.name
      }
    }
  }

  lifecycle {
    ignore_changes = [template[0].container[0].image]
  }

  tags = local.tags

  depends_on = [
    azurerm_role_assignment.worker_subscribers,
    azurerm_role_assignment.worker_blumenau_sus_base_url,
    azurerm_role_assignment.worker_blumenau_sus_client_id,
    azurerm_role_assignment.worker_blumenau_sus_email_domain,
    azurerm_role_assignment.worker_telegram_bot_token,
    azurerm_role_assignment.worker_sent_alerts,
  ]
}

resource "azurerm_monitor_scheduled_query_rules_alert_v2" "worker_failures" {
  name                = "alert-${var.workload}-worker-failures-${local.suffix}"
  location            = azurerm_resource_group.app.location
  resource_group_name = azurerm_resource_group.app.name
  description         = "The worker job failed at least 3 times in the last hour."

  scopes                  = [data.azurerm_log_analytics_workspace.cloud.id]
  severity                = 2
  evaluation_frequency    = "PT15M"
  window_duration         = "PT1H"
  auto_mitigation_enabled = true

  criteria {
    query                   = <<-KQL
      ContainerAppSystemLogs_CL
      | where JobName_s == "${azurerm_container_app_job.worker.name}"
      | where Reason_s == "BackoffLimitExceeded"
    KQL
    time_aggregation_method = "Count"
    operator                = "GreaterThanOrEqual"
    threshold               = 3
  }

  action {
    action_groups = [data.azurerm_monitor_action_group.cloud.id]
  }

  tags = local.tags
}

resource "azurerm_user_assigned_identity" "cd" {
  name                = "id-${var.workload}-cd-${local.suffix}"
  resource_group_name = azurerm_resource_group.app.name
  location            = azurerm_resource_group.app.location

  tags = local.tags
}

resource "azurerm_federated_identity_credential" "cd" {
  name                      = "github-prd"
  user_assigned_identity_id = azurerm_user_assigned_identity.cd.id

  issuer   = "https://token.actions.githubusercontent.com"
  audience = ["api://AzureADTokenExchange"]
  subject  = "repo:grabreu@314079170/med-slot@1505752237:environment:prd"
}

resource "azurerm_role_assignment" "cd_app" {
  principal_id   = azurerm_user_assigned_identity.cd.principal_id
  principal_type = "ServicePrincipal"

  role_definition_name = "Container Apps Jobs Contributor"
  scope                = azurerm_container_app_job.worker.id
}
