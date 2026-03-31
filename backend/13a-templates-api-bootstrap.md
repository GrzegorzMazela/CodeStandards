---
document_id: MS-MCP-STD-013A
title: Templates API Bootstrap
version: 1.1.0
status: normative
applies_to:
  - developers
  - api
  - mcp-server
tags:
  - bootstrap
  - programcs
  - configuration
use_cases:
  - creating Program.cs
  - defining composition root behavior
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 13a. Code Templates - API Bootstrap and Configuration

## Required bootstrap capabilities

- Configure `ProblemDetails` and exception middleware.
- Configure OpenAPI and API versioning.
- Register authentication and authorization policies.
- Register OpenTelemetry and health checks.
- Bind options from configuration with validation.

## Example Program.cs skeleton

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApiVersioning();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services.AddAuthorization();
builder.Services.AddOpenTelemetry();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.Run();
```

