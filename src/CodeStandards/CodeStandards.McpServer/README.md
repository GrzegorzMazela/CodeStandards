# CodeStandards MCP Server

An MCP server that exposes engineering standards for frontend (React/TypeScript) and backend (.NET/ASP.NET Core) development as intelligent, searchable tools for Copilot and other MCP clients.

All documentation is **embedded directly in the binary** — no external files required at runtime.

## Available Tools

| Tool | Description |
|------|-------------|
| `search_standards` | **Primary tool.** Searches all standards and returns relevant sections ranked by relevance score. |
| `get_standard_document` | Returns the full content of a specific standard document by ID or filename. |
| `list_standards` | Lists all available standard documents with IDs, titles, and use cases. |
| `get_quick_reference` | Returns the task-to-document routing table for a given domain. |

### Recommended usage flow

1. **`search_standards`** — always call this first. Use specific keywords (e.g. `"JWT bearer token"`, `"CQRS handler"`, `"TanStack Query cache"`).
2. **`get_standard_document`** — follow up with the document ID from search results to read the complete specification.
3. **`get_quick_reference`** — call with `"frontend"` or `"backend"` when you know the task category but not the document.
4. **`list_standards`** — browse the full catalog when discovering what standards exist.

### Domain parameter

All tools accept a `domain` parameter:
- `"frontend"` — React, TypeScript, Vite, TanStack Query, Zustand, shadcn/ui, Zod, Playwright
- `"backend"` — .NET, ASP.NET Core, EF Core, CQRS, Kafka, RabbitMQ, OpenTelemetry
- `"both"` — search across all standards (default for `search_standards` and `list_standards`)

## Developing locally

Configure your IDE to connect to the server:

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

> **VS Code note:** Use `http://localhost:6202` if HTTPS with a self-signed certificate fails.

## Docker

`Dockerfile` is located directly in the project directory: `src/CodeStandards/CodeStandards.McpServer/Dockerfile`.

Build image from repository root:

```bash
docker build -f src/CodeStandards/CodeStandards.McpServer/Dockerfile -t codestandards-mcp:local .
```

Run container:

```bash
docker run --rm -p 8080:8080 codestandards-mcp:local
```

Server endpoint inside container:
- `http://localhost:8080`

## Documentation coverage

| Domain | Documents |
|--------|-----------|
| Backend | 26 files — architecture, API contracts, security, CQRS, messaging, observability, templates |
| Frontend | 20 files — project structure, API client, auth, state management, UI components, forms, testing, a11y |

All markdown files from the `backend/` and `frontend/` folders are embedded as resources at build time via `<EmbeddedResource>` in the project file.
