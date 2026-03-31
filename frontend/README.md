---
document_id: FE-STD-INDEX-000
title: Frontend Engineering Standards
version: 1.0.0
status: normative
applies_to:
  - developers
  - architects
  - mcp-server
tags:
  - standards
  - index
  - react
  - typescript
  - mobile-first
use_cases:
  - navigating the documentation set
  - selecting approved implementation patterns
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# Frontend Engineering Standards

This folder defines the normative baseline for building React-based frontend applications that communicate with backend services defined in `/backend`.

## Design goals

- Mobile-first, responsive, and accessible by default.
- TypeScript strict mode everywhere — no escape hatches.
- Feature-driven folder structure that scales without ceremony.
- Server state owned by TanStack Query; client state owned by Zustand.
- Contract-first API integration — typed against backend OpenAPI or tRPC contracts.
- Observability and error visibility built in from day one.

## Scope

This set covers:

- project structure and feature architecture
- API client setup, generated types, and error handling
- authentication and token management (OAuth 2.0 / OIDC)
- server state management with TanStack Query
- client state management with Zustand
- UI component system with shadcn/ui and Tailwind CSS v4
- forms and validation with React Hook Form and Zod
- testing strategy (unit, integration, E2E)
- observability, error boundaries, and logging
- performance, code splitting, and Web Vitals
- accessibility (WCAG 2.2 AA) and internationalisation
- governance, repository standards, and branching policy
- definition of done

## Documentation Map

1. [01-overview-and-principles.md](01-overview-and-principles.md)
2. [02-architecture-and-project-structure.md](02-architecture-and-project-structure.md)
3. [03-api-client-and-contracts.md](03-api-client-and-contracts.md)
4. [04-security-and-authentication.md](04-security-and-authentication.md)
5. [05-state-management-and-data-fetching.md](05-state-management-and-data-fetching.md)
6. [06-ui-components-and-design-system.md](06-ui-components-and-design-system.md)
7. [07-forms-and-validation.md](07-forms-and-validation.md)
8. [08-testing-strategy.md](08-testing-strategy.md)
9. [09-observability-and-error-handling.md](09-observability-and-error-handling.md)
10. [10-performance-and-optimization.md](10-performance-and-optimization.md)
11. [11-accessibility-and-i18n.md](11-accessibility-and-i18n.md)
12. [12-governance-and-repository-standards.md](12-governance-and-repository-standards.md)
13. [13-definition-of-done.md](13-definition-of-done.md)
14. [14-packages-catalog.md](14-packages-catalog.md)
15. [15-code-generation-templates.md](15-code-generation-templates.md)
16. [16-local-development.md](16-local-development.md)
17. [standards-decision-registry.md](standards-decision-registry.md)
18. [source-mapping.md](source-mapping.md)
19. [00-quick-reference.md](00-quick-reference.md)

## Normative precedence

- Chapters 01–16 are normative.
- The standards decision registry and quick reference are informative.

## MCP ingestion guidance

- Treat each markdown file in this folder as a retrievable resource.
- Treat frontmatter as resource metadata: `document_id`, `tags`, and `use_cases` are retrieval anchors.
- Use first-level headings as chapter identifiers and second-level headings as section identifiers.
- Preserve code blocks — they are part of the normative retrieval corpus.
- Cross-reference with the `/backend` folder: both sets share the same `owners`, `last_reviewed`, and versioning discipline.
- See [source-mapping.md](source-mapping.md) for the mapping between document IDs and source file paths.
