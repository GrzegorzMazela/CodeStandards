---
document_id: MS-MCP-STD-005
title: Data, Transactions, and Audit
version: 1.1.0
status: normative
applies_to:
  - developers
  - persistence
  - mcp-server
tags:
  - data
  - efcore
  - mongodb
  - audit
use_cases:
  - choosing a persistence model
  - designing transactions and audit metadata
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 05. Data, Transactions, and Audit

## Data access

- Use EF Core for relational workloads.
- Use MongoDB.Driver for document workloads.
- Use repositories only when they simplify aggregate persistence or hide complex queries.
- Use direct EF Core query composition for simple CRUD read paths.

## Transaction model

- Use local ACID transactions inside a single service boundary.
- Use outbox plus events for cross-service consistency.
- Implement optimistic concurrency where possible.
- Do not attempt distributed two-phase commit across services.

## EF Core example with audit metadata

```csharp
public sealed class OrderEntity
{
    public Guid Id { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTimeOffset ModifiedAtUtc { get; set; }
    public string ModifiedBy { get; set; } = string.Empty;
}
```

## Audit baseline

- Track `createdBy`, `createdAtUtc`, `modifiedBy`, and `modifiedAtUtc`.
- Propagate correlation id into application logs and data change logs.
- Keep audit records append-only where regulatory history matters.
- Separate business timestamps from infrastructure timestamps when both exist.

