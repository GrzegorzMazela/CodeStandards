---
document_id: FE-STD-015
title: Code Generation Templates
version: 1.0.0
status: normative
applies_to:
  - developers
  - code-generation
  - mcp-server
tags:
  - templates
  - scaffolding
  - bootstrap
use_cases:
  - scaffolding a new feature
  - generating a new shared component
  - bootstrapping a new project
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 15. Code Generation Templates

Use these templates as canonical scaffolding inputs. When generating code with an AI assistant or a custom script, produce output that conforms to these patterns. Deviate only with a documented reason.

---

## Template: New feature scaffold

Creates the minimal file structure for a new feature. Replace `[feature]` with the feature name in camelCase and PascalCase as appropriate.

### File: `src/features/[feature]/types.ts`

```typescript
// Types that are specific to this feature and not generated from the API schema.
// For generated API types, import from '@/shared/api/generated/schema'.

export interface [Feature]Item {
  id: string;
  // ... domain fields
}
```

### File: `src/features/[feature]/queries/[feature]Queries.ts`

```typescript
import { queryOptions } from '@tanstack/react-query';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { apiFetch, apiClient } from '@/shared/api/client';
import type { components } from '@/shared/api/generated/schema';

export type [Feature]Dto = components['schemas']['[Feature]Dto'];

export const [feature]Queries = {
  all: () => ({ queryKey: ['[feature]'] as const }),

  lists: () => ({
    queryKey: [...[feature]Queries.all().queryKey, 'list'] as const,
  }),

  list: (params: { page: number; pageSize: number }) =>
    queryOptions({
      queryKey: [...[feature]Queries.lists().queryKey, params] as const,
      queryFn: () =>
        apiFetch(
          apiClient.GET('/v1/[feature]s', { params: { query: params } })
        ),
    }),

  detail: (id: string) =>
    queryOptions({
      queryKey: [...[feature]Queries.all().queryKey, 'detail', id] as const,
      queryFn: () =>
        apiFetch(
          apiClient.GET('/v1/[feature]s/{id}', { params: { path: { id } } })
        ),
      enabled: !!id,
    }),
};

export function useCreate[Feature]Mutation() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (dto: Create[Feature]Dto) =>
      apiFetch(apiClient.POST('/v1/[feature]s', { body: dto })),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: [feature]Queries.lists().queryKey });
    },
  });
}
```

### File: `src/features/[feature]/schemas/create[Feature]Schema.ts`

```typescript
import { z } from 'zod';

export const create[Feature]Schema = z.object({
  // Define fields and constraints
});

export type Create[Feature]FormValues = z.infer<typeof create[Feature]Schema>;
```

### File: `src/features/[feature]/components/[Feature]List.tsx`

```tsx
import { useQuery } from '@tanstack/react-query';
import { Skeleton } from '@/shared/components/ui/skeleton';
import { [feature]Queries } from '../queries/[feature]Queries';

export function [Feature]List() {
  const { data, isLoading, isError } = useQuery([feature]Queries.list({ page: 1, pageSize: 20 }));

  if (isLoading) {
    return (
      <div className="space-y-3" data-testid="[feature]-list-skeleton">
        {Array.from({ length: 5 }).map((_, i) => (
          <Skeleton key={i} className="h-16 w-full rounded-lg" />
        ))}
      </div>
    );
  }

  if (isError) return null; // Error boundary handles this

  if (!data?.items.length) {
    return (
      <p className="py-12 text-center text-sm text-text-muted">
        No [feature]s found
      </p>
    );
  }

  return (
    <ul aria-label="[Feature] list" className="space-y-2">
      {data.items.map((item) => (
        <li key={item.id}>
          {/* Render item */}
        </li>
      ))}
    </ul>
  );
}
```

### File: `src/features/[feature]/index.ts`

```typescript
// Public API of the [feature] feature — only export what consumers need
export { [Feature]List } from './components/[Feature]List';
export { [feature]Queries } from './queries/[feature]Queries';
export type { [Feature]Dto } from './queries/[feature]Queries';
```

---

## Template: New shared component

