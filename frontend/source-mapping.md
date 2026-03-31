---
document_id: FE-MAP-001
title: Source Mapping
version: 1.0.0
status: informative
applies_to:
  - developers
  - mcp-server
tags:
  - source-mapping
  - index
  - mcp
use_cases:
  - mapping document IDs to file paths
  - resolving retrieval targets for MCP server
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# Frontend Source Mapping

This file maps every document ID in the frontend standards set to its file path. Use this for MCP resource resolution.

## Frontend standards

| Document ID | File | Title | Status |
|------------|------|-------|--------|
| FE-STD-INDEX-000 | [README.md](README.md) | Frontend Engineering Standards | normative |
| FE-STD-IDX-000 | [00-quick-reference.md](00-quick-reference.md) | Quick Reference - Task Routing | informative |
| FE-STD-001 | [01-overview-and-principles.md](01-overview-and-principles.md) | Overview and Principles | normative |
| FE-STD-002 | [02-architecture-and-project-structure.md](02-architecture-and-project-structure.md) | Architecture and Project Structure | normative |
| FE-STD-003 | [03-api-client-and-contracts.md](03-api-client-and-contracts.md) | API Client and Contracts | normative |
| FE-STD-004 | [04-security-and-authentication.md](04-security-and-authentication.md) | Security and Authentication | normative |
| FE-STD-005 | [05-state-management-and-data-fetching.md](05-state-management-and-data-fetching.md) | State Management and Data Fetching | normative |
| FE-STD-006 | [06-ui-components-and-design-system.md](06-ui-components-and-design-system.md) | UI Components and Design System | normative |
| FE-STD-007 | [07-forms-and-validation.md](07-forms-and-validation.md) | Forms and Validation | normative |
| FE-STD-008 | [08-testing-strategy.md](08-testing-strategy.md) | Testing Strategy | normative |
| FE-STD-009 | [09-observability-and-error-handling.md](09-observability-and-error-handling.md) | Observability and Error Handling | normative |
| FE-STD-010 | [10-performance-and-optimization.md](10-performance-and-optimization.md) | Performance and Optimization | normative |
| FE-STD-011 | [11-accessibility-and-i18n.md](11-accessibility-and-i18n.md) | Accessibility and Internationalisation | normative |
| FE-STD-012 | [12-governance-and-repository-standards.md](12-governance-and-repository-standards.md) | Governance and Repository Standards | normative |
| FE-STD-013 | [13-definition-of-done.md](13-definition-of-done.md) | Definition of Done | normative |
| FE-STD-014 | [14-packages-catalog.md](14-packages-catalog.md) | Packages Catalog | normative |
| FE-STD-015 | [15-code-generation-templates.md](15-code-generation-templates.md) | Code Generation Templates | normative |
| FE-STD-016 | [16-local-development.md](16-local-development.md) | Local Development | normative |
| FE-REG-001 | [standards-decision-registry.md](standards-decision-registry.md) | Standards Decision Registry | informative |
| FE-MAP-001 | [source-mapping.md](source-mapping.md) | Source Mapping | informative |

## Cross-stack dependency map

The following frontend documents have a normative dependency on a backend document. When the backend document changes, the linked frontend document must be reviewed.

| Frontend Document | Depends On (Backend) | Dependency Type |
|------------------|---------------------|-----------------|
| FE-STD-003 (API Client) | MS-MCP-STD-003 (API and Contracts) | Contract: ProblemDetails shape, pagination envelope, versioning |
| FE-STD-003 (API Client) | MS-MCP-STD-003 (Correlation ID) | Header: `X-Correlation-Id` propagation |
| FE-STD-004 (Security) | MS-MCP-STD-004 (Security and Access) | Auth: JWT bearer scheme, scope names, CORS policy |
| FE-STD-005 (State / Real-time) | MS-MCP-STD-006 (Event-Driven) | Events: domain event envelope for SSE/WebSocket integration |
| FE-STD-009 (Observability) | MS-MCP-STD-008A (Observability) | Tracing: W3C trace context, OTLP endpoint, Grafana stack |
| FE-STD-016 (Local Dev) | MS-MCP-STD-012 (Docker and Local Dev) | Infrastructure: Docker Compose service map |
| FE-STD-013 (DoD) | MS-MCP-STD-010 (Definition of Done) | Governance: DoD criteria parity |
| FE-STD-012 (Governance) | MS-MCP-STD-009 (Governance) | Governance: branching, CODEOWNERS, PR policy |
