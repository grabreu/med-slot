# AGENTS.md

Guidelines for AI coding agents working in this repository.
Humans: see [README.md](README.md).

## Project context

Telegram alerts for open appointment slots in the Blumenau public health system (SUS).

| Path            | What              | Stack     |
| --------------- | ----------------- | --------- |
| `apps/worker`   | Backend Worker    | .NET      |
| `infra`         | Infrastructure    | Terraform |
| `docs/adr`      | Decision records  | Markdown  |
| `docs/runbooks` | Manual procedures | Markdown  |

## Before you start

1. Read the README of the area you are changing.
2. Check `docs/adr` for decisions related to your change.

## Ground rules

- **Language:** all code, comments, docs, commit messages and PR descriptions in English.
- **No language tooling at the root:** each app keeps its own tooling and config files in its folder under `apps/`.
- **Secrets:** never commit secrets, subscription IDs, tokens or `.tfstate` files.
- **Dependencies:** do not add new packages without a clear reason stated in the PR.
- **Decisions:** add an ADR for a new pattern.

## Do not

- Run `terraform apply`, `destroy` or `import`. Terraform is applied locally by a human.
- Push directly to `main`, force-push, or rewrite history.
- Edit workflows in `.github/workflows` unless the task is about CI/CD.
- Edit accepted ADRs. Supersede them with a new ADR instead.

## Verifying changes

Run the checks in the README of each area you changed.

## Conventions

- Commits: [Conventional Commits](https://www.conventionalcommits.org) with the area as scope, e.g. `docs(worker): update readme`.
- Branches: `<type>/<short-description>`, e.g. `docs/update-readme`.
- Docs: update the relevant README when behavior, commands or configuration change.
