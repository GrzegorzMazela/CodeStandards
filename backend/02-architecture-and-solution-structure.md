---
document_id: MS-MCP-STD-002
title: Architecture and Solution Structure
version: 1.1.0
status: normative
applies_to:
  - developers
  - architects
  - mcp-server
tags:
  - architecture
  - solution-structure
  - cqrs
use_cases:
  - structuring a new solution
  - validating dependency direction
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 02. Architecture and Solution Structure

## Suggested projects

- Company.Product.Api
- Company.Product.Application
- Company.Product.Domain
- Company.Product.Infrastructure
- Company.Product.Contracts
- Company.Product.Tests.Unit
- Company.Product.Tests.Integration

## Dependency direction

- Api -> Application and Contracts
- Application -> Domain and Contracts
- Infrastructure -> Application and Domain
- Tests reference the smallest layer necessary

## Rules

- Domain must not depend on ASP.NET Core, EF Core, RabbitMQ, Kafka, or MongoDB.
- API must not contain business rules beyond transport validation and policy enforcement.
- Infrastructure owns broker clients, repositories, and SDK-specific adapters.

## Example solution layout

```text
src/
  Company.Product.Api/
  Company.Product.Application/
  Company.Product.Domain/
  Company.Product.Infrastructure/
  Company.Product.Contracts/
tests/
  Company.Product.Tests.Unit/
  Company.Product.Tests.Integration/
```

## Example dependency registration boundary

```csharp
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPresentation();
```

## MCP ingestion guidance

- Use section headers as classification boundaries.
- Treat code fences as implementation exemplars rather than standalone documents.