```tsx
// src/shared/components/[ComponentName].tsx
import { cn } from '@/shared/lib/utils';

interface [ComponentName]Props {
  className?: string;
  children: React.ReactNode;
}

export function [ComponentName]({ className, children }: [ComponentName]Props) {
  return (
    <div className={cn('/* base styles */', className)}>
      {children}
    </div>
  );
}
```

---

## Template: New Zustand store slice

```typescript
// src/features/[feature]/store/[feature]Store.ts
import { create } from 'zustand';

interface [Feature]State {
  // Define state shape
  selectedId: string | null;
  setSelectedId: (id: string | null) => void;
}

export const use[Feature]Store = create<[Feature]State>((set) => ({
  selectedId: null,
  setSelectedId: (id) => set({ selectedId: id }),
}));
```

---

## Template: New route

```typescript
// src/routes/[feature]/index.tsx
import { createFileRoute } from '@tanstack/react-router';
import { z } from 'zod';
import { AppErrorBoundary } from '@/shared/components/ErrorBoundary';
import { [Feature]Page } from '@/features/[feature]';

const [feature]SearchSchema = z.object({
  page: z.number().int().positive().default(1),
  pageSize: z.number().int().positive().default(20),
});

export const Route = createFileRoute('/[feature]/')({
  validateSearch: [feature]SearchSchema,
  component: () => (
    <AppErrorBoundary>
      <[Feature]Page />
    </AppErrorBoundary>
  ),
});
```

---

## Template: Component integration test

```typescript
// tests/integration/[feature]/[Feature]List.test.tsx
import { screen, waitForElementToBeRemoved } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { renderWithProviders } from '../../utils/renderWithProviders';
import { axe } from '../../setup';
import { [Feature]List } from '@/features/[feature]';

describe('[Feature]List', () => {
  it('renders items after loading', async () => {
    renderWithProviders(<[Feature]List />);

    await waitForElementToBeRemoved(() =>
      screen.queryByTestId('[feature]-list-skeleton')
    );

    expect(screen.getAllByRole('listitem').length).toBeGreaterThan(0);
  });

  it('has no accessibility violations', async () => {
    const { container } = renderWithProviders(<[Feature]List />);
    await waitForElementToBeRemoved(() =>
      screen.queryByTestId('[feature]-list-skeleton')
    );
    const results = await axe(container);
    expect(results).toHaveNoViolations();
  });
});
```

---

## Template: MSW handler

```typescript
// tests/mocks/handlers/[feature]Handlers.ts
import { http, HttpResponse } from 'msw';

export const [feature]Handlers = [
  http.get('*/v1/[feature]s', () => {
    return HttpResponse.json({
      items: [
        { id: '1', /* mock fields */ },
      ],
      totalCount: 1,
      page: 1,
      pageSize: 20,
    });
  }),
  http.post('*/v1/[feature]s', async ({ request }) => {
    const body = await request.json();
    return HttpResponse.json({ id: 'new-id', ...body }, { status: 201 });
  }),
];
```

---

## Project bootstrap checklist

When starting a new project from scratch:

1. `npm create vite@latest my-app -- --template react-ts`
2. Install all packages from chapter 14.
3. Configure `vite.config.ts` with path alias `@/`.
4. Configure `tsconfig.json` for strict mode and path aliases.
5. Set up Tailwind CSS v4 with `globals.css` design tokens.
6. Run `npx shadcn@latest init` and add base components.
7. Set up TanStack Router with file-based routing.
8. Configure TanStack Query `QueryClient` with defaults as per chapter 05.
9. Configure `oidc-client-ts` with environment variables.
10. Generate API types: `npm run generate:api`.
11. Set up MSW with base handlers.
12. Set up Vitest with `jsdom` and Testing Library.
13. Configure Playwright with Mobile Chrome as the primary project.
14. Set up ESLint with all plugins from chapter 12.
15. Set up `commitlint` + `husky` + `lint-staged`.
16. Create `.env.example` with all required variables documented.
17. Create `CODEOWNERS` file.
18. Create GitHub Actions workflow with all CI steps from chapter 12.
