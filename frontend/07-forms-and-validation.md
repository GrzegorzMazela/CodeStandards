---
document_id: FE-STD-007
title: Forms and Validation
version: 1.0.0
status: normative
applies_to:
  - developers
  - mcp-server
tags:
  - forms
  - validation
  - react-hook-form
  - zod
use_cases:
  - building type-safe forms
  - validating user input client-side
  - surfacing API validation errors in form fields
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 07. Forms and Validation

## Approach

- **React Hook Form v7** manages form state. It keeps inputs uncontrolled for performance and provides a clean API for field registration, error surfacing, and submission.
- **Zod v3** defines validation schemas. Schemas are co-located with forms under the `schemas/` folder inside the feature.
- `@hookform/resolvers/zod` bridges the two libraries.
- Never write ad-hoc inline validation — all rules live in the Zod schema.

## Schema definition

```typescript
// src/features/orders/schemas/createOrderSchema.ts
import { z } from 'zod';

export const createOrderSchema = z.object({
  customerId: z.string().uuid('Must be a valid customer ID'),
  items: z
    .array(
      z.object({
        productId: z.string().uuid(),
        quantity: z.number().int().min(1, 'Quantity must be at least 1'),
      })
    )
    .min(1, 'At least one item is required'),
  note: z.string().max(500).optional(),
});

export type CreateOrderFormValues = z.infer<typeof createOrderSchema>;
```

## Form component

```tsx
// src/features/orders/components/CreateOrderForm.tsx
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { Button } from '@/shared/components/ui/button';
import { Input } from '@/shared/components/ui/input';
import {
  Form,
  FormField,
  FormItem,
  FormLabel,
  FormControl,
  FormMessage,
} from '@/shared/components/ui/form';
import { createOrderSchema, type CreateOrderFormValues } from '../schemas/createOrderSchema';
import { useCreateOrderMutation } from '../queries/ordersQueries';

export function CreateOrderForm() {
  const mutation = useCreateOrderMutation();

  const form = useForm<CreateOrderFormValues>({
    resolver: zodResolver(createOrderSchema),
    defaultValues: {
      customerId: '',
      items: [],
      note: '',
    },
  });

  const onSubmit = form.handleSubmit(async (values) => {
    try {
      await mutation.mutateAsync(values);
      form.reset();
    } catch (error) {
      if (isValidationError(error)) {
        // Map backend field errors to form fields
        Object.entries(error.problem.errors ?? {}).forEach(([field, messages]) => {
          form.setError(field as keyof CreateOrderFormValues, {
            type: 'server',
            message: messages[0],
          });
        });
      } else {
        form.setError('root', { message: 'An unexpected error occurred' });
      }
    }
  });

  return (
    <Form {...form}>
      <form onSubmit={onSubmit} className="space-y-4" noValidate>
        <FormField
          control={form.control}
          name="customerId"
          render={({ field }) => (
            <FormItem>
              <FormLabel>Customer ID</FormLabel>
              <FormControl>
                <Input placeholder="xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx" {...field} />
              </FormControl>
              <FormMessage />
            </FormItem>
          )}
        />

        {form.formState.errors.root && (
          <p className="text-sm text-destructive">
            {form.formState.errors.root.message}
          </p>
        )}

        <Button
          type="submit"
          className="w-full"
          disabled={mutation.isPending}
        >
          {mutation.isPending ? 'Creating…' : 'Create Order'}
        </Button>
      </form>
    </Form>
  );
}
```

## API validation error surfacing

Backend returns `ProblemDetails` with an `errors` map. ASP.NET Core with FluentValidation returns `400 Bad Request`; semantic validation may use `422 Unprocessable Entity`. The `isValidationError` helper (see chapter 03) handles both status codes. Map field keys from the backend naming convention (PascalCase) to the form field path (camelCase).

```typescript
// src/shared/api/errors.ts
export function mapServerErrors<T extends Record<string, unknown>>(
  problem: ProblemDetails,
  setError: (field: keyof T, error: { message: string }) => void
) {
  Object.entries(problem.errors ?? {}).forEach(([rawKey, messages]) => {
    // PascalCase → camelCase
    const field = rawKey.charAt(0).toLowerCase() + rawKey.slice(1);
    setError(field as keyof T, { message: messages[0] });
  });
}
```

## Multi-step forms

For wizard-style forms split across multiple steps:

- Keep the entire form state in a single `useForm` instance at the top-level step container.
- Each step renders only its subset of fields.
- Validate only the current step's fields between steps using `form.trigger(['field1', 'field2'])`.
- Submit the full payload on the last step only.

## Form accessibility rules

- Every input must have an associated `<FormLabel>` — never label-by-placeholder alone.
- Error messages must be linked to their input via `aria-describedby` (shadcn/ui `FormMessage` handles this automatically).
- Required fields must be marked `aria-required="true"` or use a visible asterisk with a legend.
- Disable the submit button while the mutation is in flight; show a spinner or text indicating progress.
- Use `noValidate` on `<form>` to suppress browser-native validation UI and rely on the Zod-powered messages.

## Dynamic field arrays

Use `useFieldArray` for repeating sections:

```typescript
const { fields, append, remove } = useFieldArray({
  control: form.control,
  name: 'items',
});
```

Always provide a `key` from `fields[i].id` — never use array index as key.

## Schema sharing with backend

When the backend exposes Zod schemas (e.g., via a tRPC contract or a published `@company/contracts` package), import and reuse them directly. Do not duplicate validation rules across the stack.
