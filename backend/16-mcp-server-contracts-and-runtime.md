---
document_id: MS-MCP-STD-016
title: MCP Server Contracts and Runtime Model
version: 1.1.0
status: normative
applies_to:
  - developers
  - mcp-server
  - agents
tags:
  - mcp
  - contracts
  - runtime
  - tools
  - resources
  - prompts
use_cases:
  - designing MCP contracts
  - indexing documentation into an MCP server
  - validating runtime behavior
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 16. MCP Server Contracts and Runtime Model

## Contract types

- Tool: action operation that may have side effects.
- Resource: read-oriented data source.
- Prompt: reusable parameterized instruction.

## Required contract fields

- stable id
- human-readable name and description
- semantic version
- input schema in JSON Schema when applicable
- output schema
- error codes and categories
- authentication and authorization requirements
- observability requirements
- timeout expectations

## Tool descriptor example

```json
{
  "tool_id": "orders.create",
  "name": "create-order",
  "version": "1.0.0",
  "description": "Creates a new order.",
  "input_schema": {
    "type": "object",
    "required": ["customerId", "items"],
    "properties": {
      "customerId": { "type": "string" },
      "items": {
        "type": "array",
        "items": {
          "type": "object",
          "required": ["sku", "quantity"]
        }
      }
    }
  },
  "output_schema": {
    "type": "object",
    "required": ["orderId", "status"]
  },
  "auth": {
    "scheme": "bearer",
    "policies": ["orders.write"]
  }
}
```

## Runtime rules

- All tool calls must be logged with correlation id.
- Validation errors must be deterministic and machine-parseable.
- Breaking contract changes require a major version bump.
- Deprecated contracts must include migration guidance and removal target.
- Tool handlers must not leak framework exceptions directly to callers.

## Resource modeling rules

- Resource URIs must be stable and transport-neutral.
- Representations must declare format and pagination behavior where relevant.
- Dynamic resources must declare parameter schema.

## Prompt modeling rules

- Prompts must have version, owner, and expected output shape.
- Safety constraints must be explicit.
- Prompt parameters must be typed and validated before expansion.

## Error shape

```json
{
  "errors": [
    {
      "code": "validation_error",
      "message": "fieldId is required",
      "category": "business",
      "retryable": false,
      "correlationId": "8a6baf65-1d1b-4f61-bc16-a6b6c4cd6d4a"
    }
  ]
}
```

## MCP ingestion rules for this folder

- Treat each markdown file as a retrievable resource.
- Treat frontmatter as resource metadata.
- Use first-level headings as chapter identifiers and second-level headings as section identifiers.
- Preserve code blocks because they are part of the normative retrieval corpus.

