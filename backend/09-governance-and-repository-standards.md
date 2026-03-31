---
document_id: MS-MCP-STD-009
title: Governance and Repository Standards
version: 1.1.0
status: normative
applies_to:
  - developers
  - maintainers
  - mcp-server
tags:
  - governance
  - repository
  - codeowners
use_cases:
  - setting repository policies
  - defining review expectations
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 09. Governance and Repository Standards

## Repository policy

- Use `CODEOWNERS` for mandatory review paths.
- Enforce branch protection on main and release branches.
- Require successful CI checks before merge.
- Protect documentation folders that define normative contracts.

## Pull request policy

- Keep PRs small and focused.
- Include linked work item, testing evidence, and rollback note.
- Require at least one approval from a code owner for normative document changes.

## Documentation policy

- Update architecture and contract docs when behavior changes.
- Keep MCP contracts and API docs synchronized.
- Do not merge code that breaks documented contract semantics without a corresponding versioning decision.

