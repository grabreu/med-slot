# 0003. Scheduled Container Apps Job

- **Status:** accepted
- **Date:** 2026-12-22

## Context

Checking for openings is a short task that repeats. Nothing calls the worker, and checking overnight is not needed.

## Decision

Run the worker as an Azure Container Apps Job on a cron schedule: each run checks every active subscriber and exits. It runs every 15 minutes from 08:00 to 23:45 Brasília time.

## Consequences

Nothing stays running between checks.

The process keeps no memory between runs, so anything it has to remember needs external storage. An opening can take up to 15 minutes to be noticed, or until 08:00 if it shows up overnight. The cron expression is in UTC.
