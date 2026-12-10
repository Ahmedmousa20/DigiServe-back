# Architecture Overview

.NET 9 solution, 8 projects, SQL Server. Layered with strict dependency direction:

```
eservice.api  ──►  eservice.application  ──►  eservice.infrastructure ──►  eservice.core
     │                    │                          ▲
     │                    ├──►  eservice.flowable ───┘
     │                    └──►  eservice.integration ──►  eservice.core
     └──► (references all; eservice.cronjobs is an empty placeholder project)

eservice.migrations ──►  eservice.infrastructure        (EF migrations only; referenced by nobody)
```

`eservice.migrations` is a leaf nothing depends on: it holds the 330 EF migrations, which are
~96% of the solution's C#. It is excluded from the Debug solution configuration, so local Debug
builds skip it (clean build 7m53s → 1m53s) while Release and CI still compile it. The running
application never loads it because nothing calls `Migrate()`. See
[`data-access.md`](data-access.md#migrations).

## Host composition (`eservice.api`)

`Program.cs` (~40 lines) chains extension methods, one per concern, from `Extensions/ServiceCollection/` (16 files: Auth, AutoMapper, Caching, ControllersJson, Cors, Flowabel, HttpClient, Integration, LicenseTemplates, AccountTemplates, MediatR, OTP, PersistenceIdentity, RateLimit, SignalR, Swagger), then `app.UseAppPipeline()`.

Middleware order — `Extensions/ApplicationBuilder/PipelineExtensions.cs:39-78`:

1. OutputCache
2. Swagger + UI (Development/Staging only)
3. DefaultFiles, StaticFiles
4. CORS `"CorsPolicy"` (only `Cors:AllowedOrigins`, with credentials; exposes `X-Session-Refreshed`)
5. Routing → RateLimiter
6. `JwtCookieMiddleware` (cookie → Bearer header, silent refresh within 5 min of expiry). Auth cookies are `Secure`, `SameSite` from `AuthCookies:SameSite` (default `Lax`); the user-data cookie is also `HttpOnly` for the prefixes in `AuthCookies:HttpOnlyUserDataPrefixes` (default `ext`) — those SPAs read the user from `GET api/externalAuth/me` and reload it when a response carries `X-Session-Refreshed` (set whenever the cookies are re-issued)
7. Authentication → Authorization
8. `GlobalExeptionHandlingMiddleware` (after auth, so auth exceptions bypass it)
9. `GET /api/healthcheck`, `MapControllers`
10. SignalR hubs: `NotificationHub` → `/api/notificationhub`, `NafathAuthHub` → `/api/login-hub`

## Controllers (`eservice.api/Controllers/`, ~96 files)

- **`GenericController<TEntity,TModel,TFilter>`** (`Controllers/GenericBase/GenericController.cs`) — the dominant base (~76 subclasses). MediatR-based CRUD: `POST` → `CreateEntityCommand`, `PUT` → `UpdateEntityCommand`, `DELETE {id}`, `GET {id}`, `POST pagination` → `GetEntitiesWithPagingQuery`. Results wrapped in `ApiResponse<T>`; role gating via `[RoleForType]`.
- **`GenericBaseController`** — legacy service-based base (`IGenericService` + AutoMapper + SP paging), ~7 subclasses.
- ~13 controllers derive from `ControllerBase` directly (auth flows, Flowable callbacks).
- Routing: bases use `api/[controller]`; subclasses commonly override with kebab-case (`api/faqs`, `api/visa-attestation`, `api/user-profile`).

## Application layer (`eservice.application`)

- `Modules/` — 11 module folders; `Modules/services/` (739 files) is the core domain: ApplicationInboxRequests, Exhbition (sic), Meetings, Summits, VisaAttestation, Cancellation, RequestActionLogs, ReplyMessages…
- Use cases are **vertical slices**: `Modules/services/Exhbition/Commercials/New/Commands/Create/{CreateCommand,CreateHandler,CreateValidator}.cs`. Domain events use MediatR `INotification` (`.../Events/RequestApproved/`).
- `Generic/CQRS/` — open-generic CRUD handlers (`GetPagedHandler<TEntity,TModel>` etc.) reused by `GenericController`; each entity's closed registrations live in `application.cs` (see [adding-a-feature.md](adding-a-feature.md)).
- Older service-interface pattern survives in `Lookup/`, `Setting/`, `Admin/Login/` (`ICityService`, `IMailTemplateService`, …).
- DTO models mostly live in `eservice.core/Models`, not next to handlers.

## Cross-cutting

| Concern | Where |
|---|---|
| Error keys + default English text | `eservice.application/Error/ErrorMessages.cs` |
| Exceptions carrying HTTP status | `eservice.core/Exceptions/` (`CustomException` base) |
| Response wrappers | `eservice.core/Models/SharedModels/Response/` — `ApiResponse<T>`, `PaginatedResult<T>`, `PagedResult<T>` (two paging models exist; generic CQRS uses `PagedResult<T>`) |
| Filtering/paging inputs | `eservice.core/FilterParamsModels/` — `BaseFilterParams` (abstract `Schema`), `PagingAndSortingParams` |
| AutoMapper | `eservice.application/Mapping/MappingProfile.cs` (single ~2800-line profile) |
| Email | `Common/Email/` — `IEmailService`, env-switched Staging vs Production impl |
| HTML→PDF licenses | DinkToPdf (`HtmlToPdf/`), native `libwkhtmltox` binaries checked into `eservice.api/` |
| Ar/En templates | `eservice.application/Templates/` — notification/email/SMS templates and per-service license HTML in Ar/En pairs, chosen via `ITemplateFactory` |
| Notifications | `Notifications/NotificationService.cs` → SignalR groups (`Internal`, per-profileId, `EmpLic`, `ManLic`) + `NotificationAudit` rows; SQL Server backplane |
| Rate limiting | `SecurityRateLimitPolicy`: 3 req/min per IP, applied on auth endpoints; request bodies capped at 5 MB (Kestrel) |

## Background jobs (Quartz)

Configured in `application.cs:131-146`: persistent SQL Server store, `quartz.QRTZ_` table prefix, same `myConnection` DB. Jobs in `eservice.application/CronJobs/` are mostly **one-shot durable jobs**: a handler calls the job's static `StartTrigger(ISchedulerFactory, XJobData)` (e.g. run now, or at +7 days). ~18 jobs track ApplicationInboxRequest status transitions; also invoice expiration, OTP cleanup (recurring, currently not started — trigger commented out in `PipelineExtensions.cs`).

## Environments

`appsettings.{Development,Staging,Production}.json`. Development has the fullest config; Staging/Production omit several integration sections (Tahseel, ministry configs, Email). `ASPNETCORE_ENVIRONMENT` also switches the `IEmailService` implementation and Swagger availability.
