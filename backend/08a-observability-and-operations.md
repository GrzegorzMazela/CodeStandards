---
document_id: MS-MCP-STD-008A
title: Observability and Operations
version: 1.1.0
status: normative
applies_to:
  - developers
  - sre
  - mcp-server
tags:
  - opentelemetry
  - logs
  - metrics
  - traces
  - grafana
  - loki
use_cases:
  - configuring telemetry
  - selecting log collection and visualization tooling
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 08a. Observability and Operations

## Telemetry baseline

- Use OpenTelemetry for traces, metrics, and logs.
- Propagate W3C trace context end-to-end.
- Use consistent resource attributes: service name, version, environment, and instance id.

## Recommended OSS pipeline

- Instrument the application with OpenTelemetry.
- Send telemetry to an OpenTelemetry Collector.
- Forward logs to Loki.
- Visualize logs, metrics, and traces in Grafana.

This combination is recommended because it is widely adopted, vendor-neutral, and operationally simpler than building custom ingestion code.

## Application setup example

```csharp
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource
        .AddService(serviceName: "orders-api", serviceVersion: "1.0.0"))
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddSource("Orders.Application"))
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation())
    .WithLogging(logging => logging
        .AddOtlpExporter());
```

## Collector example

```yaml
receivers:
  otlp:
    protocols:
      grpc:
      http:

exporters:
  otlphttp/loki:
    endpoint: http://loki:3100/otlp

service:
  pipelines:
    logs:
      receivers: [otlp]
      exporters: [otlphttp/loki]
```

## Logging rules

- Use structured logs only.
- Include `correlationId`, `traceId`, and `spanId` when available.
- Avoid logging secrets, tokens, and full personal data payloads.
- Log business identifiers that help operations correlate failures.

## Dashboard guidance

- Grafana should expose API error rate, latency, throughput, and dependency failures.
- Loki queries should support lookup by correlation id and business id.
- Alerts must link to runbooks, not just raw dashboards.

## Alternative tools

- `Seq` is acceptable for local or smaller .NET-focused deployments where log-centric diagnostics matter more than a full OSS observability stack.
- `OpenSearch + OpenSearch Dashboards` is acceptable when the team already operates that stack.

