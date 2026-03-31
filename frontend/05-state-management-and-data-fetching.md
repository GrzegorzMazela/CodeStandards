---
document_id: FE-STD-005
title: State Management and Data Fetching
version: 1.0.0
status: normative
applies_to:
  - developers
  - mcp-server
tags:
  - state
  - tanstack-query
  - zustand
  - data-fetching
  - caching
use_cases:
  - setting up server state with TanStack Query
  - managing client-local state with Zustand
  - implementing optimistic updates
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 05. State Management and Data Fetching

## State taxonomy

| State type | Definition | Solution |
|-----------|-----------|---------|
| Server state | Data that lives on the server and is fetched asynchronously | TanStack Query v5 |
| Global client state | UI-local state shared across unrelated components | Zustand v5 |
| Local component state | State that belongs to a single component or subtree | `useState` / `useReducer` |
| URL state | Filters, pagination, tabs visible in the address bar | TanStack Router search params |
| Form state | In-flight form values and validation | React Hook Form (see chapter 07) |

Do not use a global store for server state. Do not use TanStack Query for purely local UI state.

## TanStack Query setup

```typescript
// src/app/providers.tsx
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { ReactQueryDevtools } from '@tanstack/react-query-devtools';

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      staleTime: 60_000,          // 1 minute — data is fresh
      gcTime: 5 * 60_000,         // 5 minutes — cache retention
      retry: (failureCount, error) => {
        if (isApiError(error) && error.status < 500) return false; // no retry on 4xx
        return failureCount < 2;
      },
      refetchOnWindowFocus: true,
    },
    mutations: {
      retry: false,
    },
  },
});

export function Providers({ children }: { children: React.ReactNode }) {
  return (
    <QueryClientProvider client={queryClient}>
      {children}
      {import.meta.env.DEV && <ReactQueryDevtools />}
    </QueryClientProvider>
  );
}
```

## Query factory pattern

Define all queries and mutations as factories in a `queries/` file within the feature. This centralises cache key management and avoids key-string duplication.

```typescript
// src/features/orders/queries/ordersQueries.ts
import { queryOptions, infiniteQueryOptions } from '@tanstack/react-query';
import { apiFetch, apiClient } from '@/shared/api/client';

export const ordersQueries = {
  all: () => ({ queryKey: ['orders'] as const }),

  lists: () => ({
    queryKey: [...ordersQueries.all().queryKey, 'list'] as const,
  }),

  list: (params: { page: number; pageSize: number }) =>
    queryOptions({
      queryKey: [...ordersQueries.lists().queryKey, params] as const,
      queryFn: () =>
        apiFetch(apiClient.GET('/v1/orders', { params: { query: params } })),
    }),

  detail: (id: string) =>
    queryOptions({
      queryKey: [...ordersQueries.all().queryKey, 'detail', id] as const,
      queryFn: () =>
        apiFetch(apiClient.GET('/v1/orders/{id}', { params: { path: { id } } })),
      enabled: !!id,
    }),
};
```

## Mutations with cache invalidation

```typescript
// src/features/orders/queries/ordersQueries.ts (mutations)
import { useMutation, useQueryClient } from '@tanstack/react-query';

export function useCreateOrderMutation() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (dto: CreateOrderDto) =>
      apiFetch(apiClient.POST('/v1/orders', { body: dto })),
    onSuccess: () => {
      // Invalidate all list queries so the new item appears
      queryClient.invalidateQueries({ queryKey: ordersQueries.lists().queryKey });
    },
  });
}
```

## Optimistic updates

Use optimistic updates for mutations that modify a list item where latency matters for perceived responsiveness.

```typescript
export function useUpdateOrderStatusMutation() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, status }: { id: string; status: string }) =>
      apiFetch(apiClient.PATCH('/v1/orders/{id}/status', {
        params: { path: { id } },
        body: { status },
      })),
    onMutate: async ({ id, status }) => {
      await queryClient.cancelQueries(ordersQueries.detail(id));
      const previous = queryClient.getQueryData(ordersQueries.detail(id).queryKey);
      queryClient.setQueryData(ordersQueries.detail(id).queryKey, (old: Order) => ({
        ...old,
        status,
      }));
      return { previous };
    },
    onError: (_err, { id }, context) => {
      if (context?.previous) {
        queryClient.setQueryData(ordersQueries.detail(id).queryKey, context.previous);
      }
    },
    onSettled: (_data, _err, { id }) => {
      queryClient.invalidateQueries(ordersQueries.detail(id));
    },
  });
}
```

## Infinite scroll

