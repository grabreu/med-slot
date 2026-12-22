# 0004. Table Storage for sent alerts

- **Status:** accepted
- **Date:** 2026-12-22

## Context

The job runs every 15 minutes and exits, so it remembers nothing between runs. While an opening lasted, every run sent the same message again.

## Decision

Keep one row per sent alert in an Azure Table Storage table, in a storage account of this project, accessed with the worker's managed identity. The row is written after the message is sent and deleted when the opening is gone. Cosmos DB, already in the shared platform, was the alternative: a storage account has no fixed cost and keeps the project's data on its own.

## Consequences

Each opening is announced once, and the store costs next to nothing.

A new slot that appears while another is still open is not announced. If the message is sent and the row cannot be written, the next run sends it again. Running locally needs Azurite.
