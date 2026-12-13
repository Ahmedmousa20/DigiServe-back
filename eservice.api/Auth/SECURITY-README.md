
# Security Architecture & AuthN/AuthZ Flow

> **Scope:** This repo implements a dual-scheme backend: **Windows (Negotiate)** for internal users and **JWT Bearer** for both internal and external users. Internal users bootstrap once with Windows SSO to receive a JWT; external users sign in normally to receive a JWT. All subsequent API calls use **JWT**.

---

## Table of Contents
- [High-level Overview](#high-level-overview)
- [Actors and Schemes](#actors-and-schemes)
- [End-to-End Flows](#end-to-end-flows)
  - [Internal (Windows SSO → JWT Bootstrap)](#internal-windows-sso--jwt-bootstrap)
  - [External (Login → JWT)](#external-login--jwt)
- [Authorization Model (Roles-first)](#authorization-model-roles-first)
- [Key Components](#key-components)
  - [AuthExtensions (DI wiring)](#authextensions-di-wiring)
  - [AdGroupToRoleAndPermissionTransformer](#adgrouptoroleandpermissiontransformer)
  - [TokenService](#tokenservice)
  - [WindowsAuthController](#windowsauthcontroller)
  - [UserRoles (canonical role strings)](#userroles-canonical-role-strings)
- [Named Policies](#named-policies)
- [Configuration](#configuration)
  - [JWT](#jwt)
  - [AD Group → Roles/Permissions](#ad-group--rolespermissions)
- [Swagger / Testing Notes](#swagger--testing-notes)
- [Cookie vs Authorization Header](#cookie-vs-authorization-header)
- [Troubleshooting](#troubleshooting)
- [Security Checklist](#security-checklist)
- [Arabic Role Names (مرجع الأدوار)](#arabic-role-names-مرجع-الأدوار)

---

## High-level Overview

```
Internal User (AD)                  External User
        │                                  │
        │  (1) Negotiate (Kerberos/NTLM)   │  (1) Login (custom/identity/OIDC)
        ▼                                  ▼
  Windows Principal (claims incl.     Issue JWT (roles in token)
  group SIDs)                                │
        │                                   ▼
        │  (2) AD SIDs → App Roles      Client stores token (cookie or memory)
        ▼                                   │
 [Authorize(Policy="WindowsBootstrapAllowed")] (Windows-only + role gate)
        │
        │  (3) Issue JWT (TokenService)
        ▼
  Cookie (HttpOnly, Secure) and/or `Authorization: Bearer <token>`
        │
        └──► All subsequent API calls use **JWT Bearer** (same checks for both)
```

**Why?** One unified authorization layer: controllers use **roles** (and optional **permissions**) regardless of the original auth source.

---

## Actors and Schemes

- **Windows (Negotiate)** — Only for internal endpoints (SSO). Produces a Windows principal with AD **group SID** claims.
- **JWT Bearer** — Default for all API endpoints after bootstrap; for external users from the start.
- **Policies** decide **which scheme** must authenticate a request and **which roles** may access it.

---

## End-to-End Flows

### Internal (Windows SSO → JWT Bootstrap)
1. Browser calls `GET /api/auth/windows/bootstrap` (Windows credentials sent automatically in intranet zone).
2. Server authenticates via **Negotiate** and runs the **claims transformer**:
   - Maps **AD group SIDs → app role strings** (e.g., `"Admin"`, `"ManLic"`).
3. Named policy **WindowsBootstrapAllowed**:
   - **Forces Negotiate** and **requires specific roles**.
   - If authorized → server mints a **JWT** with roles (and optional permissions).
4. Server sets the JWT in an **HttpOnly, Secure cookie** and returns it (optional).
5. All subsequent calls use **JWT** (cookie → header middleware or client sets `Authorization` header).

### External (Login → JWT)
1. External login endpoint validates credentials.
2. Server mints a **JWT** with app roles (from DB) and returns/sets cookie.
3. All subsequent calls use **JWT**.

---

## Authorization Model (Roles-first)

- Canonical role values live in `WebApi.Roles.UserRoles` (e.g., `UserRoles.Internal.Admin == "Admin"`).
- **Controllers** can:
  - Use **role policies**: `[Authorize(Policy = "LicensingChain")]`
  - Or **inline roles**: `[Authorize(Roles = UserRoles.Internal.Admin)]`
- **Permissions (optional)**: If enabled, use `[Authorize(Policy="Perm:Reports.Read")]` backed by a dynamic policy provider and handler.

---

## Key Components

### AuthExtensions (DI wiring)
- Registers **JWT Bearer** (default) and **Windows (Negotiate)**.
- Adds **claims transformer** for AD SIDs → app roles.
- Defines **scheme policies**: `InternalWindows`, `ExternalJwt`, `Hybrid`.
- Defines **role policies**: `AdminOnly`, `InternalAny`, `InternalNonAdmin`, `LicensingChain`, `CustomerServiceChain`, `SupportChain`, `ExternalApplicants`, `AdminOrApplicant`.
- (Optional) Permission policy provider/handler.

### AdGroupToRoleAndPermissionTransformer
- Reads AD **group SID** claims (`ClaimTypes.GroupSid`) from the Windows principal.
- Uses config (`Auth:RoleMappings`) to add **role** claims (and optionally `Auth:PermissionMappings` to add `"perm"` claims).
- Ensures controller role checks work **immediately** after Windows SSO.

### TokenService
- Creates signed **JWT** embedding:
  - `name` (username)
  - `role` claims for app roles
  - `"perm"` claims for permissions (optional)
- Reads `Auth:Issuer`, `Auth:Audience`, `Auth:TokenHours`, `Auth:JwtSigningKey` from configuration.
- Used by **Windows bootstrap**, **refresh**, and **external login** flows.

### WindowsAuthController
- `GET /api/auth/windows/bootstrap`: **Negotiate-only + role policy** → mints JWT; sets secure cookie.
- `POST /api/auth/windows/refresh`: Hybrid (Windows/JWT) → issues a fresh JWT; updates cookie.
- `POST /api/auth/windows/logout`: clears cookie.
- `GET /api/auth/windows/me` and `/claims`: debugging helpers for identity/claims and SID mapping.

### UserRoles (canonical role strings)
- Single source of truth for all role values used in:
  - `[Authorize(Roles = ...)]`
  - Role policies
  - Token issuance
  - Seeding and AD mapping
- Includes helper arrays/CSV and bilingual (EN/AR) display names.

---

## Named Policies

**Scheme selector policies**
- `InternalWindows`: requires **Negotiate** + authenticated user.
- `ExternalJwt`: requires **JWT** + authenticated user.
- `Hybrid`: accepts either scheme.

**Role policies (examples)**
- `AdminOnly`: `"Admin"`
- `InternalAny`: all internal roles
- `InternalNonAdmin`: all internal roles except Admin
- `LicensingChain`: `"EmpLic"`, `"ManLic"`, `"GenManLic"`
- `CustomerServiceChain`: `"EmpCusServ"`, `"ManCusServ"`
- `SupportChain`: `"EmpSupport"`, `"ManSupport"`
- `ExternalApplicants`: `"Applicant"`
- `AdminOrApplicant`: `"Admin"` or `"Applicant"`

**Bootstrap gate**
- `WindowsBootstrapAllowed`: **Negotiate** + one of approved internal roles (who may mint a JWT).

---

## Configuration

### JWT
```jsonc
{
  "Auth": {
    "Issuer": "your-issuer",
    "Audience": "your-audience",
    "TokenHours": 8,
    "JwtSigningKey": "<256-bit-random-secret>" // or use certificate signing
  }
}
```

### AD Group → Roles/Permissions
```jsonc
{
  "Auth": {
    "RoleMappings": {
      "S-1-5-21-AAA-BBB-CCC-1002": [ "Admin", "SubAdmin", "ManLic" ],
      "S-1-5-21-AAA-BBB-CCC-1003": [ "ManLic" ]
    },
    "PermissionMappings": {
      "S-1-5-21-AAA-BBB-CCC-1111": [ "Reports.Read", "Reports.Write", "Users.Manage" ],
      "S-1-5-21-AAA-BBB-CCC-2222": [ "Reports.Read" ]
    }
  }
}
```
> Use `whoami /groups` on Windows to discover your SIDs. Values must match **canonical role strings**.

---

## Swagger / Testing Notes

- Swagger UI **cannot** perform Windows SSO. Test Negotiate endpoints in a browser (intranet zone) or PowerShell:
  ```powershell
  Invoke-WebRequest https://host/api/auth/windows/bootstrap -UseDefaultCredentials
  ```
- For JWT-only endpoints, use the “Authorize” button with a Bearer token.
- Enable annotations in Swagger config:
  ```csharp
  services.AddSwaggerGen(c => { c.EnableAnnotations(); /* ... */ });
  ```

---

## Cookie vs Authorization Header

- **Cookie**: Controller sets `jwt` as **HttpOnly, Secure**. Your middleware can copy it into the `Authorization` header per request.
- **Header**: SPA can store the token and send `Authorization: Bearer <token>` itself.
- Pick one consistent approach for your client(s). Cookie is often simpler for internal apps.

---

## Troubleshooting

- **401 Unauthorized**
  - Windows route in Swagger: expected (Swagger can’t SSO).
  - Missing/expired token on JWT routes.
  - Fix: Use browser for Windows endpoints; call `/refresh` or re-bootstrap/login.

- **403 Forbidden**
  - Authenticated but missing required **role**.
  - Check **RoleMappings** (SIDs), **casing**, and policy composition.

- **No roles after Negotiate**
  - Verify the transformer runs (hit `/api/auth/windows/me`).
  - Ensure claim type is `ClaimTypes.GroupSid` and SIDs match config.
  - Confirm site is in **Local Intranet Zone** for automatic Windows creds.

- **Token rejected**
  - Issuer/Audience/Key mismatch between TokenService and JWT validation.
  - Clock skew or expired token (check `TokenHours`).

---

## Security Checklist

- [ ] Enforce **HTTPS**; set cookies with **Secure** and **HttpOnly**.
- [ ] Keep signing key/certificate in **KeyVault**/user-secrets; rotate periodically.
- [ ] Map only **approved** SIDs to roles (least privilege).
- [ ] Gate `/bootstrap` with **WindowsBootstrapAllowed** policy.
- [ ] Use **UserRoles** constants everywhere (no magic strings).
- [ ] Log/audit: who bootstrapped, roles granted, token lifetime.
- [ ] Consider short access tokens + refresh pattern.
- [ ] Limit/secure `/me` and `/claims` outside development.

---

## Arabic Role Names (مرجع الأدوار)

| Canonical Value | English Name                         | الاسم العربي                      |
|-----------------|--------------------------------------|-----------------------------------|
| Admin           | Administrator                         | مدير النظام                      |
| SubAdmin        | Sub-Administrator                     | مدير نظام فرعي                   |
| EmpLic          | Employee License                      | موظف التراخيص                    |
| ManLic          | Director of Licensing Department      | مدير ادارة التراخيص             |
| GenManLic       | General Director of Licensing         | مدير عام ادارة التراخيص         |
| EmpCusServ      | Customer Service Employee             | موظف خدمة العملاء                |
| ManCusServ      | Customer Service Manager              | مدير خدمة العملاء                |
| EmpSupport      | Support Employee                      | موظف الدعم الفني                 |
| ManSupport      | Support Manager                       | مدير الدعم الفني                 |
| Applicant       | Applicant                              | مقدم الطلب                       |

---

**TL;DR:** Internal users SSO with Windows, pass a role gate, and receive a JWT; external users log in to receive a JWT. After that, everyone is just a **JWT** caller. Controllers rely on **named policies** and **UserRoles** constants to stay clean, safe, and consistent.
