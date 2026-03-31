---
document_id: FE-STD-010
title: Performance and Optimization
version: 1.0.0
status: normative
applies_to:
  - developers
  - mcp-server
tags:
  - performance
  - code-splitting
  - lazy-loading
  - web-vitals
  - bundle-size
use_cases:
  - optimising bundle size
  - implementing code splitting
  - improving LCP and INP
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 10. Performance and Optimization

## Core Web Vitals targets

| Metric | Target | Measurement |
|--------|--------|-------------|
| Largest Contentful Paint (LCP) | < 2.5 s | 75th percentile, 4G mobile |
| Interaction to Next Paint (INP) | < 200 ms | 75th percentile |
| Cumulative Layout Shift (CLS) | < 0.1 | 75th percentile |
| First Contentful Paint (FCP) | < 1.8 s | 75th percentile |
| Total Blocking Time (TBT) | < 200 ms | Lab proxy for INP |

Measure in Lighthouse CI in the CI pipeline on every release branch push.

## Bundle budget

| Asset type | Budget (gzip) |
|-----------|---------------|
| Initial JS (critical path) | 200 KB |
| Initial CSS | 50 KB |
| Per-route lazy chunk | 100 KB |
| Total page weight (first load) | 500 KB |

Use `vite-bundle-visualizer` during development and `bundlesize` in CI to enforce budgets.

## Code splitting

- Every route is lazy-loaded. TanStack Router does this automatically with file-based routing.
- Heavy libraries (chart libraries, PDF renderers, rich text editors) must be loaded in a dynamic import and never included in the initial chunk.

```typescript
// src/routes/reports/index.tsx
import { createFileRoute } from '@tanstack/react-router';
import { lazy, Suspense } from 'react';
import { Skeleton } from '@/shared/components/ui/skeleton';

const ReportPage = lazy(() => import('@/features/reports/components/ReportPage'));

export const Route = createFileRoute('/reports/')({
  component: () => (
    <Suspense fallback={<Skeleton className="h-full w-full" />}>
      <ReportPage />
    </Suspense>
  ),
});
```

## Image optimisation

- Use `<img>` with `width` and `height` attributes to prevent layout shift (CLS).
- Always set `loading="lazy"` for below-the-fold images.
- Serve images in WebP or AVIF format. Use Vite's `vite-imagetools` for build-time image transformation.
- Use `fetchpriority="high"` on the LCP image.

```tsx
<img
  src="/hero.webp"
  alt="Dashboard overview"
  width={375}
  height={200}
  fetchpriority="high"
  className="w-full rounded-lg object-cover"
/>
```

## Font loading

- Use a variable font to cover all weights in a single file.
- Declare `font-display: swap` to prevent invisible text during load.
- Preload the primary font file in the HTML `<head>`.

```html
<link
  rel="preload"
  href="/fonts/inter-variable.woff2"
  as="font"
  type="font/woff2"
  crossorigin
/>
```

## Render performance

- `React.memo` is the last resort, not the first. Profile before applying.
- Use `useMemo` only for expensive calculations (> 1 ms), not for referential equality of simple objects.
- Use `useCallback` only when the callback identity affects a child's memo boundary.
- Avoid creating new objects or arrays in JSX props — extract stable references.

```tsx
// Wrong — creates a new object on every render
<Component style={{ margin: 0 }} />

// Correct — stable reference
const noMargin = { margin: 0 };
<Component style={noMargin} />
```

## List virtualisation

For lists exceeding 100 items, use `@tanstack/react-virtual` to render only visible rows. Never render thousands of DOM nodes unconditionally.

```tsx
import { useVirtualizer } from '@tanstack/react-virtual';

const virtualizer = useVirtualizer({
  count: orders.length,
  getScrollElement: () => parentRef.current,
  estimateSize: () => 68,  // estimated row height in px
  overscan: 5,
});
```

## Debouncing and throttling

- Debounce search inputs by 300 ms before triggering a query.
- Throttle scroll event handlers and resize observers.

```typescript
import { useDeferredValue } from 'react';

// React 19 built-in — defers heavy renders without blocking input
const deferredSearch = useDeferredValue(searchQuery);
```

## Prefetching

Prefetch data for likely-next routes on hover or on route entry using TanStack Query's `queryClient.prefetchQuery`.

```typescript
// Prefetch order detail on row hover
const queryClient = useQueryClient();

function handleRowHover(orderId: string) {
  queryClient.prefetchQuery(ordersQueries.detail(orderId));
}
```

## Service Worker / offline support

- Optional: use `vite-plugin-pwa` to generate a service worker for shell caching and offline fallback.
- If enabled, cache only the app shell and static assets. Never cache authenticated API responses in the service worker.
- Provide a visible "You are offline" banner when the network is unavailable.

## Lighthouse CI

```yaml
# .github/workflows/lighthouse.yml (excerpt)
- name: Run Lighthouse CI
  uses: treosh/lighthouse-ci-action@v12
  with:
    urls: |
      http://localhost:5173/
      http://localhost:5173/orders
    budgetPath: './lighthouserc.json'
    uploadArtifacts: true
```

```json
// lighthouserc.json
{
  "ci": {
    "assert": {
      "assertions": {
        "categories:performance": ["error", { "minScore": 0.85 }],
        "categories:accessibility": ["error", { "minScore": 0.95 }],
        "first-contentful-paint": ["error", { "maxNumericValue": 2000 }],
        "largest-contentful-paint": ["error", { "maxNumericValue": 2500 }]
      }
    }
  }
}
```
