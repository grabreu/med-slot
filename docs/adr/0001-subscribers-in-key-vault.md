# 0001. Subscribers in Key Vault

- **Status:** accepted
- **Date:** 2026-12-22

## Context

The worker needs the list of people to check for, with their personal data. The list rarely changes, and the repository is public.

## Decision

Keep the whole list as one JSON secret in the shared Key Vault. The job reads it as the `Subscribers` environment variable. There is no database and no screen to manage it.

## Consequences

No storage to run, and the personal data stays in one place with access control.

Every change means editing the JSON by hand and uploading it again, and a malformed file makes every run fail. If the list starts changing often, or people need to sign up by themselves, move it to a database.
