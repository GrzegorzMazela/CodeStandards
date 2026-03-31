---
document_id: FE-STD-002
title: Architecture and Project Structure
version: 1.0.0
status: normative
applies_to:
  - developers
  - architects
  - mcp-server
tags:
  - architecture
  - project-structure
  - feature-slicing
use_cases:
  - structuring a new application
  - validating import direction
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 02. Architecture and Project Structure

## Mental model

The project is organised by **feature first**, not by technical type. Each feature is a self-contained vertical slice: components, hooks, queries, schemas, and types live together. Shared code is explicitly extracted only when consumed by two or more features.

## Canonical folder structure

```text
my-app/
├── public/                        # Static assets served verbatim
├── src/
│   ├── app/                       # Composition root
│   │   ├── App.tsx                # Root component — providers only
│   │   ├── router.tsx             # TanStack Router route tree
│   │   ├── providers.tsx          # QueryClient, Auth, Theme, i18n
│   │   └── main.tsx               # ReactDOM.createRoot entry point
│   │
│   ├── features/                  # Feature vertical slices
│   │   ├── auth/
│   │   │   ├── components/        # Login, Callback, LogoutButton
│   │   │   ├── hooks/             # useAuth, useCurrentUser
│   │   │   ├── queries/           # authQueries.ts (TanStack Query factories)
│   │   │   ├── schemas/           # loginSchema.ts (Zod)
│   │   │   ├── store/             # authStore.ts (Zustand slice)
│   │   │   ├── types.ts           # Feature-local types
│   │   │   └── index.ts           # Public API of the feature
│   │   ├── orders/
│   │   │   ├── components/
│   │   │   ├── hooks/
│   │   │   ├── queries/
│   │   │   ├── schemas/
│   │   │   ├── types.ts
│   │   │   └── index.ts
│   │   └── [feature-name]/
│   │
│   ├── shared/                    # Shared primitives
│   │   ├── api/                   # Generated API client and types
│   │   │   ├── generated/         # Auto-generated from OpenAPI (do not edit)
│   │   │   ├── client.ts          # ky instance, interceptors
│   │   │   └── errors.ts          # ApiError, ProblemDetails
│   │   ├── components/            # Truly generic UI (Button, Card, etc.)
│   │   ├── hooks/                 # useMediaQuery, useDebounce, etc.
│   │   ├── i18n/                  # i18next configuration, locale files
│   │   ├── lib/                   # Pure utility functions
│   │   ├── styles/                # Tailwind base, design tokens
│   │   └── types/                 # Global utility types
│   │
│   └── routes/                    # TanStack Router file-based routes
│       ├── __root.tsx
│       ├── index.tsx
│       ├── auth/
│       │   ├── login.tsx
│       │   └── callback.tsx
│       └── orders/
│           ├── index.tsx
│           └── $orderId.tsx
│
├── tests/
│   ├── unit/                      # Vitest unit tests (mirror src/)
│   ├── integration/               # Vitest component integration tests
│   └── e2e/                       # Playwright E2E tests
│
├── .env.example                   # Documented env vars (no secrets)
├── vite.config.ts
├── tailwind.config.ts
├── tsconfig.json
├── playwright.config.ts
└── package.json
```

## Import direction rules

- `app/` may import from `features/`, `shared/`, and `routes/`.
- `features/[name]/` may import from `shared/` only.
- Features must **not** import from other features directly — use shared abstractions or elevate shared state.
- `shared/` must **not** import from `features/`.
- `routes/` may import from `features/` and `shared/`.

These rules are enforced via ESLint `eslint-plugin-boundaries`.

## Feature index pattern

Each feature exposes a single `index.ts`. Only symbols exported from `index.ts` are importable by consumers.

```typescript
// src/features/orders/index.ts
export { OrderList } from './components/OrderList';
export { OrderDetailPage } from './components/OrderDetailPage';
export { useOrdersQuery } from './queries/ordersQueries';
export type { Order, CreateOrderDto } from './types';
```

Internal components, hooks, and schemas are never imported directly by path from outside the feature.

## Naming conventions

| Artefact | Convention | Example |
|----------|-----------|---------|
| React component file | PascalCase | `OrderList.tsx` |
| Hook file | camelCase prefixed `use` | `useOrdersQuery.ts` |
| Query factory file | camelCase, suffixed `Queries` | `ordersQueries.ts` |
| Zod schema file | camelCase, suffixed `Schema` | `createOrderSchema.ts` |
| Zustand store | camelCase, suffixed `Store` | `authStore.ts` |
| Route file | kebab-case per TanStack Router convention | `$orderId.tsx` |
| Type/interface | PascalCase | `Order`, `CreateOrderDto` |

## Environment variables

- All env vars must be prefixed with `VITE_` to be exposed to the browser bundle.
- Declare every variable in `.env.example` with a description comment.
- Never commit `.env.local`, `.env.production`, or any file containing real credentials.
- Use `import.meta.env.VITE_API_BASE_URL` — never `process.env`.

```text
# .env.example
VITE_API_BASE_URL=https://api.example.com   # Backend base URL
VITE_AUTH_AUTHORITY=https://auth.example.com # OIDC authority
VITE_AUTH_CLIENT_ID=my-spa-client           # OIDC client ID
VITE_SENTRY_DSN=                            # Leave blank for local dev
```

## Path aliases

Configure `@/` as an alias for `src/` in both `vite.config.ts` and `tsconfig.json`.

```typescript
// vite.config.ts (excerpt)
resolve: {
  alias: {
    '@': path.resolve(__dirname, 'src'),
  },
},
```

This avoids deep relative imports (`../../../../shared/...`) and makes refactoring safe.

## MCP ingestion guidance

- Use section headers as classification boundaries.
- The canonical folder structure tree is a normative layout contract.
- The import direction rules table is a normative constraint.
- Treat code fences as implementation exemplars rather than standalone documents.
