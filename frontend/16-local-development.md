---
document_id: FE-STD-016
title: Local Development
version: 1.0.0
status: normative
applies_to:
  - developers
  - mcp-server
tags:
  - local-development
  - docker
  - vite
  - proxy
use_cases:
  - running the frontend against a local backend
  - configuring HTTPS in dev
  - integrating with Docker Compose
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 16. Local Development

## Overview

The frontend development server (Vite) runs at `https://localhost:5173`. The backend services are started via Docker Compose as defined in `/backend/12-docker-and-local-development.md`. The two stacks communicate over localhost; the Vite proxy eliminates CORS issues during development.

## Required local toolchain

| Tool | Minimum version | Purpose |
|------|----------------|---------|
| Node.js LTS | 22.x | Runtime for dev tooling |
| npm | 10.x | Package manager |
| Docker Desktop | 4.x | Backend services via Compose |
| mkcert | 1.4.x | Locally trusted TLS certificate |

## HTTPS setup with mkcert

All environments must serve over HTTPS (chapter 04). For local development:

```bash
# Install mkcert once per machine
mkcert -install

# Generate a cert for localhost
mkcert localhost 127.0.0.1

# Place the generated files in the project root (excluded by .gitignore)
# localhost.pem and localhost-key.pem
```

```typescript
// vite.config.ts (server section)
import fs from 'fs';
import path from 'path';

export default defineConfig({
  server: {
    https: {
      key: fs.readFileSync(path.resolve(__dirname, 'localhost-key.pem')),
      cert: fs.readFileSync(path.resolve(__dirname, 'localhost.pem')),
    },
    port: 5173,
    proxy: {
      '/api': {
        target: 'https://localhost:5000',
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/api/, ''),
        secure: false, // allow self-signed cert on the backend in dev
      },
    },
  },
});
```

Using a proxy means all calls to `/api/v1/...` from the browser are forwarded to the backend at `https://localhost:5000/v1/...`. This sidesteps CORS entirely in local development.

## Environment variables for local dev

Create a `.env.local` file (excluded from git via `.gitignore`). Never commit this file.

```text
# .env.local — NOT committed, see .env.example for documentation

VITE_API_BASE_URL=https://localhost:5173/api
VITE_AUTH_AUTHORITY=https://localhost:8080/realms/my-realm
VITE_AUTH_CLIENT_ID=my-spa-client
VITE_APP_NAME=my-app
VITE_APP_VERSION=local
VITE_SENTRY_DSN=
VITE_OTEL_EXPORTER_OTLP_ENDPOINT=http://localhost:4318/v1/traces
```

When using the Vite proxy, `VITE_API_BASE_URL` points at the Vite server itself (not the backend directly). In staging and production, it points at the real API base URL.

## Docker Compose integration

The backend's `docker-compose.yml` starts all services. Start it from the `/backend` folder before running the FE dev server.

```bash
# From the /backend folder
docker compose up -d

# Then from the /frontend folder
npm run dev
```

The recommended local service map:

| Service | Address | Purpose |
|---------|---------|---------|
| ASP.NET Core API | `https://localhost:5000` | REST API |
| Keycloak / Auth | `https://localhost:8080` | OIDC identity provider |
| Grafana | `http://localhost:3000` | Traces and logs |
| OpenTelemetry Collector | `http://localhost:4318` | OTLP endpoint |

## OpenAPI type regeneration

After pulling backend changes, regenerate the API types:

```bash
npm run generate:api
```

This hits the running backend's OpenAPI endpoint. The backend must be running before regeneration. After regeneration, TypeScript errors will appear at any call sites whose types have changed — fix them before proceeding.

## MSW in development

MSW is configured for tests only (chapter 08). Do **not** enable the MSW service worker in the development browser session — always call the real (Dockerized) backend. Enabling MSW in the main application would hide integration issues.

## Hot Module Replacement

Vite HMR is active by default. React Fast Refresh preserves component state across edits. If state becomes stale after a complex refactor, do a full page reload (`Ctrl+R`).

## IDE setup

- Install the official **Tailwind CSS IntelliSense** VS Code extension for class autocompletion.
- Install **ESLint** and **Prettier** VS Code extensions. Set `"editor.formatOnSave": true` and `"editor.defaultFormatter": "esbenp.prettier-vscode"` in workspace settings.
- The workspace `settings.json` should NOT be committed unless widely agreed by the team (add to `.gitignore`).

## MCP ingestion guidance

- Use section headers as classification boundaries.
- The proxy configuration code fence is a normative local-dev contract.
- The service map table is normative for local environment expectations.
- Treat code fences as implementation exemplars.
