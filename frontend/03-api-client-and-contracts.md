---
document_id: FE-STD-003
title: API Client and Contracts
version: 1.0.0
status: normative
applies_to:
  - developers
  - mcp-server
tags:
  - api
  - contracts
  - openapi
  - http-client
  - error-handling
use_cases:
  - setting up the HTTP client
  - generating typed API contracts
  - handling API errors uniformly
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 03. API Client and Contracts

## Contract-first integration

- Never write hand-crafted type definitions for API responses.
- Generate TypeScript types from the backend OpenAPI 3.x specification.
- Regenerate on every backend schema change — treat generated files as immutable build artefacts.
- The generator of choice is `openapi-typescript` (CLI, no runtime dependency).

```bash
# package.json script
"generate:api": "openapi-typescript http://localhost:5000/openapi/v1.json -o src/shared/api/generated/schema.ts"
```

The output is a `paths` and `components` namespace. Wrap it with `openapi-fetch` for a fully typed fetch client.

## HTTP client setup

Use `openapi-fetch` to wrap the generated schema. This provides end-to-end TypeScript inference for paths, request bodies, query params, and response types.

```typescript
// src/shared/api/client.ts
import createClient from 'openapi-fetch';
import type { paths } from './generated/schema';

export const apiClient = createClient<paths>({
  baseUrl: import.meta.env.VITE_API_BASE_URL,
});
```

### Request interceptor — attach bearer token

```typescript
// src/shared/api/client.ts (continued)
import { getAccessToken } from '@/features/auth';

apiClient.use({
  async onRequest({ request }) {
    const token = await getAccessToken();
    if (token) {
      request.headers.set('Authorization', `Bearer ${token}`);
    }
    return request;
  },
});
```

### Response interceptor — handle 401 refresh

```typescript
apiClient.use({
  async onResponse({ response }) {
    if (response.status === 401) {
      const refreshed = await refreshTokenSilently();
      if (!refreshed) {
        redirectToLogin();
      }
    }
    return response;
  },
});
```

## Error model

Backend services return `ProblemDetails` (RFC 7807 / RFC 9457) for all errors. RFC 9457 is the successor of RFC 7807; both use the same JSON shape. The frontend must parse this shape and expose structured errors to consuming code.

```typescript
// src/shared/api/errors.ts
export interface ProblemDetails {
  type?: string;
  title: string;
  status: number;
  detail?: string;
  instance?: string;
  errors?: Record<string, string[]>; // validation errors
  traceId?: string;
}

export class ApiError extends Error {
  readonly status: number;
  readonly problem: ProblemDetails;

  constructor(problem: ProblemDetails) {
    super(problem.detail ?? problem.title);
    this.name = 'ApiError';
    this.status = problem.status;
    this.problem = problem;
  }
}

export function isApiError(err: unknown): err is ApiError {
  return err instanceof ApiError;
}

export function isValidationError(err: unknown): err is ApiError {
  // Backend returns 400 for FluentValidation errors (ASP.NET Core default) and 422 for semantic validation.
  // Both may carry an `errors` map — treat either as a validation error.
  return isApiError(err) && (err.status === 400 || err.status === 422) && !!err.problem.errors;
}
```

## Query wrapper

Wrap every API call with a helper that converts unsuccessful responses to `ApiError`. Use this as the sole mechanism for API calls — never call `fetch` directly.

```typescript
// src/shared/api/client.ts
export async function apiFetch<T>(
  call: Promise<{ data?: T; error?: ProblemDetails; response: Response }>
): Promise<T> {
  const { data, error } = await call;
  if (error) {
    throw new ApiError(error as ProblemDetails);
  }
  return data as T;
}
```

Usage in a TanStack Query factory:

```typescript
// src/features/orders/queries/ordersQueries.ts
import { apiFetch, apiClient } from '@/shared/api/client';
import type { components } from '@/shared/api/generated/schema';

export type Order = components['schemas']['OrderDto'];

export const ordersQueries = {
  list: (params: { page: number; pageSize: number }) => ({
    queryKey: ['orders', 'list', params],
    queryFn: () =>
      apiFetch(
        apiClient.GET('/v1/orders', {
          params: { query: params },
        })
      ),
  }),
  detail: (id: string) => ({
    queryKey: ['orders', 'detail', id],
    queryFn: () =>
      apiFetch(apiClient.GET('/v1/orders/{id}', { params: { path: { id } } })),
  }),
};
```

## Correlation IDs

- Attach `X-Correlation-Id` header on every request using a UUID generated per page session.
- Log the correlation ID alongside errors so operations can link frontend errors to backend traces.

```typescript
import { v4 as uuidv4 } from 'uuid';
const sessionCorrelationId = uuidv4();

apiClient.use({
  onRequest({ request }) {
    request.headers.set('X-Correlation-Id', sessionCorrelationId);
    return request;
  },
});
```

## Versioning

- Always include the API version in the URL path (`/v1/`, `/v2/`).
- Do not use query parameter versioning (`?api-version=1`) — path versioning is explicit and cacheable.
- When the backend publishes a new major version, update the generated schema and bump the version segment. Maintain the old version call sites in a separate migration branch until all usages are migrated.

## API base URL configuration

- Read `VITE_API_BASE_URL` from environment.
- In local development, point at the backend running in Docker Compose or a local dev server.
- In CI and production, inject the correct URL through environment-specific build pipelines.
- Never hard-code host names or ports in source code.

## Pagination contract

All list endpoints return a standard envelope that the frontend relies upon:

```typescript
// src/shared/api/pagination.ts
export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}
```

TanStack Query's `useInfiniteQuery` should be used for infinite scroll variants.
