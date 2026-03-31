---
document_id: FE-STD-008
title: Testing Strategy
version: 1.0.0
status: normative
applies_to:
  - developers
  - mcp-server
tags:
  - testing
  - vitest
  - testing-library
  - playwright
  - msw
use_cases:
  - writing unit tests
  - writing component integration tests
  - writing E2E tests
  - mocking API calls
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 08. Testing Strategy

## Testing pyramid

| Level | Tool | What is tested | Target coverage |
|-------|------|----------------|-----------------|
| Unit | Vitest | Pure functions, hooks, Zod schemas, utilities | 80 %+ of `shared/lib` and schema files |
| Component integration | Vitest + Testing Library | Components with mocked API (MSW) | Critical user workflows in each feature |
| E2E | Playwright | Full user journeys in a real browser | Happy paths and critical error paths |

## Philosophy

- Test behaviour, not implementation. Assert what the user sees, not internal state.
- Do not test that React renders correctly — test that your component does the right thing.
- Prefer `@testing-library/user-event` over `fireEvent` — it simulates real user interactions.
- Mock at the HTTP boundary with **Mock Service Worker (MSW)** — never mock `fetch`, `axios`, or the API client module.

## Vitest setup

```typescript
// vite.config.ts (test section)
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  test: {
    environment: 'jsdom',
    globals: true,
    setupFiles: ['./tests/setup.ts'],
    coverage: {
      provider: 'v8',
      reporter: ['text', 'lcov'],
      thresholds: { lines: 70, functions: 70, branches: 65 },
    },
  },
});
```

```typescript
// tests/setup.ts
import '@testing-library/jest-dom';
import { server } from './mocks/server';

beforeAll(() => server.listen({ onUnhandledRequest: 'error' }));
afterEach(() => server.resetHandlers());
afterAll(() => server.close());
```

## MSW — API mocking

Define handlers that match the backend's real endpoints. This makes tests resilient against API shape changes.

```typescript
// tests/mocks/handlers/ordersHandlers.ts
import { http, HttpResponse } from 'msw';

export const ordersHandlers = [
  http.get('/v1/orders', () => {
    return HttpResponse.json({
      items: [
        { id: '1', status: 'pending', customerId: 'cust-1' },
        { id: '2', status: 'confirmed', customerId: 'cust-2' },
      ],
      totalCount: 2,
      page: 1,
      pageSize: 20,
    });
  }),
  http.post('/v1/orders', async ({ request }) => {
    const body = await request.json();
    return HttpResponse.json({ id: 'new-order-id', ...body }, { status: 201 });
  }),
];

// tests/mocks/server.ts
import { setupServer } from 'msw/node';
import { ordersHandlers } from './handlers/ordersHandlers';

export const server = setupServer(...ordersHandlers);
```

## Custom render helper

Wrap `render` with all required providers so every test starts in a consistent environment.

```typescript
// tests/utils/renderWithProviders.tsx
import { render, type RenderOptions } from '@testing-library/react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { createMemoryHistory, RouterProvider, createRouter } from '@tanstack/react-router';

function createTestQueryClient() {
  return new QueryClient({
    defaultOptions: {
      queries: { retry: false, gcTime: 0 },
      mutations: { retry: false },
    },
  });
}

export function renderWithProviders(ui: React.ReactElement, options?: RenderOptions) {
  const queryClient = createTestQueryClient();
  function Wrapper({ children }: { children: React.ReactNode }) {
    return (
      <QueryClientProvider client={queryClient}>
        {children}
      </QueryClientProvider>
    );
  }
  return render(ui, { wrapper: Wrapper, ...options });
}
```

## Component integration test example

```typescript
// tests/integration/orders/OrderList.test.tsx
import { screen, waitForElementToBeRemoved } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { renderWithProviders } from '../../utils/renderWithProviders';
import { OrderList } from '@/features/orders';

describe('OrderList', () => {
  it('renders the list of orders after loading', async () => {
    renderWithProviders(<OrderList />);

    // Loading skeleton is visible
    expect(screen.getByTestId('order-list-skeleton')).toBeInTheDocument();

    // Wait for data
    await waitForElementToBeRemoved(() => screen.queryByTestId('order-list-skeleton'));

    expect(screen.getAllByRole('listitem')).toHaveLength(2);
  });

  it('opens the create order dialog on button click', async () => {
    const user = userEvent.setup();
    renderWithProviders(<OrderList />);

    await waitForElementToBeRemoved(() => screen.queryByTestId('order-list-skeleton'));

    await user.click(screen.getByRole('button', { name: /create order/i }));

    expect(screen.getByRole('dialog', { name: /create order/i })).toBeInTheDocument();
  });
});
```

## Unit test example

```typescript
// tests/unit/orders/createOrderSchema.test.ts
import { createOrderSchema } from '@/features/orders';

describe('createOrderSchema', () => {
  it('rejects empty items array', () => {
    const result = createOrderSchema.safeParse({ customerId: 'valid-uuid', items: [] });
    expect(result.success).toBe(false);
    expect(result.error?.issues[0].message).toBe('At least one item is required');
  });
});
```

## Playwright E2E setup

```typescript
// playwright.config.ts
import { defineConfig, devices } from '@playwright/test';

export default defineConfig({
  testDir: './tests/e2e',
  use: {
    baseURL: 'http://localhost:5173',
    trace: 'on-first-retry',
    screenshot: 'only-on-failure',
  },
  projects: [
    { name: 'Mobile Chrome', use: { ...devices['Pixel 7'] } },    // Mobile first
    { name: 'Desktop Chrome', use: { ...devices['Desktop Chrome'] } },
    { name: 'Mobile Safari', use: { ...devices['iPhone 15'] } },
  ],
  webServer: {
    command: 'npm run dev',
    port: 5173,
    reuseExistingServer: !process.env.CI,
  },
});
```

## Playwright E2E test example

```typescript
// tests/e2e/orders/create-order.spec.ts
import { test, expect } from '@playwright/test';

test.describe('Create order flow', () => {
  test.beforeEach(async ({ page }) => {
    // Assume the app has a test-mode auth bypass
    await page.goto('/');
    await page.getByRole('link', { name: 'Orders' }).click();
  });

  test('creates an order and shows success toast', async ({ page }) => {
    await page.getByRole('button', { name: 'Create Order' }).click();
    await expect(page.getByRole('dialog')).toBeVisible();

    await page.getByLabel('Customer ID').fill('f47ac10b-58cc-4372-a567-0e02b2c3d479');
    await page.getByRole('button', { name: 'Add Item' }).click();
    await page.getByLabel('Quantity').fill('2');

    await page.getByRole('button', { name: 'Submit' }).click();

    await expect(page.getByText('Order created successfully')).toBeVisible();
  });
});
```

## Testing rules

- CI must run unit and integration tests on every pull request.
- E2E tests targeting `Mobile Chrome` (Pixel 7) must be included in the CI pipeline — at minimum on the main branch.
- Every new feature must ship with at least one happy-path component integration test.
- A failing test is never disabled with `test.skip` without a linked issue in the commit message.
- Snapshot tests are forbidden — they add noise and provide little signal.
