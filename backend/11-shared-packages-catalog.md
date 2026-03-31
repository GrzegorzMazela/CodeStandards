---
document_id: MS-MCP-STD-011
title: Shared Packages Catalog - Microsoft and Mainstream OSS
version: 1.1.0
status: normative
applies_to:
  - developers
  - maintainers
  - mcp-server
tags:
  - packages
  - dotnet
  - kafka
  - rabbitmq
use_cases:
  - selecting approved packages
  - replacing organization-private libraries
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 11. Shared Packages Catalog

This chapter replaces organization-private packages with Microsoft-first and mainstream OSS options.

## Core platform

| Package | Purpose |
|---------|---------|
| Microsoft.AspNetCore.App | ASP.NET Core runtime and web stack |
| Microsoft.Extensions.* | DI, configuration, logging, options, hosting |
| Microsoft.AspNetCore.Authentication.JwtBearer | Bearer token authentication in ASP.NET Core |
| Microsoft.AspNetCore.Authorization | Authorization policies and requirements |

## Data access

| Package | Purpose |
|---------|---------|
| Microsoft.EntityFrameworkCore | ORM for SQL providers |
| Microsoft.EntityFrameworkCore.SqlServer | SQL Server provider |
| Microsoft.EntityFrameworkCore.Design | Migrations tooling |
| MongoDB.Driver | MongoDB client for .NET |
| Dapper | Lightweight SQL mapping when EF Core is not needed |

## Messaging

| Package | Purpose |
|---------|---------|
| Confluent.Kafka | Kafka producer and consumer client |
| RabbitMQ.Client | Low-level RabbitMQ client |
| Rebus | Lightweight service bus abstraction |
| Rebus.RabbitMq | RabbitMQ transport for Rebus |

## API and contracts

| Package | Purpose |
|---------|---------|
| Swashbuckle.AspNetCore | OpenAPI for REST |
| Asp.Versioning.Mvc | API versioning |
| Asp.Versioning.Mvc.ApiExplorer | API explorer support for versioning |
| HotChocolate.AspNetCore | GraphQL server |
| FluentValidation | Request validation |

## Mapping guidance

- Prefer explicit manual mapping for small and medium services.
- If mapping becomes repetitive, a mainstream mapper can be adopted only with a documented reason.

## Observability

| Package | Purpose |
|---------|---------|
| OpenTelemetry.Extensions.Hosting | OpenTelemetry setup for .NET |
| OpenTelemetry.Instrumentation.AspNetCore | ASP.NET Core telemetry |
| OpenTelemetry.Instrumentation.Http | HTTP client telemetry |
| OpenTelemetry.Instrumentation.SqlClient | SQL telemetry |
| OpenTelemetry.Exporter.OpenTelemetryProtocol | OTLP exporter |

## Testing

| Package | Purpose |
|---------|---------|
| xunit | Unit test framework |
| Shouldly | Assertions |
| Moq | Mocking |
| Microsoft.AspNetCore.Mvc.Testing | Integration tests with TestServer |
| Testcontainers | Real infrastructure in tests |

## Package policy

- Use Microsoft first where feature parity exists.
- Add third-party dependencies only with clear value and maintenance plan.
- Keep versions centralized in `Directory.Packages.props`.
- Avoid introducing a general-purpose framework package that hides application architecture.

