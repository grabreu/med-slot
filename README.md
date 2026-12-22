# Med Slot

[![Worker Pipeline](https://github.com/grabreu/med-slot/actions/workflows/worker.yml/badge.svg?branch=main)](https://github.com/grabreu/med-slot/actions/workflows/worker.yml)
[![Infra Pipeline](https://github.com/grabreu/med-slot/actions/workflows/infra.yml/badge.svg?branch=main)](https://github.com/grabreu/med-slot/actions/workflows/infra.yml)
[![License](https://img.shields.io/github/license/grabreu/med-slot)](LICENSE)

Telegram alerts for open appointment slots in the Blumenau public health system (SUS).

Docs: [`adr`](docs/adr), [`runbooks`](docs/runbooks).

## Architecture

```mermaid
flowchart LR
  cron((Every 15 min<br/>08:00 to 23:45 BRT)) --> worker[Worker<br/>.NET<br/>Azure Container Apps Job]
  worker -->|checks for open slots| health[Public health<br/>system]
  worker -.->|alert| telegram[Telegram]
  worker -.->|sent alerts| table[(Table Storage)]
  ci[GitHub Actions] -->|image| ghcr[(GHCR)]
  ghcr --> worker
  ci -->|OIDC| worker
```

Dashed lines are planned.

| Component | Stack     | Path                         |
| --------- | --------- | ---------------------------- |
| Worker    | .NET      | [`apps/worker`](apps/worker) |
| Infra     | Terraform | [`infra`](infra)             |

## License

Licensed under the [MIT License](LICENSE).
