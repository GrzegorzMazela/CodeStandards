---
document_id: MS-MCP-STD-013D
title: Templates MCP Tools
version: 1.1.0
status: normative
applies_to:
  - developers
  - mcp-server
tags:
  - mcp
  - tools
  - contracts
use_cases:
  - generating MCP tools
  - generating MCP contract tests
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 13d. Code Templates - MCP Tool Handler and Contracts

## Minimum template elements

- Tool descriptor with stable id and version.
- Input JSON schema and output schema.
- Handler with validation and error mapping.
- Contract tests for success and failure paths.
- Telemetry fields including correlation id.

## Tool descriptor example

```json
{
  "tool_id": "orders.create",
  "name": "create-order",
  "version": "1.0.0",
  "description": "Creates an order and returns the new identifier.",
  "input_schema": {
    "type": "object",
    "required": ["customerId", "items"]
  },
  "output_schema": {
    "type": "object",
    "required": ["orderId", "status"]
  }
}
```

