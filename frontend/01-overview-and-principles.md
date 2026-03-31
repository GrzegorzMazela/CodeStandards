---
document_id: FE-STD-001
title: Overview and Principles
version: 1.0.0
status: normative
applies_to:
  - developers
  - architects
  - mcp-server
tags:
  - principles
  - baseline
  - architecture
use_cases:
  - starting a new frontend application
  - defining default engineering constraints
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 01. Overview and Principles

## Engineering baseline

- React 19 and TypeScript 5.x are the default stack.
- Vite is the default build tool — no Create React App, no Webpack unless required by a legacy host.
- TypeScript must run in strict mode (`"strict": true`). No `any` casts except at explicit integration boundaries.
- All code must pass ESLint with the `@typescript-eslint/recommended-type-checked` ruleset and Prettier formatting before merge.
- Node.js LTS (22.x or higher) is the required runtime for tooling.

## Recommended UI framework

**shadcn/ui with Tailwind CSS v4** is the approved UI component strategy.

- `shadcn/ui` provides unstyled, accessible, copy-into-project Radix UI primitives with Tailwind utility classes.
- Components are owned by the project, not by a third-party library version. This eliminates breaking upgrade risk.
- Tailwind CSS v4 provides mobile-first utility classes with CSS-native custom properties.
- Radix UI Primitives power all interactive components (dialogs, dropdowns, tooltips) for baseline accessibility.

Rationale over alternatives:
- MUI and Ant Design impose visual and API complexity that couples the product to the library's release cycle.
- shadcn/ui components are copied, not imported — the team owns them fully.

## Architectural principles

- Separate server state (remote data) from client state (UI-local data).
- Treat API contracts as a typed, versioned boundary — never cast raw fetch responses to domain types.
- Mobile-first means layout and interaction are designed for narrow viewports first and enhanced upward.
- Accessibility (WCAG 2.2 AA) is not optional; it is part of the definition of done.
- Assume every component will eventually need internationalisation; use string keys from day one.

## Non-functional defaults

- Largest Contentful Paint (LCP): under 2.5 s on a 4G mobile connection.
- First Input Delay / Interaction to Next Paint (INP): under 200 ms.
- Cumulative Layout Shift (CLS): under 0.1.
- Bundle initial load (gzip): under 200 KB for JS, under 50 KB for CSS.
- Lighthouse accessibility score: 95 or above.

## Minimum application shape

- One composition root (`src/app/`) that wires providers and routing.
- Feature modules under `src/features/` — each feature is independently navigable and testable.
- Shared primitives under `src/shared/` with no feature-to-feature imports.
- Generated API types under `src/shared/api/` — never edited by hand.

## Technology choices summary

| Concern | Choice | Rationale |
|---------|--------|-----------|
| Build tool | Vite 6 | Fast HMR, tree-shaking, native ESM |
| Routing | TanStack Router v1 | File-based, fully type-safe routes |
| Server state | TanStack Query v5 | Battle-tested, stale-while-revalidate |
| Client state | Zustand v5 | Minimal, no boilerplate |
| UI primitives | shadcn/ui + Radix UI | Accessible, owned by the project |
| Styling | Tailwind CSS v4 | Mobile-first, design tokens in CSS |
| Forms | React Hook Form v7 + Zod v3 | Uncontrolled perf + type-safe schemas |
| HTTP client | ky v1 | Tiny, Promise-based fetch wrapper |
| Testing | Vitest + Testing Library + Playwright | Fast unit/integration + real E2E |
| Observability | OpenTelemetry JS + Sentry | Traces + error capture |
| i18n | react-i18next v15 | Mature, lazy-loaded namespaces |

## MCP ingestion guidance

- Each heading in this document is a valid retrieval anchor.
- Metadata in frontmatter is part of the contract for indexing.
- The technology choice table is normative — treat each row as a decision record.
- Example code is normative only when the surrounding text states it is required.
