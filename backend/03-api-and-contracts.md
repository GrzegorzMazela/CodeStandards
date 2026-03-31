---
document_id: MS-MCP-STD-003
title: API and Contracts
version: 1.1.0
status: normative
applies_to:
  - developers
  - api
  - mcp-server
tags:
  - rest
  - graphql
  - contracts
  - problem-details
use_cases:
  - designing public APIs
  - defining response and error contracts
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 03. API and Contracts

## REST baseline

- Use resource-oriented routes and correct HTTP semantics.
- Return RFC 7807 `ProblemDetails` for all error responses.
- Publish OpenAPI with Swashbuckle.
- Use explicit request and response DTOs instead of exposing entities.

## Example endpoint contract

```csharp
app.MapPost("/v1/orders", async (
    CreateOrderRequest request,
    IMediator mediator,
    CancellationToken cancellationToken) =>
{
    var result = await mediator.Send(new CreateOrderCommand(request.CustomerId, request.Items), cancellationToken);
    return Results.Created($"/v1/orders/{result.OrderId}", result);
})
.WithName("CreateOrder")
.Produces<CreateOrderResponse>(StatusCodes.Status201Created)
.ProducesProblem(StatusCodes.Status400BadRequest)
.ProducesProblem(StatusCodes.Status409Conflict);
```

## GraphQL baseline

- Use HotChocolate with explicit type boundaries.
- Apply depth and complexity limits.
- Enforce authorization policies per field for sensitive data.
- Keep mutations aligned with the same business rules as REST commands.

## Contract rules

- Never remove fields in minor versions.
- Additive changes only in minor versions.
- Breaking changes require a new versioned endpoint or schema strategy.
- Enum values must be added with care because generated clients may treat them as breaking.

## Validation error contract

- Return `400 Bad Request` with a `ProblemDetails` body for request validation failures (FluentValidation pipeline behavior is the default mechanism).
- The `ProblemDetails` body must include an `errors` property as a `Dictionary<string, string[]>` mapping field names to messages.
- Field names in the `errors` map must use lowercase camelCase to allow direct consumption by JavaScript clients without casing translation.
- Use `422 Unprocessable Entity` only for domain-level semantic errors that pass structural validation but violate business rules.

## Pagination contract

All list endpoints must return a common paged envelope. This contract is the single source of truth for FE clients.

```json
{
  "items": [],
  "totalCount": 0,
  "page": 1,
  "pageSize": 20
}
```

Corresponding C# response type:

```csharp
public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize);
```

## Correlation ID

- Accept the `X-Correlation-Id` header on all inbound requests.
- If the header is present, propagate its value into the current log scope and into all outbound HTTP calls.
- If the header is absent, generate a new UUID and treat it as the correlation ID for the request.
- Include `correlationId` in all `ProblemDetails` error responses as an extension property.

```csharp
// Example middleware excerpt
app.Use(async (context, next) =>
{
    var correlationId = context.Request.Headers["X-Correlation-Id"].FirstOrDefault()
                        ?? Guid.NewGuid().ToString();
    using var scope = logger.BeginScope(new { CorrelationId = correlationId });
    context.Response.Headers["X-Correlation-Id"] = correlationId;
    await next();
});
```

