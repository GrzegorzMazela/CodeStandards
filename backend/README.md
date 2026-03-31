---
document_id: MS-MCP-INDEX-000
title: Microsoft First MCP Engineering Standards
version: 1.1.0
status: normative
applies_to:
  - developers
  - architects
  - mcp-server
tags:
  - standards
  - index
  - dotnet
  - mcp
  - machine-consumable
use_cases:
  - navigating the documentation set
  - indexing the standards into an MCP server
  - selecting approved implementation patterns
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# Microsoft First MCP Engineering Standards

This folder contains a vendor-neutral baseline for building MCP-enabled .NET services and MCP server capabilities without organization-private platform packages.

## Design goals

- Prefer official ASP.NET Core, .NET, and Azure SDK building blocks when they materially reduce custom infrastructure.
- Prefer well-known OSS only where Microsoft does not provide a complete first-party solution.
- Keep contracts explicit enough to be consumed by both engineers and MCP servers.

## Scope

This set covers:

- solution structure and application layering
- REST, GraphQL, and MCP contract design
- ASP.NET Core authentication and authorization
- persistence, transactions, and audit metadata
- event-driven integration with Kafka or RabbitMQ
- observability with OpenTelemetry and OSS log analysis tools
- code generation templates and MCP runtime metadata

## Documentation Map

1. [01-overview-and-principles.md](01-overview-and-principles.md)
2. [02-architecture-and-solution-structure.md](02-architecture-and-solution-structure.md)
3. [03-api-and-contracts.md](03-api-and-contracts.md)
4. [04-security-and-access.md](04-security-and-access.md)
5. [05-data-transactions-and-audit.md](05-data-transactions-and-audit.md)
6. [06-event-driven-and-messaging.md](06-event-driven-and-messaging.md)
7. [08-observability-operations-and-versioning.md](08-observability-operations-and-versioning.md)
8. [08a-observability-and-operations.md](08a-observability-and-operations.md)
9. [08b-versioning-and-release.md](08b-versioning-and-release.md)
10. [09-governance-and-repository-standards.md](09-governance-and-repository-standards.md)
11. [10-definition-of-done.md](10-definition-of-done.md)
12. [11-shared-packages-catalog.md](11-shared-packages-catalog.md)
13. [11a-dependabot-and-cpm.md](11a-dependabot-and-cpm.md)
14. [12-docker-and-local-development.md](12-docker-and-local-development.md)
15. [13-code-generation-templates.md](13-code-generation-templates.md)
16. [13a-templates-api-bootstrap.md](13a-templates-api-bootstrap.md)
17. [13b-templates-api-and-cqrs.md](13b-templates-api-and-cqrs.md)
18. [13c-templates-tests.md](13c-templates-tests.md)
19. [13d-templates-mcp-tools.md](13d-templates-mcp-tools.md)
20. [14-resilience-idempotency-and-advanced-patterns.md](14-resilience-idempotency-and-advanced-patterns.md)
21. [15-reference-example-webapi.md](15-reference-example-webapi.md)
22. [16-mcp-server-contracts-and-runtime.md](16-mcp-server-contracts-and-runtime.md)
23. [standards-decision-registry.md](standards-decision-registry.md)
24. [source-mapping.md](source-mapping.md)

## Normative precedence

- Chapters 01-14 and 16 are normative.
- Chapter 15 is illustrative.
- Registry and mapping documents are informative.

## MCP ingestion note

Every chapter in this folder should be treated as machine-consumable source text. When indexing into an MCP server:

- use `document_id`, `status`, `tags`, and `use_cases` as searchable metadata
- preserve headings because they are the stable retrieval anchors
- prefer chapter-level retrieval first and section-level retrieval second

