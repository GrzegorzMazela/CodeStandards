---
document_id: FE-STD-011
title: Accessibility and Internationalisation
version: 1.0.0
status: normative
applies_to:
  - developers
  - designers
  - mcp-server
tags:
  - accessibility
  - wcag
  - i18n
  - a11y
  - react-i18next
use_cases:
  - implementing WCAG 2.2 AA compliance
  - setting up internationalisation
  - testing keyboard navigation
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 11. Accessibility and Internationalisation

## Accessibility standard

- Target: **WCAG 2.2 Level AA** compliance for all user-facing surfaces.
- Automated checks catch ~ 30 % of issues. Manual keyboard and screen reader testing is required for critical flows.
- Accessibility is part of the definition of done — it is never a post-release retrofit.

## Semantic HTML

- Use the most specific semantic element available before reaching for ARIA.
- `<main>`, `<nav>`, `<aside>`, `<header>`, `<footer>`, `<section>`, `<article>` — use them correctly.
- Heading hierarchy must be sequential (`h1` → `h2` → `h3`). Never skip levels for visual styling.
- Use `<button>` for actions, `<a>` for navigation. Do not put `onClick` on `<div>` or `<span>`.

## ARIA rules

- Add ARIA only when semantic HTML is insufficient.
- Every interactive widget must have an accessible name via: visible text, `aria-label`, or `aria-labelledby`.
- Modal dialogs must trap focus and return focus to the trigger element on close. Radix UI Dialog handles this correctly.
- Dynamic content regions must be announced with `aria-live="polite"` or `aria-live="assertive"`.

```tsx
// Loading region — screen reader announces when data loads
<div aria-live="polite" aria-busy={isLoading}>
  {isLoading ? <Skeleton /> : <OrderList orders={orders} />}
</div>
```

## Colour and contrast

- Text contrast ratio minimum: **4.5:1** for normal text, **3:1** for large text (18 pt or 14 pt bold).
- UI component contrast (borders, icons, controls): minimum **3:1** against adjacent colour.
- Do not convey status or meaning by colour alone — pair with an icon or text label.
- Design token palette must be defined with verified contrast ratios in the design file.

## Focus management

- Visible focus indicator is required on all interactive elements. Never suppress it with `outline: none` without providing an alternative.
- Tailwind utility: use the `ring` utilities for focus styles rather than native outlines.
- After a modal closes, focus must return to the triggering element.
- After a page navigation, focus must move to the main heading or the first meaningful element.

## Keyboard navigation

- Every user action achievable by mouse must be achievable by keyboard.
- Tab order must follow the visual reading order.
- Composite widgets (data tables, carousels) must implement the ARIA keyboard interaction patterns defined in the ARIA Authoring Practices Guide.

## Automated accessibility testing

### axe-core in Vitest

```typescript
// tests/setup.ts (addition)
import { configureAxe, toHaveNoViolations } from 'jest-axe';
expect.extend(toHaveNoViolations);

const axe = configureAxe({ rules: { region: { enabled: false } } });

export { axe };
```

```typescript
// tests/integration/orders/OrderList.test.tsx (addition)
import { axe } from '../../setup';
import { renderWithProviders } from '../../utils/renderWithProviders';

it('has no accessibility violations', async () => {
  const { container } = renderWithProviders(<OrderList />);
  await waitForElementToBeRemoved(() => screen.queryByTestId('order-list-skeleton'));
  const results = await axe(container);
  expect(results).toHaveNoViolations();
});
```

### Accessibility in Playwright

```typescript
import { checkA11y, injectAxe } from 'axe-playwright';

test('orders page passes axe', async ({ page }) => {
  await page.goto('/orders');
  await injectAxe(page);
  await checkA11y(page, undefined, { detailedReport: true });
});
```

## Internationalisation with react-i18next

### Setup

```typescript
// src/shared/i18n/i18n.ts
import i18n from 'i18next';
import { initReactI18next } from 'react-i18next';
import HttpBackend from 'i18next-http-backend';
import LanguageDetector from 'i18next-browser-languagedetector';

i18n
  .use(HttpBackend)
  .use(LanguageDetector)
  .use(initReactI18next)
  .init({
    fallbackLng: 'en',
    ns: ['common', 'orders', 'auth'],
    defaultNS: 'common',
    backend: {
      loadPath: '/locales/{{lng}}/{{ns}}.json',
    },
    interpolation: { escapeValue: false }, // React already escapes
    react: { useSuspense: true },
  });

export default i18n;
```

### Locale file structure

```text
public/locales/
├── en/
│   ├── common.json
│   ├── orders.json
│   └── auth.json
└── pl/
    ├── common.json
    ├── orders.json
    └── auth.json
```

### Usage in components

```tsx
import { useTranslation } from 'react-i18next';

export function OrderList() {
  const { t } = useTranslation('orders');

  return (
    <section aria-label={t('list.label')}>
      <h1>{t('list.heading')}</h1>
      {/* Never hard-code user-visible strings */}
    </section>
  );
}
```

```json
// public/locales/en/orders.json
{
  "list": {
    "heading": "Orders",
    "label": "Orders list",
    "empty": "No orders found",
    "createButton": "Create Order"
  }
}
```

### Rules

- Every user-visible string must go through `t()`. No raw string literals in JSX.
- Namespace files are lazy-loaded per route — do not import all namespaces globally.
- Pluralisation uses i18next's built-in ICU plural rules — never string concatenation.
- Dates and numbers are formatted with the browser-native `Intl.DateTimeFormat` and `Intl.NumberFormat` APIs, seeded with the active locale.

```typescript
// src/shared/lib/format.ts
export function formatDate(date: Date, locale: string): string {
  return new Intl.DateTimeFormat(locale, { dateStyle: 'medium' }).format(date);
}

export function formatCurrency(amount: number, currency: string, locale: string): string {
  return new Intl.NumberFormat(locale, { style: 'currency', currency }).format(amount);
}
```

## Reduced motion

Respect `prefers-reduced-motion` for all animations and transitions.

```css
@media (prefers-reduced-motion: reduce) {
  *, *::before, *::after {
    animation-duration: 0.01ms !important;
    transition-duration: 0.01ms !important;
  }
}
```

In Tailwind: use the `motion-reduce:` variant to conditionally disable transitions.
