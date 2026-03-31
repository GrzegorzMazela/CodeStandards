---
document_id: FE-REG-001
title: Standards Decision Registry
version: 1.0.0
status: informative
applies_to:
  - developers
  - maintainers
  - mcp-server
tags:
  - decisions
  - governance
use_cases:
  - checking current technology decisions
  - understanding rationale for choices
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# Standards Decision Registry

## Implemented decisions

### Build tool — Vite over Webpack / CRA
Vite 6 uses native ESM and esbuild for transform. Dev server startup is instant and HMR is sub-100 ms for most changes. Create React App is unmaintained.

### Routing — TanStack Router over React Router
TanStack Router v1 provides fully type-safe route params, search params, and loaders. React Router v6 provides partial type safety only with additional configuration. The file-based routing convention matches the project structure standard.

### Server state — TanStack Query over SWR or React Query v4
TanStack Query v5 unifies `useQuery`, `useSuspenseQuery`, and `useInfiniteQuery` under a single consistent API. `queryOptions` factory pattern centralises cache keys. SWR is excluded because it lacks the mutation and optimistic update ergonomics required.

### Client state — Zustand over Redux / Jotai
Zustand v5 requires zero boilerplate, ships as ~1 KB, and follows a familiar imperative API. Redux is excluded because the boilerplate-to-value ratio is poor for the complexity of SPAs that are primarily driven by server state. Jotai is excluded to avoid introducing two atom-based patterns alongside Zustand.

### UI framework — shadcn/ui + Tailwind CSS v4 over MUI / Ant Design
shadcn/ui components are owned by the project after initialisation — there is no breaking upgrade risk from a third-party library release. Tailwind CSS v4's CSS-native design tokens eliminate the need for a JavaScript theme file. MUI and Ant Design are excluded because they couple visual design and component behaviour to a library release cycle.

### HTTP client — openapi-fetch over Axios / ky
`openapi-fetch` wraps native `fetch` with full TypeScript inference derived from the OpenAPI schema. This eliminates hand-written type definitions and mismatches between the frontend and backend. Axios is excluded because it adds weight without type inference benefits.

### API type generation — openapi-typescript (CLI)
`openapi-typescript` generates a static type file from the backend OpenAPI spec. No runtime dependency is introduced. Types are regenerated on every schema change, treating the backend spec as the single source of truth.

### Token storage — in-memory for access tokens, sessionStorage for refresh tokens (default profile)
localStorage access tokens are forbidden due to XSS risk. In-memory storage is lost on tab close but `oidc-client-ts` handles silent renewal. The BFF pattern with HttpOnly cookies is recommended for high-security domains but requires a server-side proxy.

### Forms — React Hook Form + Zod over Formik / native forms
React Hook Form uses uncontrolled inputs for performance. Zod provides type-safe schema inference so form values are typed end-to-end. Formik is excluded because it performs more re-renders per keystroke.

### Testing — Vitest + Testing Library + Playwright
Vitest runs in the Vite pipeline, sharing the same transforms — no separate Jest config. Testing Library enforces behaviour-first testing. Playwright's `devices` API provides first-class mobile emulation, supporting the mobile-first mandate.

### API mocking — MSW over module mocks
MSW intercepts requests at the network level (Service Worker in the browser, `msw/node` in tests). This makes tests resilient to internal refactors of the API client. Module-level mocks are excluded because they test the mock, not the integration.

### Accessibility standard — WCAG 2.2 AA
WCAG 2.2 AA is the widely adopted baseline for commercial applications and the threshold for legal compliance in most jurisdictions. Radix UI Primitives provide the ARIA implementation baseline.

### Observability — OpenTelemetry JS + Sentry
OpenTelemetry propagates W3C `traceparent` headers so frontend traces can be joined with backend spans in Grafana/Jaeger. Sentry captures unhandled errors and provides session replay. These two concerns are complementary.

---

## Pending decisions

- Final position on BFF pattern as default vs opt-in for regulated domains.
- Whether to adopt React Compiler (React 19 feature) for automatic memoisation once it reaches stable status.
- Storybook adoption: evaluate whether component documentation cost justifies inclusion in every project.
- GraphQL via TanStack Query (persisted queries) when backend exposes a GraphQL endpoint.
