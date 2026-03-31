---
document_id: MS-MCP-STD-006
title: Event-Driven and Messaging
version: 1.1.0
status: normative
applies_to:
  - developers
  - integration
  - mcp-server
tags:
  - messaging
  - kafka
  - rabbitmq
  - outbox
use_cases:
  - choosing a broker
  - designing event contracts
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 06. Event-Driven and Messaging

## Approved broker options

- Kafka with `Confluent.Kafka` for event streams, replay, partitioning, and high-throughput integration.
- RabbitMQ with `RabbitMQ.Client` for queue-oriented workflows and command/event fan-out.

## Library guidance

- For RabbitMQ, prefer `Rebus.RabbitMq` when a higher-level bus abstraction is useful.
- For Kafka, prefer the native `Confluent.Kafka` client instead of an additional abstraction layer.

## Event contract rules

- Every event must include `eventName`, `eventVersion`, `occurredAtUtc`, and `correlationId`.
- Payload schemas must be explicit, versioned, and backward compatible for consumers.
- Producers own semantic versioning of the event contract.

## Event envelope example

```json
{
  "eventName": "orders.order-created",
  "eventVersion": "1.0",
  "occurredAtUtc": "2026-03-31T10:00:00Z",
  "correlationId": "8a6baf65-1d1b-4f61-bc16-a6b6c4cd6d4a",
  "payload": {
    "orderId": "6a25b8cd-1697-4c0a-832a-fc313f5da6af",
    "customerId": "C-1000"
  }
}
```

## Kafka producer example

```csharp
var config = new ProducerConfig
{
    BootstrapServers = configuration["Kafka:BootstrapServers"]
};

using var producer = new ProducerBuilder<string, string>(config).Build();

await producer.ProduceAsync(
    "orders.order-created",
    new Message<string, string>
    {
        Key = orderId.ToString(),
        Value = JsonSerializer.Serialize(envelope)
    },
    cancellationToken);
```

## RabbitMQ publishing example

```csharp
using var connection = await connectionFactory.CreateConnectionAsync(cancellationToken);
using var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

await channel.ExchangeDeclareAsync("orders", ExchangeType.Topic, durable: true, cancellationToken: cancellationToken);

var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(envelope));

await channel.BasicPublishAsync(
    exchange: "orders",
    routingKey: "orders.created",
    mandatory: true,
    body: body,
    cancellationToken: cancellationToken);
```

## Delivery reliability

- Use outbox persistence for publish reliability.
- Retry transient failures with bounded policies.
- Send poison messages to dead-letter queues or quarantine topics.
- Consumers must be idempotent.

