---
document_id: FE-STD-013
title: Definition of Done
version: 1.0.0
status: normative
applies_to:
  - developers
  - teams
  - mcp-server
tags:
  - done
  - checklist
  - release-readiness
use_cases:
  - validating a feature is ready for merge
  - validating a release is ready to deploy
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 13. Definition of Done

## Feature-level checklist

A feature branch is done only when all of the following are true:

### Correctness
- [ ] Functional requirements are implemented and match the acceptance criteria.
- [ ] All user-input is validated client-side with a Zod schema.
- [ ] API errors (4xx and 5xx) are caught and surfaced to the user with a friendly message.
- [ ] Loading states are handled — every async surface shows a skeleton or spinner.
- [ ] Empty states are handled — no blank pages or empty containers.

### Quality
- [ ] TypeScript strict mode passes with zero errors (`tsc --noEmit`).
- [ ] ESLint passes with zero warnings (`eslint src --max-warnings 0`).
- [ ] Unit or integration tests cover the critical happy path.
- [ ] All existing tests pass in CI.

### Security
- [ ] No `dangerouslySetInnerHTML` without explicit `DOMPurify` sanitisation.
- [ ] No tokens, passwords, or PII logged to the console or sent to third-party services.
- [ ] No external URLs opened without `rel="noopener noreferrer"`.
- [ ] `npm audit` shows no high or critical severity vulnerabilities.

### Accessibility
- [ ] All interactive elements have visible focus styles.
- [ ] All images have meaningful `alt` text (or `alt=""` if decorative).
- [ ] All form fields have associated labels.
- [ ] Screen reader announcement is correct for dynamic content regions.
- [ ] Automated axe-core check passes in the component integration test.
- [ ] Feature has been tested with keyboard navigation (Tab, Enter, Escape, arrow keys).

### Internationalisation
- [ ] Every user-visible string goes through `t()` — no raw string literals in JSX.
- [ ] Dates and numbers are formatted with `Intl` APIs.

### Performance
- [ ] No unnecessary re-renders introduced (checked with React DevTools Profiler).
- [ ] Lazy loading is applied to new routes and heavy dependencies.
- [ ] New images include `width`, `height`, and `loading="lazy"` attributes.

### Observability
- [ ] Errors propagate to an error boundary and are reported to Sentry.
- [ ] The feature does not introduce new `console.error` calls that bypass the logger.

### Documentation
- [ ] If the feature changes a shared component API, the component `README.md` is updated.
- [ ] If the feature changes the API integration, `03-api-client-and-contracts.md` is updated.
- [ ] If the feature introduces a new technology decision, the decision registry is updated.

---

## Release-level checklist

A release is ready to deploy when all of the following are true:

- [ ] All feature-level DoD items are satisfied for included features.
- [ ] E2E tests on Mobile Chrome pass in CI.
- [ ] Lighthouse CI performance score ≥ 85 and accessibility score ≥ 95.
- [ ] Bundle size is within budget (initial JS < 200 KB gzip).
- [ ] Environment variables for the target environment are confirmed and tested.
- [ ] Rollback procedure is documented: previous release tag is known, CDN purge procedure is ready.
- [ ] Sentry release is created and source maps are uploaded.
- [ ] Stakeholder sign-off is obtained if the release changes a user-facing contract.
