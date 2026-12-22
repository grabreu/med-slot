terraform {
  required_version = "~> 1.17"

  backend "azurerm" {
    storage_account_name = "stgrabreutfstateprdbrs"
    container_name       = "tfstate"
    key                  = "med-slot-prd.tfstate"
    use_azuread_auth     = true
    use_cli              = true
  }

  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 5.0"
    }
  }
}

provider "azurerm" {
  features {}

  storage_use_azuread = true
}
