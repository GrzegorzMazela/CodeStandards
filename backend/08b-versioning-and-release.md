---
document_id: MS-MCP-STD-008B
title: Versioning and Release
version: 1.1.0
status: normative
applies_to:
  - developers
  - release-engineering
  - mcp-server
tags:
  - semver
  - release
  - versioning
use_cases:
  - planning version changes
  - versioning MCP contracts
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 08b. Versioning and Release

## Versioning model

- Use Semantic Versioning.
- MAJOR for breaking changes, MINOR for additive changes, PATCH for fixes.
- Tag releases in git and map build artifacts to tags.

## Contract-specific rule

- MCP tools, resources, prompts, REST DTOs, and event envelopes must all evolve under explicit version discipline.
- Breaking schema changes require a new major contract version or a separately versioned route/topic.

## Release flow

- Conventional commits are recommended for changelog grouping.
- Every release must have a rollback strategy or forward-fix strategy.
- Production release artifacts must be immutable and reproducible.

