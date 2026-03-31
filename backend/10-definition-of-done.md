---
document_id: MS-MCP-STD-010
title: Definition of Done
version: 1.1.0
status: normative
applies_to:
  - developers
  - teams
  - mcp-server
tags:
  - done
  - checklist
use_cases:
  - validating release readiness
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 10. Definition of Done

A change is done only when all items are true:

- Functional requirements are implemented and reviewed.
- Unit and integration tests pass in CI.
- Security validation and dependency scanning pass.
- Observability signals are present and queryable.
- MCP-facing contracts are versioned and documented.
- Operational runbook impact is reviewed.

