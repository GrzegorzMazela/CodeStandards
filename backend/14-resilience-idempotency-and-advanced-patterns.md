---
document_id: MS-MCP-STD-014
title: Resilience, Idempotency, and Advanced Patterns
version: 1.1.0
status: normative
applies_to:
  - developers
  - integration
  - mcp-server
tags:
  - resilience
  - idempotency
  - outbox
  - saga
use_cases:
  - designing reliable integrations
  - handling retries safely
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 14. Resilience, Idempotency, and Advanced Patterns

## Resilience

- Use Polly-based retries for transient failures.
- Add circuit breaker and timeout policies for remote calls.
- Add concurrency limits for fragile downstream dependencies.

## Idempotency

- Require an idempotency key for retryable write operations.
- Persist the key with request fingerprint and result reference.
- Reject replays with conflicting payloads for the same key.

## Advanced patterns

- Use outbox and inbox for reliable integration.
- Use saga for long-running distributed workflows.
- Use feature flags for progressive rollout and safe rollback.

