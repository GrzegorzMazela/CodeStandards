---
document_id: FE-STD-004
title: Security and Authentication
version: 1.0.0
status: normative
applies_to:
  - developers
  - mcp-server
tags:
  - security
  - authentication
  - oidc
  - oauth2
  - tokens
use_cases:
  - implementing OIDC login in a React SPA
  - managing tokens securely
  - protecting routes
owners:
  - Platform Team
last_reviewed: 2026-03-31
machine_consumable: true
---

# 04. Security and Authentication

## Identity model

- Use OAuth 2.0 Authorization Code flow **with PKCE** for all SPA authentication. Never use Implicit flow.
- The identity provider (IdP) is not mandated by this standard; it may be Keycloak, Azure AD B2C, Auth0, or any OIDC-compliant server.
- Prefer `oidc-client-ts` as the OIDC library — it is spec-compliant, actively maintained, and has no framework dependency.

## Token storage

| Storage location | Verdict | Reason |
|----------------|---------|--------|
| `localStorage` | **Forbidden** | Accessible via XSS — any injected script can steal tokens |
| `sessionStorage` | Conditionally allowed | Same-tab XSS risk; use only when refresh token risk is acceptable |
| In-memory (module variable) | **Required for access tokens** | Not accessible from XSS payloads in other browsing contexts |
| HttpOnly cookie (BFF pattern) | **Preferred for high-security SPAs** | Token never reaches JavaScript; requires a thin server-side proxy |

Default: access tokens in memory, refresh tokens managed by `oidc-client-ts` which stores them in `sessionStorage` by default. For regulated or high-security domains use the **Backend-for-Frontend (BFF)** pattern.

## oidc-client-ts setup

```typescript
// src/features/auth/oidcConfig.ts
import { UserManager, WebStorageStateStore } from 'oidc-client-ts';

export const userManager = new UserManager({
  authority: import.meta.env.VITE_AUTH_AUTHORITY,
  client_id: import.meta.env.VITE_AUTH_CLIENT_ID,
  redirect_uri: `${window.location.origin}/auth/callback`,
  post_logout_redirect_uri: `${window.location.origin}/`,
  response_type: 'code',
  scope: 'openid profile email offline_access',
  automaticSilentRenew: true,
  userStore: new WebStorageStateStore({ store: window.sessionStorage }),
});
```

## Auth store

```typescript
// src/features/auth/store/authStore.ts
import { create } from 'zustand';
import type { User } from 'oidc-client-ts';

interface AuthState {
  user: User | null;
  isLoading: boolean;
  setUser: (user: User | null) => void;
  setLoading: (loading: boolean) => void;
}

export const useAuthStore = create<AuthState>((set) => ({
  user: null,
  isLoading: true,
  setUser: (user) => set({ user }),
  setLoading: (isLoading) => set({ isLoading }),
}));
```

## Auth provider

```typescript
// src/features/auth/components/AuthProvider.tsx
import { useEffect } from 'react';
import { userManager } from '../oidcConfig';
import { useAuthStore } from '../store/authStore';

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const { setUser, setLoading } = useAuthStore();

  useEffect(() => {
    userManager.getUser().then((user) => {
      setUser(user);
      setLoading(false);
    });

    const handleUserLoaded = (user: User) => setUser(user);
    const handleUserUnloaded = () => setUser(null);

    userManager.events.addUserLoaded(handleUserLoaded);
    userManager.events.addUserUnloaded(handleUserUnloaded);

    return () => {
      userManager.events.removeUserLoaded(handleUserLoaded);
      userManager.events.removeUserUnloaded(handleUserUnloaded);
    };
  }, [setUser, setLoading]);

  return <>{children}</>;
}
```

## Route guards

Use TanStack Router's `beforeLoad` hook to protect routes. Do not rely on component-level checks as the sole guard.

```typescript
// src/routes/_authenticated.tsx
import { createFileRoute, redirect } from '@tanstack/react-router';
import { userManager } from '@/features/auth';

export const Route = createFileRoute('/_authenticated')({
  beforeLoad: async () => {
    const user = await userManager.getUser();
    if (!user || user.expired) {
      throw redirect({ to: '/auth/login' });
    }
  },
});
```

## Access token helper

```typescript
// src/features/auth/hooks/useAuth.ts
export async function getAccessToken(): Promise<string | null> {
  const user = await userManager.getUser();
  if (!user || user.expired) return null;
  return user.access_token;
}
```

## Token exposure rules

- Never log access tokens, refresh tokens, or ID tokens.
- Never put tokens in URL query parameters.
- Never send tokens to third-party analytics or error tracking services. Scrub token values in Sentry before send.
- Validate token expiry before using it; rely on `oidc-client-ts` silent renew for refresh.

## Content Security Policy

- Declare a strict CSP header on the hosting server or CDN.
- Default directives: `default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; connect-src 'self' VITE_API_BASE_URL VITE_AUTH_AUTHORITY`.
- Never use `'unsafe-eval'` in production.
- Review and tighten CSP before each major release.

## HTTPS

- All environments, including local development, must serve over HTTPS.
- Local: use `vite --https` with a locally trusted certificate (e.g. `mkcert`).
- Staging and production: enforce HSTS with `max-age=31536000; includeSubDomains`.

## Security checklist per feature

- [ ] Does the feature surface any user-supplied content? Ensure React's default escaping applies and `dangerouslySetInnerHTML` is absent.
- [ ] Does the feature make API calls? Token is attached via interceptor — no manual header construction.
- [ ] Does the feature open external URLs? Use `rel="noopener noreferrer"` on all `target="_blank"` links.
- [ ] Does the feature handle file uploads? Validate MIME type and size on the client; backend must also validate.

## Dependency security

- `npm audit` runs in CI on every push.
- High and critical severity vulnerabilities block merge.
- Dependabot or Renovate must be enabled on the repository.
