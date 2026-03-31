---
document_id: MS-MCP-STD-013C
title: Templates Tests
version: 1.1.0
status: normative
applies_to:
  - developers
  - testing
  - mcp-server
tags:
  - tests
  - xunit
  - shouldly
  - integration-tests
use_cases:
  - generating unit tests
  - generating integration tests
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 13c. Code Templates - Tests

## Unit tests

- Focus on business behavior and edge cases.
- Use Arrange, Act, Assert.
- Use `Shouldly` for readable assertions.

## Unit test example

```csharp
public sealed class OrderTests
{
    [Fact]
    public void Create_Should_Set_Status_To_Pending()
    {
        var order = Order.Create("C-1000", new[] { new CreateOrderItem("SKU-1", 2) });

        order.Status.ShouldBe("Pending");
    }
}
```

## Integration tests

- Use `Microsoft.AspNetCore.Mvc.Testing`.
- Use `Testcontainers` for SQL, MongoDB, Kafka, or RabbitMQ dependencies.
- Validate API responses, persistence, and event side effects.

## Integration test example

```csharp
public sealed class CreateOrderEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public CreateOrderEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_Should_Return_Created()
    {
        var response = await _client.PostAsJsonAsync("/v1/orders", new
        {
            customerId = "C-1000",
            items = new[] { new { sku = "SKU-1", quantity = 1 } }
        });

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
    }
}
```

