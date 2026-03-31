---
document_id: FE-STD-006
title: UI Components and Design System
version: 1.0.0
status: normative
applies_to:
  - developers
  - designers
  - mcp-server
tags:
  - ui
  - shadcn
  - tailwind
  - design-system
  - mobile-first
  - accessibility
use_cases:
  - setting up shadcn/ui
  - applying design tokens
  - building mobile-first layouts
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 06. UI Components and Design System

## Component strategy

- **shadcn/ui** is the component library. Components are copied into `src/shared/components/ui/` and owned by the team.
- Never import from `shadcn/ui` as a package — components live in the project source tree.
- Radix UI Primitives power every interactive component (dialog, dropdown, select, tooltip). Never re-implement these from scratch.
- Lucide React is the icon library.
- Tailwind CSS v4 handles all styling. No CSS Modules, no styled-components, no CSS-in-JS.

## Tailwind CSS v4 setup

Tailwind v4 uses a CSS-first configuration. Design tokens are declared in CSS custom properties.

```css
/* src/shared/styles/globals.css */
@import "tailwindcss";

@theme {
  --color-brand-50: oklch(97% 0.02 250);
  --color-brand-500: oklch(55% 0.18 250);
  --color-brand-900: oklch(25% 0.12 250);

  --color-surface: var(--color-white);
  --color-surface-muted: oklch(97% 0 0);
  --color-text-default: oklch(15% 0 0);
  --color-text-muted: oklch(45% 0 0);

  --font-sans: "Inter Variable", system-ui, sans-serif;

  --radius-sm: 0.375rem;
  --radius-md: 0.5rem;
  --radius-lg: 0.75rem;

  --shadow-sm: 0 1px 2px 0 oklch(0% 0 0 / 5%);
  --shadow-md: 0 4px 6px -1px oklch(0% 0 0 / 10%);
}

@layer base {
  * {
    @apply border-border;
  }
  body {
    @apply bg-surface text-text-default font-sans antialiased;
  }
}
```

## Dark mode

- Use the `class` strategy: `<html class="dark">`.
- Map semantic tokens to dark values using the `dark:` variant.
- Do not hard-code colours. Always use semantic design tokens.

```css
@theme {
  .dark {
    --color-surface: oklch(12% 0 0);
    --color-surface-muted: oklch(18% 0 0);
    --color-text-default: oklch(95% 0 0);
    --color-text-muted: oklch(65% 0 0);
  }
}
```

## Mobile-first responsive design

- Start every layout from the smallest viewport (320 px / 20 rem minimum).
- Apply responsive variants upward: default → `sm:` (640px) → `md:` (768px) → `lg:` (1024px) → `xl:` (1280px).
- Breakpoint semantics:
  - Default / `sm`: mobile, single-column
  - `md`: tablet, introduce two-column or sidebar patterns
  - `lg` / `xl`: desktop, full multi-column layouts

```tsx
// Mobile-first grid example
<div className="grid grid-cols-1 gap-4 md:grid-cols-2 lg:grid-cols-3">
  {items.map((item) => <ItemCard key={item.id} item={item} />)}
</div>
```

## Touch targets

- Interactive elements (buttons, links, form controls) must have a minimum touch target of **44 × 44 px** on mobile.
- Use `min-h-11 min-w-11` (44 px) as a baseline for all interactive components.

## shadcn/ui component usage

Initialize the component library once per project:

```bash
npx shadcn@latest init
```

Add components as needed:

```bash
npx shadcn@latest add button card dialog input select table
```

Components are written into `src/shared/components/ui/`. Customise them freely — they are not locked to any external version.

## Component taxonomy

| Layer | Location | Description |
|-------|----------|-------------|
| Primitives | `src/shared/components/ui/` | shadcn/ui-based atoms (Button, Input, Card) |
| Compositions | `src/shared/components/` | Multi-primitive combos (DataTable, PageHeader, EmptyState) |
| Feature components | `src/features/[name]/components/` | Domain-specific, not reusable outside feature |
| Layout components | `src/shared/components/layout/` | Shell, Sidebar, TopNav, PageContainer |

## Typography scale

```tsx
// Scale follows Tailwind's default with custom font-size tokens
// These map to text-xs (12px) through text-4xl (36px)
// Headlines: text-2xl font-bold sm:text-3xl
// Body:      text-base (16px) — default body size
// Small:     text-sm  (14px) — secondary text
// Caption:   text-xs  (12px) — metadata, timestamps
```

## Loading states

Every async-rendered surface must have a corresponding skeleton:

```tsx
// src/shared/components/Skeleton.tsx (from shadcn/ui)
// Usage:
{isLoading ? (
  <div className="space-y-3">
    <Skeleton className="h-10 w-full" />
    <Skeleton className="h-10 w-3/4" />
    <Skeleton className="h-10 w-1/2" />
  </div>
) : (
  <OrderList orders={orders} />
)}
```

## Empty states

Provide a branded empty state for every list or data surface — never render a blank page.

```tsx
function EmptyState({ title, description, action }: EmptyStateProps) {
  return (
    <div className="flex flex-col items-center justify-center gap-4 py-16 text-center">
      <InboxIcon className="h-12 w-12 text-text-muted" />
      <div>
        <p className="text-lg font-semibold">{title}</p>
        <p className="text-sm text-text-muted">{description}</p>
      </div>
      {action}
    </div>
  );
}
```

## Toast notifications

Use `sonner` (bundled with shadcn/ui) for non-blocking feedback messages:

```tsx
import { toast } from 'sonner';

// Success
toast.success('Order created successfully');

// Error from API
toast.error(error.problem.title, {
  description: error.problem.detail,
});
```

## Component rules

- Components must be pure functions — no class components.
- Do not use `React.FC<Props>` — use explicit return type annotations or let TypeScript infer.
- Props interfaces must be named `[ComponentName]Props` and defined in the same file.
- Extract sub-components only when they exceed ~80 lines or are reused.
- Never access the DOM directly with `useRef` when a CSS/Tailwind solution exists.
- All icon usage goes through Lucide React; no raw SVG inline except for brand logos.
