# 0002. Telegram for alerts

- **Status:** accepted
- **Date:** 2026-12-22

## Context

People need to be told quickly when an appointment opens. The project is personal, so the channel has to be free and simple to run.

## Decision

Send the alerts with a Telegram bot, calling the Bot API directly with `HttpClient`.

## Consequences

Sending is free and takes one request with a token.

Each subscriber needs the Telegram app, and has to message the bot once before it can reach them.
