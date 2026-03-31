---
document_id: FE-STD-012
title: Governance and Repository Standards
version: 1.0.0
status: normative
applies_to:
  - developers
  - maintainers
  - mcp-server
tags:
  - governance
  - repository
  - ci
  - branching
use_cases:
  - defining repository rules
  - setting up CI pipeline
  - establishing PR expectations
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 12. Governance and Repository Standards

## Repository policy

- Use `CODEOWNERS` to require mandatory review for `src/shared/`, `src/app/`, and all documentation files.
- Enforce branch protection on `main` and `release/*` branches.
- Require passing CI checks before merge.
- Squash-merge feature branches into `main` to keep history linear.

```
# .github/CODEOWNERS
/src/shared/     @platform-team
/src/app/        @platform-team
/frontend/       @platform-team
```

## Branching strategy

| Branch pattern | Purpose |
|---------------|---------|
| `main` | Deployable at all times |
| `release/x.y` | Stabilisation and hotfix base |
| `feature/ABC-123-short-description` | Feature development |
| `fix/ABC-123-short-description` | Bug fixes |
| `chore/ABC-123-short-description` | Maintenance, deps, config |

Branch names must reference a work item ID.

## Pull request policy

- Keep PRs focused — one logical change per PR.
- PR title must follow Conventional Commits format: `feat(orders): add order detail page`.
- Include: linked issue, testing evidence (screenshot or test run), and if applicable, a rollback note.
- Require at least one approval from a `CODEOWNERS` reviewer for changes to `src/shared/` or `src/app/`.
- CI must be green before requestin review.

## Conventional Commits

All commit messages must follow the Conventional Commits 1.0 specification. Enforce via `commitlint`.

```
feat(auth): implement silent token renewal
fix(orders): correct pagination offset calculation
chore(deps): update tanstack-query to 5.45.0
refactor(shared): extract useMediaQuery hook
test(orders): add E2E test for create order flow
docs(readme): update local development instructions
```

Allowed types: `feat`, `fix`, `chore`, `refactor`, `test`, `docs`, `style`, `perf`, `ci`, `build`.

## Continuous Integration

Every push to a feature branch triggers:

1. **Type check** — `tsc --noEmit`
2. **Lint** — `eslint src --max-warnings 0`
3. **Format check** — `prettier --check .`
4. **Unit and integration tests** — `vitest run --coverage`
5. **Build** — `vite build`
6. **Bundle size check** — `bundlesize`
7. **npm audit** — blocks on high/critical severity

Every push to `main` additionally triggers:

8. **E2E tests (Mobile Chrome)** — Playwright
9. **Lighthouse CI** — performance and accessibility audit

Example GitHub Actions workflow structure:

```yaml
# .github/workflows/ci.yml
name: CI
on: [push, pull_request]
jobs:
  quality:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-node@v4
        with: { node-version: '22', cache: 'npm' }
      - run: npm ci
      - run: npm run typecheck
      - run: npm run lint
      - run: npm run format:check
      - run: npm run test:coverage
      - run: npm run build
      - run: npm run bundlesize
      - run: npm audit --audit-level=high
```

## npm scripts contract

The following scripts must exist in every project's `package.json`:

| Script | Command |
|--------|---------|
| `dev` | `vite` |
| `build` | `vite build` |
| `preview` | `vite preview` |
| `typecheck` | `tsc --noEmit` |
| `lint` | `eslint src --max-warnings 0` |
| `lint:fix` | `eslint src --fix` |
| `format` | `prettier --write .` |
| `format:check` | `prettier --check .` |
| `test` | `vitest` |
| `test:coverage` | `vitest run --coverage` |
| `test:e2e` | `playwright test` |
| `generate:api` | `openapi-typescript <schema-url> -o src/shared/api/generated/schema.ts` |

## Dependency management

- Use `npm` with a committed `package-lock.json`.
- Enable **Renovate** or **Dependabot** for automated dependency updates.
- Dependency PRs auto-merge if CI passes and the change is a patch version bump.
- Major version bumps require a manual review and an updated entry in the decision registry.
- All version changes go through CI — never `npm install` and push without running tests.

## Documentation policy

- Architecture and API integration docs (chapters 02–03) must be updated when the structure or contract changes.
- Generated API types (`src/shared/api/generated/`) are never committed with hand-edits.
- The standards decision registry must be updated when a technology choice is changed.
- Component design decisions of shared components are documented in a co-located `README.md` in `src/shared/components/`.

## ESLint configuration

```json
// .eslintrc (minimum ruleset)
{
  "extends": [
    "eslint:recommended",
    "plugin:@typescript-eslint/recommended-type-checked",
    "plugin:react-hooks/recommended",
    "plugin:jsx-a11y/recommended",
    "plugin:boundaries/recommended"
  ],
  "plugins": ["@typescript-eslint", "react-hooks", "jsx-a11y", "boundaries"],
  "rules": {
    "@typescript-eslint/no-explicit-any": "error",
    "@typescript-eslint/no-floating-promises": "error",
    "no-console": ["warn", { "allow": ["warn", "error"] }],
    "boundaries/element-types": ["error", {
      "default": "disallow",
      "rules": [
        { "from": "app", "allow": ["features", "shared", "routes"] },
        { "from": "features", "allow": ["shared"] },
        { "from": "shared", "allow": [] },
        { "from": "routes", "allow": ["features", "shared"] }
      ]
    }]
  }
}
```
