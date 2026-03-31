---
document_id: FE-STD-014
title: Packages Catalog
version: 1.0.0
status: normative
applies_to:
  - developers
  - maintainers
  - mcp-server
tags:
  - packages
  - npm
  - dependencies
use_cases:
  - selecting approved npm packages
  - understanding why each dependency is included
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 14. Packages Catalog

This chapter lists the approved npm packages. Adding a package outside this list requires a documented reason in the standards decision registry.

## Core runtime

| Package | Version | Purpose |
|---------|---------|---------|
| `react` | ^19.0 | UI library |
| `react-dom` | ^19.0 | DOM renderer |
| `typescript` | ^5.5 | Type system |

## Routing

| Package | Version | Purpose |
|---------|---------|---------|
| `@tanstack/react-router` | ^1.0 | Type-safe, file-based routing |
| `@tanstack/router-devtools` | ^1.0 | Dev-only route inspector |

## Data fetching and server state

| Package | Version | Purpose |
|---------|---------|---------|
| `@tanstack/react-query` | ^5.0 | Server state management and caching |
| `@tanstack/react-query-devtools` | ^5.0 | Dev-only cache inspector |
| `openapi-fetch` | ^0.12 | Type-safe fetch client over OpenAPI schema |
| `openapi-typescript` | ^7.0 | CLI: generates TypeScript from OpenAPI spec |

## Client state

| Package | Version | Purpose |
|---------|---------|---------|
| `zustand` | ^5.0 | Minimal global client state |

## UI and styling

| Package | Version | Purpose |
|---------|---------|---------|
| `tailwindcss` | ^4.0 | Utility-first CSS framework |
| `@radix-ui/react-*` | latest | Accessible unstyled UI primitives (via shadcn/ui) |
| `lucide-react` | ^0.400 | Icon library |
| `sonner` | ^1.0 | Toast notifications |
| `class-variance-authority` | ^0.7 | Component variant management (shadcn/ui) |
| `clsx` | ^2.0 | Conditional class names |
| `tailwind-merge` | ^2.0 | Merge Tailwind classes without conflicts |
| `@tanstack/react-table` | ^8.0 | Headless data table primitives |
| `@tanstack/react-virtual` | ^3.0 | List virtualisation |

## Forms and validation

| Package | Version | Purpose |
|---------|---------|---------|
| `react-hook-form` | ^7.0 | Performant uncontrolled form management |
| `zod` | ^3.0 | Schema declaration and validation |
| `@hookform/resolvers` | ^3.0 | Bridge between React Hook Form and Zod |

## Authentication

| Package | Version | Purpose |
|---------|---------|---------|
| `oidc-client-ts` | ^3.0 | OIDC Authorization Code + PKCE flow |

## Internationalisation

| Package | Version | Purpose |
|---------|---------|---------|
| `i18next` | ^24.0 | Core i18n engine |
| `react-i18next` | ^15.0 | React bindings for i18next |
| `i18next-http-backend` | ^3.0 | Lazy-load locale files over HTTP |
| `i18next-browser-languagedetector` | ^8.0 | Detect user locale from browser |

## Observability

| Package | Version | Purpose |
|---------|---------|---------|
| `@sentry/react` | ^8.0 | Error capture and session replay |
| `@opentelemetry/sdk-trace-web` | ^1.0 | Web trace provider |
| `@opentelemetry/exporter-trace-otlp-http` | ^0.50 | OTLP HTTP trace exporter |
| `@opentelemetry/instrumentation-fetch` | ^0.50 | Auto-instrument fetch calls |
| `@opentelemetry/instrumentation-document-load` | ^0.40 | Document load spans |
| `web-vitals` | ^4.0 | Core Web Vitals measurement |

## Utilities

| Package | Version | Purpose |
|---------|---------|---------|
| `uuid` | ^10.0 | UUID generation (correlation IDs) |
| `date-fns` | ^4.0 | Date utility functions |
| `react-error-boundary` | ^4.0 | Composable error boundary components |

## Development tooling

| Package | Version | Purpose |
|---------|---------|---------|
| `vite` | ^6.0 | Build tool and dev server |
| `@vitejs/plugin-react` | ^4.0 | Vite React plugin with Fast Refresh |
| `vitest` | ^2.0 | Unit and integration test runner |
| `@testing-library/react` | ^16.0 | Component testing utilities |
| `@testing-library/user-event` | ^14.0 | Realistic user interaction simulation |
| `@testing-library/jest-dom` | ^6.0 | DOM assertion matchers |
| `jest-axe` | ^9.0 | Accessibility assertions with axe-core |
| `msw` | ^2.0 | Mock Service Worker for API mocking |
| `playwright` | ^1.45 | E2E browser testing |
| `@playwright/test` | ^1.45 | Playwright test runner |
| `axe-playwright` | ^2.0 | Accessibility audits in Playwright |
| `eslint` | ^9.0 | Linting |
| `@typescript-eslint/eslint-plugin` | ^8.0 | TypeScript ESLint rules |
| `eslint-plugin-react-hooks` | ^5.0 | React hooks lint rules |
| `eslint-plugin-jsx-a11y` | ^6.0 | Accessibility lint rules |
| `eslint-plugin-boundaries` | ^4.0 | Import boundary enforcement |
| `prettier` | ^3.0 | Code formatting |
| `prettier-plugin-tailwindcss` | ^0.6 | Tailwind class sorting |
| `commitlint` | ^19.0 | Commit message validation |
| `husky` | ^9.0 | Git hooks |
| `lint-staged` | ^15.0 | Run linters on staged files |

## Package policy

- Prefer packages with production ESM exports and TypeScript types included.
- Avoid packages that have not had a release in more than 12 months unless they are stable utilities.
- Do not introduce a framework package that hides application architecture (no meta-framework, no opinionated state containers beyond what is listed).
- Evaluate bundle size impact before adding any runtime dependency. Check with `bundlephobia.com` or `pkg-size.dev`.
- Do not add duplicate functionality: one icon library, one validation library, one date library.

## Explicitly excluded

| Package | Reason for exclusion |
|---------|---------------------|
| `axios` | Replaced by `openapi-fetch` (typed) + native `fetch` |
| `moment` | Replaced by `date-fns` (tree-shakeable, no globals) |
| `styled-components` / `@emotion/*` | Replaced by Tailwind CSS |
| `@mui/material` / `antd` | Replaced by `shadcn/ui` + Radix UI |
| `redux` / `@reduxjs/toolkit` | Replaced by Zustand + TanStack Query |
| `react-query` v3/v4 | Use TanStack Query v5 only |
| `react-router-dom` | Replaced by TanStack Router |
