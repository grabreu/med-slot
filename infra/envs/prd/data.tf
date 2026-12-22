data "azurerm_resource_group" "cloud" {
  name = "rg-grabreu-${local.suffix}"
}

data "azurerm_container_app_environment" "cloud" {
  name                = "cae-grabreu-${local.suffix}"
  resource_group_name = data.azurerm_resource_group.cloud.name
}

data "azurerm_key_vault" "cloud" {
  name                = "kv-grabreu-${local.suffix}"
  resource_group_name = data.azurerm_resource_group.cloud.name
}

data "azurerm_log_analytics_workspace" "cloud" {
  name                = "log-grabreu-${local.suffix}"
  resource_group_name = data.azurerm_resource_group.cloud.name
}

data "azurerm_monitor_action_group" "cloud" {
  name                = "ag-grabreu-${local.suffix}"
  resource_group_name = data.azurerm_resource_group.cloud.name
}
