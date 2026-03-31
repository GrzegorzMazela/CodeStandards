---
document_id: MS-MCP-STD-001
title: Overview and Principles
version: 1.1.0
status: normative
applies_to:
  - developers
  - architects
  - mcp-server
tags:
  - principles
  - baseline
  - architecture
  - machine-consumable
use_cases:
  - starting a new service
  - defining default engineering constraints
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 01. Overview and Principles

## Engineering baseline

- .NET 9 and ASP.NET Core are the default runtime stack.
- Design APIs and MCP contracts as stable, explicit, and versioned.
- Prefer minimal infrastructure magic over hidden framework conventions.
- Prefer OSS components that are mature, active, and operationally simple.

## Architectural principles

- Keep business logic isolated from transport and storage concerns.
- Treat REST, GraphQL, events, and MCP tools as separate contract surfaces.
- Assume observability and automated validation are required, not optional.
- Prefer additive evolution over in-place breaking changes.

## Non-functional defaults

- Availability target: 99.9 percent unless domain defines a stricter SLO.
- p95 API latency target: under 300 ms for non-streaming endpoints.
- Every service must expose health, readiness, and version endpoints.
- Every public contract must declare owner, version, and failure behavior.

## Minimum service shape

- One composition root in the API project.
- One application layer for use cases.
- One domain layer for business rules.
- One infrastructure layer for data stores and brokers.

## MCP indexing guidance

- Each heading in this document is a valid retrieval anchor.
- Metadata in frontmatter is part of the contract for indexing.
- Example code is normative only when the surrounding text states it is required.