```typescript
export const ordersInfiniteQuery = (pageSize: number) =>
  infiniteQueryOptions({
    queryKey: [...ordersQueries.lists().queryKey, 'infinite', pageSize] as const,
    queryFn: ({ pageParam = 1 }) =>
      apiFetch(
        apiClient.GET('/v1/orders', { params: { query: { page: pageParam, pageSize } } })
      ),
    initialPageParam: 1,
    getNextPageParam: (lastPage) => {
      const hasMore = lastPage.page * lastPage.pageSize < lastPage.totalCount;
      return hasMore ? lastPage.page + 1 : undefined;
    },
  });
```

## Zustand — global client state

Use Zustand only for UI state that genuinely needs to be shared across non-parent–child components: sidebar open/close, active theme, notification queue, unsaved-changes flag.

```typescript
// src/shared/store/uiStore.ts
import { create } from 'zustand';

interface UiState {
  sidebarOpen: boolean;
  toggleSidebar: () => void;
  notifications: Notification[];
  pushNotification: (n: Notification) => void;
  dismissNotification: (id: string) => void;
}

export const useUiStore = create<UiState>((set) => ({
  sidebarOpen: false,
  toggleSidebar: () => set((s) => ({ sidebarOpen: !s.sidebarOpen })),
  notifications: [],
  pushNotification: (n) =>
    set((s) => ({ notifications: [...s.notifications, n] })),
  dismissNotification: (id) =>
    set((s) => ({ notifications: s.notifications.filter((n) => n.id !== id) })),
}));
```

## URL state for filters and pagination

Persist list filters and pagination in the URL so users can share and bookmark views. Use TanStack Router's typed search params.

```typescript
// src/routes/orders/index.tsx
import { createFileRoute } from '@tanstack/react-router';
import { z } from 'zod';

const ordersSearchSchema = z.object({
  page: z.number().int().positive().default(1),
  pageSize: z.number().int().positive().default(20),
  status: z.string().optional(),
});

export const Route = createFileRoute('/orders/')({
  validateSearch: ordersSearchSchema,
  component: OrdersPage,
});
```

## Rules

- Server state lives in TanStack Query. Never copy fetched data into a Zustand store.
- Query keys are defined centrally in the feature's query factory — never inline strings.
- Mutations always invalidate or update the relevant cache entries on success.
- Errors from mutations are surfaced via React Hook Form's `setError` or a toast notification, not silent failures.
- Do not call `refetch()` imperatively as a substitute for proper invalidation.

## Real-time and server-push updates

The backend publishes domain events via Kafka or RabbitMQ (see `/backend/06-event-driven-and-messaging.md`). The frontend receives these events through one of the following mechanisms — the choice is mandated per domain, not per component.

| Mechanism | When to use | Notes |
|-----------|------------|-------|
| **Server-Sent Events (SSE)** | Push of low-to-medium volume domain events to the browser | Preferred: HTTP/1.1 compatible, automatic reconnect, no extra library |
| **WebSocket** | Bidirectional, high-frequency updates (e.g. live dashboards, collaborative editing) | Use only when SSE is insufficient |
| **Polling via `refetchInterval`** | Simple, non-critical status checks where no server push is available | Maximum interval 30 s; disable when tab is in background |

### SSE integration with TanStack Query

When the backend exposes an SSE endpoint, subscribe once at the provider level and invalidate the relevant query on each event — do not maintain a parallel data store.

```typescript
// src/features/orders/hooks/useOrderEvents.ts
import { useQueryClient } from '@tanstack/react-query';
import { useEffect } from 'react';
import { ordersQueries } from '../queries/ordersQueries';

export function useOrderEvents() {
  const queryClient = useQueryClient();

  useEffect(() => {
    const source = new EventSource(
      `${import.meta.env.VITE_API_BASE_URL}/v1/orders/events`,
      { withCredentials: true }
    );

    source.addEventListener('order.created', () => {
      queryClient.invalidateQueries({ queryKey: ordersQueries.lists().queryKey });
    });
    source.addEventListener('order.status-changed', (e) => {
      const { orderId } = JSON.parse(e.data) as { orderId: string };
      queryClient.invalidateQueries({ queryKey: ordersQueries.detail(orderId).queryKey });
    });

    source.onerror = () => source.close(); // let browser auto-reconnect

    return () => source.close();
  }, [queryClient]);
}
```

- SSE connections are not authenticated by cookie by default in all browsers. Pass the access token as a query parameter only over HTTPS, or use a short-lived ticket endpoint to exchange a one-time SSE token.
- Do not open more than one SSE connection per application session.
- Do not store SSE payloads in Zustand or local component state — always route through TanStack Query invalidation.
