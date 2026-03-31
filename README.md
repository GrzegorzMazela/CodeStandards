# CodeStandards

CodeStandards is a repository that combines:

1. Engineering standards documentation for backend and frontend development.
2. A .NET MCP server that exposes this documentation as searchable tools for AI assistants.

The main goal is to provide one reliable source of truth for implementation rules, patterns, and architecture guidance.

## Project Goals

- Keep backend and frontend standards in a single repository.
- Enable fast, natural-language lookup of standards sections.
- Ship a self-contained MCP server with documentation embedded in the binary.
- Support both local development and Docker-based runtime.

## What Is Inside

- `backend/`: Backend standards (.NET, ASP.NET Core, EF Core, CQRS, messaging, observability, security).
- `frontend/`: Frontend standards (React, TypeScript, Vite, state management, forms, testing, accessibility).
- `src/CodeStandards/CodeStandards.McpServer/`: MCP server project targeting .NET 10.
   - `Tools/StandardsTools.cs`: MCP tools implementation.
   - `Services/DocumentationService.cs`: Embedded docs loading and relevance-based search.
   - `Models/`: Document metadata and section models.
   - `Dockerfile`: Container image definition.

## How It Works

At build time, all Markdown files from `backend/` and `frontend/` are embedded as resources in the MCP server assembly. At runtime, the server reads those embedded resources and exposes them through MCP tools.

This means the server does not depend on external Markdown files after build.

## MCP Tools

| Tool | Purpose |
|------|---------|
| `search_standards` | Primary entry point. Searches standards and returns ranked, relevant sections. |
| `get_standard_document` | Returns the full content of a specific document by document ID or filename. |
| `list_standards` | Lists all available standards with IDs and metadata. |
| `get_quick_reference` | Returns quick routing tables for a selected domain. |

### Recommended Usage Flow

1. Call `search_standards` first with a specific query.
2. Read returned document IDs and choose the best match.
3. Call `get_standard_document` to get the full, normative specification.
4. Use `get_quick_reference` when you know the task category but not the exact document.
5. Use `list_standards` to browse available documents.

### Domain Parameter

Most tools accept a `domain` parameter:

- `frontend`
- `backend`
- `both`

## Prerequisites

- .NET SDK 10.0 or compatible preview for `net10.0` projects.
- Optional: Docker Desktop (if you want to run the server in a container).

## Run Locally

From repository root:

```bash
cd src/CodeStandards/CodeStandards.McpServer
dotnet run
```

The server starts with MCP HTTP transport enabled.

Default local endpoints depend on your ASP.NET Core launch profile and environment.
Common values used in this project:

- `https://localhost:5024`
- `http://localhost:6202` (fallback when local HTTPS certificate is not trusted)

## Connect an MCP Client

Example client configuration:

```json
{
   "servers": {
      "CodeStandards.McpServer": {
         "type": "http",
         "url": "https://localhost:5024"
      }
   }
}
```

If HTTPS fails because of a self-signed certificate, switch to:

- `http://localhost:6202`

## Run with Docker

Build the image from repository root:

```bash
docker build -f src/CodeStandards/CodeStandards.McpServer/Dockerfile -t codestandards-mcp:local .
```

Run the container:

```bash
docker run --rm -p 8080:8080 codestandards-mcp:local
```

Container endpoint:

- `http://localhost:8080`

## Typical Use Cases

- Ask for implementation guidance before writing backend or frontend code.
- Validate architecture decisions against team standards.
- Retrieve exact standards sections for code review comments.
- Use as a policy-aware context server for AI coding assistants.

## Additional Documentation

- MCP server details: `src/CodeStandards/CodeStandards.McpServer/README.md`
- Backend standards index: `backend/README.md`
- Frontend standards index: `frontend/README.md`