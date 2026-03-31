---
document_id: MS-MCP-STD-013B
title: Templates API and CQRS
version: 1.1.0
status: normative
applies_to:
  - developers
  - api
  - cqrs
  - mcp-server
tags:
  - templates
  - mediatr
  - cqrs
  - handlers
use_cases:
  - generating commands and queries
  - generating repositories and handlers
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 13b. Code Templates - API, CQRS, Domain, and Infrastructure

## Application patterns

- Use request DTO plus validator plus command or query handler.
- Use MediatR pipeline behaviors for validation and logging.
- Keep domain models independent from infrastructure concerns.
- Prefer explicit manual mapping from DTOs to domain and response models.

## Command example

```csharp
public sealed record CreateOrderCommand(string CustomerId, IReadOnlyList<CreateOrderItem> Items)
    : IRequest<CreateOrderResponse>;

public sealed class CreateOrderHandler : IRequestHandler<CreateOrderCommand, CreateOrderResponse>
{
    private readonly IOrderRepository _orders;

    public CreateOrderHandler(IOrderRepository orders)
    {
        _orders = orders;
    }

    public async Task<CreateOrderResponse> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = Order.Create(request.CustomerId, request.Items);
        await _orders.AddAsync(order, cancellationToken);
        return new CreateOrderResponse(order.Id, order.Status);
    }
}
```

## Manual mapping example

```csharp
public static OrderResponse ToResponse(Order order)
{
    return new OrderResponse(
        order.Id,
        order.CustomerId,
        order.Status,
        order.Items.Select(item => new OrderItemResponse(item.Sku, item.Quantity)).ToArray());
}
```

## Infrastructure patterns

- EF Core `DbContext` and migrations for SQL.
- MongoDB repositories with explicit indexes.
- Outbox publisher hosted service for reliable events.
- Broker-specific publisher implementations isolated in Infrastructure.

