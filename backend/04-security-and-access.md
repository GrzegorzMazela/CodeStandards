---
document_id: MS-MCP-STD-004
title: Security and Access
version: 1.1.0
status: normative
applies_to:
  - developers
  - api
  - mcp-server
tags:
  - security
  - authentication
  - authorization
  - aspnetcore
use_cases:
  - implementing authentication in ASP.NET Core
  - applying authorization policies
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 04. Security and Access

## Identity and authentication

- Implement authentication with built-in ASP.NET Core authentication middleware.
- Prefer `JwtBearer` for API-to-API and SPA-to-API scenarios.
- Prefer cookie authentication only for server-rendered web applications.
- Do not couple the standard to a specific identity provider.

## Authorization

- Use ASP.NET Core authorization policies.
- Keep requirements explicit and named by capability, not by role label alone.
- Enforce authorization in API endpoints, GraphQL resolvers, and MCP tool handlers.

## Example JWT bearer setup

```csharp
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["Authentication:Authority"];
        options.Audience = builder.Configuration["Authentication:Audience"];
        options.RequireHttpsMetadata = true;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("orders.write", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("scope", "orders.write"));
});
```

## Endpoint enforcement example

```csharp
app.MapPost("/v1/orders", HandleCreateOrder)
   .RequireAuthorization("orders.write");
```

## Secret and configuration management

- Never commit secrets to source control.
- Keep local secrets in user secrets, environment variables, or excluded `.env` files.
- External secret stores are allowed, but this standard does not require a specific cloud identity model.

## Security baseline

- Validate issuer, audience, lifetime, and signing key for bearer tokens.
- Log authorization failures without logging token contents.
- Audit privileged write operations.
- Treat anonymous endpoints as exceptions requiring explicit justification.

## CORS policy for SPA clients

- Define an explicit named CORS policy in the composition root. Never use the wildcard `AllowAnyOrigin` policy in production.
- Allow only the origins that host the SPA. Inject allowed origins from configuration — do not hard-code.
- Expose the `X-Correlation-Id` response header so browser clients can read and log it.
- Allow the `Authorization`, `Content-Type`, and `X-Correlation-Id` headers.

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("spa", policy =>
    {
        policy.WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
              .AllowAnyMethod()
              .WithHeaders("Authorization", "Content-Type", "X-Correlation-Id")
              .WithExposedHeaders("X-Correlation-Id")
              .AllowCredentials();
    });
});

// Must come before UseAuthentication and UseAuthorization:
app.UseCors("spa");
```

Local development override (`.env` / user secrets):
```json
{
  "Cors": {
    "AllowedOrigins": [ "https://localhost:5173" ]
  }
}
```

