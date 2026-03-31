---
document_id: MS-MCP-STD-012
title: Docker and Local Development
version: 1.1.0
status: normative
applies_to:
  - developers
  - devops
  - mcp-server
tags:
  - docker
  - local-development
use_cases:
  - running dependencies locally
  - building production-ready images
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 12. Docker and Local Development

## Local container baseline

- Use Docker Compose for local dependencies.
- Run API, database, Kafka or RabbitMQ, and observability stack locally when practical.
- Keep local environment variables in excluded `.env` files.

## Images

- Use official Microsoft .NET runtime and SDK images.
- Prefer multi-stage builds.
- Run containers as non-root where feasible.

## Example local stack

```yaml
services:
  api:
    build:
      context: .
      dockerfile: src/Company.Product.Api/Dockerfile
  rabbitmq:
    image: rabbitmq:3-management
  postgres:
    image: postgres:16
  grafana:
    image: grafana/grafana:latest
```

