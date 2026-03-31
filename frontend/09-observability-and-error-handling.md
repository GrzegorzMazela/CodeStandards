---
document_id: FE-STD-009
title: Observability and Error Handling
version: 1.0.0
status: normative
applies_to:
  - developers
  - sre
  - mcp-server
tags:
  - observability
  - opentelemetry
  - sentry
  - error-boundaries
  - logging
use_cases:
  - configuring frontend tracing
  - capturing uncaught errors
  - building error boundaries
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 09. Observability and Error Handling

## Observability baseline

- Use **OpenTelemetry JS** for distributed traces — correlate frontend activity with backend spans.
- Use **Sentry** for error capture, session replay, and performance monitoring.
- Never expose raw stack traces, internal identifiers, or personal data in error UIs.
- All unhandled errors must be caught, logged, and surfaced with a user-friendly message.

## OpenTelemetry setup

```typescript
// src/app/telemetry.ts
import { WebTracerProvider } from '@opentelemetry/sdk-trace-web';
import { BatchSpanProcessor } from '@opentelemetry/sdk-trace-base';
import { OTLPTraceExporter } from '@opentelemetry/exporter-trace-otlp-http';
import { ZoneContextManager } from '@opentelemetry/context-zone';
import { registerInstrumentations } from '@opentelemetry/instrumentation';
import { FetchInstrumentation } from '@opentelemetry/instrumentation-fetch';
import { DocumentLoadInstrumentation } from '@opentelemetry/instrumentation-document-load';
import { Resource } from '@opentelemetry/resources';
import { ATTR_SERVICE_NAME, ATTR_SERVICE_VERSION } from '@opentelemetry/semantic-conventions';

export function initTelemetry() {
  const exporter = new OTLPTraceExporter({
    url: import.meta.env.VITE_OTEL_EXPORTER_OTLP_ENDPOINT,
  });

  const provider = new WebTracerProvider({
    resource: new Resource({
      [ATTR_SERVICE_NAME]: import.meta.env.VITE_APP_NAME,
      [ATTR_SERVICE_VERSION]: import.meta.env.VITE_APP_VERSION,
    }),
    spanProcessors: [new BatchSpanProcessor(exporter)],
  });

  provider.register({
    contextManager: new ZoneContextManager(),
  });

  registerInstrumentations({
    instrumentations: [
      new FetchInstrumentation({
        // Propagate W3C trace context headers to the backend
        propagateTraceHeaderCorsUrls: [
          new RegExp(import.meta.env.VITE_API_BASE_URL),
        ],
      }),
      new DocumentLoadInstrumentation(),
    ],
  });
}
```

Call `initTelemetry()` before `ReactDOM.createRoot(...)` in `main.tsx`.

## Sentry setup

```typescript
// src/app/monitoring.ts
import * as Sentry from '@sentry/react';

export function initMonitoring() {
  if (!import.meta.env.VITE_SENTRY_DSN) return;

  Sentry.init({
    dsn: import.meta.env.VITE_SENTRY_DSN,
    environment: import.meta.env.MODE,
    release: import.meta.env.VITE_APP_VERSION,
    integrations: [
      Sentry.browserTracingIntegration(),
      Sentry.replayIntegration({
        maskAllText: true,       // PII protection
        blockAllMedia: true,
      }),
    ],
    tracesSampleRate: import.meta.env.PROD ? 0.1 : 1.0,
    replaysSessionSampleRate: 0.05,
    replaysOnErrorSampleRate: 1.0,
    beforeSend(event) {
      // Strip any Authorization headers from breadcrumbs
      event.breadcrumbs?.values?.forEach((breadcrumb) => {
        if (breadcrumb.data?.['Authorization']) {
          breadcrumb.data['Authorization'] = '[Filtered]';
        }
      });
      return event;
    },
  });
}
```

## Error boundaries

Every route segment and async data surface must be wrapped in an error boundary. Use `react-error-boundary` for composable boundary components.

```tsx
// src/shared/components/ErrorBoundary.tsx
import { ErrorBoundary as ReactErrorBoundary } from 'react-error-boundary';
import * as Sentry from '@sentry/react';

interface ErrorFallbackProps {
  error: Error;
  resetErrorBoundary: () => void;
}

function ErrorFallback({ error, resetErrorBoundary }: ErrorFallbackProps) {
  return (
    <div
      role="alert"
      className="flex flex-col items-center justify-center gap-4 p-8 text-center"
    >
      <h2 className="text-xl font-semibold">Something went wrong</h2>
      <p className="max-w-md text-sm text-text-muted">
        We have been notified and are looking into the issue.
      </p>
      <button
        onClick={resetErrorBoundary}
        className="rounded-md bg-brand-500 px-4 py-2 text-sm text-white"
      >
        Try again
      </button>
    </div>
  );
}

export function AppErrorBoundary({ children }: { children: React.ReactNode }) {
  return (
    <ReactErrorBoundary
      FallbackComponent={ErrorFallback}
      onError={(error, info) => {
        Sentry.captureException(error, { extra: { componentStack: info.componentStack } });
      }}
    >
      {children}
    </ReactErrorBoundary>
  );
}
```

## TanStack Query error handling

Use `useQueryErrorResetBoundary` to integrate query errors with error boundaries:

```tsx
// src/app/router.tsx
import { useQueryErrorResetBoundary } from '@tanstack/react-query';
import { AppErrorBoundary } from '@/shared/components/ErrorBoundary';

export function RootLayout({ children }: { children: React.ReactNode }) {
  const { reset } = useQueryErrorResetBoundary();
  return (
    <AppErrorBoundary onReset={reset}>
      {children}
    </AppErrorBoundary>
  );
}
```

## Structured console logging

In development, log structured objects. In production, suppress `console.log` and `console.debug`. Only `console.error` and Sentry captures are active in production.

```typescript
// src/shared/lib/logger.ts
const isDev = import.meta.env.DEV;

export const logger = {
  info: (...args: unknown[]) => isDev && console.info(...args),
  debug: (...args: unknown[]) => isDev && console.debug(...args),
  warn: (...args: unknown[]) => console.warn(...args),
  error: (message: string, context?: Record<string, unknown>) => {
    console.error(message, context);
    Sentry.captureMessage(message, { level: 'error', extra: context });
  },
};
```

## What to log and what to avoid

| Log | Avoid |
|-----|-------|
| Operation name and result (success/failure) | Access tokens, refresh tokens, session IDs |
| Business identifiers (orderId, userId) | Full request/response bodies from auth endpoints |
| Error type, status code, traceId | PII: email addresses, phone numbers, personal data |
| Navigation events | Internal infrastructure details |

## Correlation with backend

- The `X-Correlation-Id` header set by the API client (chapter 03) is also attached as a Sentry tag.
- The W3C `traceparent` header propagated by OpenTelemetry allows backend traces to be joined with the frontend span in Grafana or Jaeger.

```typescript
Sentry.setTag('correlationId', sessionCorrelationId);
```

## Performance monitoring

Web Vitals are the primary performance signal. Report them to the analytics endpoint or Sentry:

```typescript
// src/app/main.tsx
import { onCLS, onINP, onLCP, onFCP, onTTFB } from 'web-vitals';
import * as Sentry from '@sentry/react';

function reportVital({ name, value, rating }: Metric) {
  Sentry.captureMessage('web-vital', {
    level: 'info',
    extra: { name, value: Math.round(value), rating },
  });
}

onCLS(reportVital);
onINP(reportVital);
onLCP(reportVital);
onFCP(reportVital);
onTTFB(reportVital);
```
