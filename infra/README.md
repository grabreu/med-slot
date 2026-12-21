# Infra

Requires Terraform `~> 1.17`, the Azure CLI and access to the Terraform state storage. Run the commands from the repository root.

## Run

Once:

```powershell
az login
$env:ARM_SUBSCRIPTION_ID = az account show --query id --output tsv
terraform -chdir=infra/envs/prd init
```

Then:

```powershell
terraform -chdir=infra/envs/prd plan
terraform -chdir=infra/envs/prd apply
```

## Commands

```powershell
# checks
terraform fmt -check -recursive infra
terraform -chdir=infra/envs/prd init -backend=false
terraform -chdir=infra/envs/prd validate
```

## Deploy

Terraform is applied locally by a human; CI only runs fmt and validate.
