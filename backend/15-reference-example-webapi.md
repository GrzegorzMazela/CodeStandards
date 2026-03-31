---
document_id: MS-MCP-STD-015
title: Reference Example Web API
version: 1.1.0
status: informative
applies_to:
  - developers
  - api
  - mcp-server
tags:
  - reference
  - example
use_cases:
  - building a reference implementation
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 15. Reference Example Web API

Use the following stack as a reference implementation baseline:

- ASP.NET Core minimal hosting model
- EF Core with SQL Server
- OpenTelemetry with OTLP exporter
- ASP.NET Core `JwtBearer` authentication and authorization policies
- Swashbuckle and API versioning
- Kafka with `Confluent.Kafka` or RabbitMQ with `RabbitMQ.Client`

This chapter is illustrative and does not override normative chapters.

