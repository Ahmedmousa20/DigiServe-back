# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

SCEGA e-services backend: .NET 9 Web API for Saudi event-licensing e-services (exhibitions, meetings/workshops, summits, visa attestation, cancellations/modifications). SQL Server + EF Core 9, MediatR CQRS, external Flowable BPM engine drives the request approval workflow. Bilingual Arabic/English by convention (`*Ar`/`*En` property pairs, no `.resx`).

## Commands

```bash
dotnet build eservice-backend.sln
dotnet run --project eservice.api/eservice.Webapi.csproj   # Swagger at /swagger (Development/Staging only), health: GET /api/healthcheck

# EF Core migrations -- they live in eservice.migrations, NOT eservice.infrastructure.
# Both -p and -s are that project (a design-time factory lives there); always output to Migrations/Tables.
dotnet ef migrations add <Name> -p eservice.migrations -s eservice.migrations -o Migrations/Tables
dotnet ef database update -p eservice.migrations -s eservice.migrations
# Visual Studio Package Manager Console:
#   Add-Migration <Name> -Project eservice.migrations -StartupProject eservice.migrations -OutputDir Migrations\Tables
#   Update-Database -Project eservice.migrations -StartupProject eservice.migrations
```

- There are **no test projects** in the solution.
- Connection string name: `myConnection` (in `eservice.api/appsettings.{Environment}.json`); same DB hosts Quartz tables (`quartz` schema).
- Docker: `eservice.api/Dockerfile` requires the **repo root** as build context (it copies all sibling csprojs).

## Git conventions

Branches off `dev` named `fix/...` or `feat/...`, usually with Jira ticket id `SS-XXXX` (e.g. `fix/SS-3552-hosting-venue-ownership-seed`); PRs target `dev`.

## Solution map

Dependency direction: `api → application → {infrastructure, flowable, integration} → core`.
`eservice.migrations → infrastructure` sits outside that chain: nothing references it, so it is a leaf the app never loads.

| Project | Role |
|---|---|
| `eservice.api` | Web host: `Program.cs` composes everything via `Extensions/ServiceCollection/*`; middleware order in `Extensions/ApplicationBuilder/PipelineExtensions.cs`; controllers, auth, filters |
| `eservice.application` | Application layer: `Modules/` (MediatR CQRS vertical slices), `Generic/CQRS` open-generic CRUD handlers, Quartz jobs (`CronJobs/`), SignalR hubs, templates, DI |
| `eservice.core` | Entities (~240), DTO models, filter params, exceptions, `ApiResponse<T>` |
| `eservice.infrastructure` | `ApplicationDBContext`, EF configurations, generic + module repositories, `IUnitOfWork`, `IUserContext` (migrations moved out — see `eservice.migrations`) |
| `eservice.migrations` | **EF migrations only** (330 of them, ~96% of the solution's C#). References infrastructure; referenced by nobody. Excluded from the **Debug** solution config and built in Release, so local builds skip it (clean build 7m53s → 1m53s). Holds `MigrationsDbContextFactory` for the EF tools |
| `eservice.flowable` | REST client + `IWorkflowService` for the external Flowable BPM engine; BPMN files & workflow docs in `Documentation/` |
| `eservice.integration` | Nafath (SSO), SMS, Tahseel/SADAD (payments), Ministry of Commerce/Tourism lookups |
| `eservice.cronjobs` | **Empty placeholder** — real jobs are in `eservice.application/CronJobs/` |

## Architecture essentials

- **Request flow**: Controller (mostly `GenericController<TEntity,TModel,TFilter>` in `eservice.api/Controllers/GenericBase/`) → MediatR → handler → repository → `ApplicationDBContext`. ~83 controllers use `IMediator`; a legacy service-based `GenericBaseController` remains on ~7.
- **DI is largely manual.** Two huge files you must edit when adding features:
  - `eservice.application/application.cs` (~2500 lines): registers each **closed** generic CQRS handler per entity (`#region` per entity) — MediatR can't auto-close them. Also MediatR/FluentValidation scanning, Quartz.
  - `eservice.application/DependencyInjection/DependencyInjection.cs`: DbContext, SignalR SQL backplane, ~80 module repository registrations, `IEmailService` (`StagingEmailService`).
- **Errors**: throw `eservice.core/Exceptions/*` (`NotFoundException`, `BusinessValidationException`, …) with string keys from `eservice.application/Error/ErrorMessages.cs`; `GlobalExeptionHandlingMiddleware` maps them to `ApiResponse<T>.Fail(key, defaultText)`. Success = `ApiResponse<T>.Success(data)`. Error keys are the API contract; frontend localizes.
- **Validation**: FluentValidation validators sit next to their command/query. They run only through MVC auto-validation on controller-bound models — the MediatR `ValidationBehavior` (`eservice.api/Pipeline/`) is a **no-op** (body commented out).
- **Mapping**: one giant `eservice.application/Mapping/MappingProfile.cs` (~2800 lines) — add new maps there.
- **Audit**: `ApplicationDBContext.SaveChangesAsync` stamps `CreationDate/CreationUserId/LastUpdateDate/LastUpdateUserId` on `TransactionEntityBase` subclasses from the `uid` claim. There is **no soft delete** anywhere.
- **Auth**: JWT Bearer signed with RSA keys (`eservice.api/AuthenticationKeys/*.pem`), token read from cookie `eservice_access_token_{prefix}` (`JwtCookieMiddleware` also silently refreshes). A global `AuthorizeFilter` makes every endpoint require auth unless `[AllowAnonymous]`. Role gating on generic endpoints via `eservice.api/Filters/RoleForTypeAttribute.cs` — a hardcoded entity→roles dictionary that must be extended for new entities. Nafath national SSO is a MediatR login flow (`externalAuthController`) + SignalR hub `/api/login-hub`.
- **Workflow**: service create/decision handlers call `IWorkflowService` (start process, complete task, fire message); Flowable calls back into `api/flowable/{new,modification,cancellation,visa}/callback`. See `docs/architecture/request-lifecycle.md`.

## Gotchas

- **Misspelled names are load-bearing** (folders/namespaces/routes): `Exhbition`, `Constansts`, `Migraions`, `Servcie`, `Flowabel*Extensions`, `GlobalExeptionHandlingMiddleware`, `SpeakerControllerr`. Do not rename casually; it breaks namespaces and routes.
- **Migrations live in `eservice.migrations`, across 4 folder roots** — canonical is `Migrations/` (`Tables/`, `Seed/`, `Seeds/`, `StoredProcedure/`, `Triggers/`, `Functions/`, `Quartz/`); historical strays keep their original paths in `Migraions/Tables/` (1), `Context/Tables/` (2), `Tables/Migrations/` (1). All are live members of the chain — never delete, rename or move them. Always create new ones with `-o Migrations/Tables`.
- **Never run the EF tools against `eservice.infrastructure`.** No `ModelSnapshot` remains there, so EF would scaffold a migration recreating the entire schema. Both `AddDbContext` registrations name `MigrationsAssembly("eservice.migrations")` — an assembly `eservice.api` cannot resolve — so that mistake now fails with *"Unable to find assembly"* rather than silently producing a destructive migration.
- **Squashing the migration history is intentionally not done.** `docs/architecture/migrations-squash-runbook.md` has the procedure and the reason to wait: a model-generated baseline silently drops the 8 raw-SQL objects (3 stored procedures, 1 scalar function, 3 triggers, 1 data fix-up) and the `InsertData`/`UpdateData` seeds.
- New entity configurations must be added **manually** to `ApplicationDBContext.OnModelCreating` via `ApplyConfiguration(...)` (no assembly scanning).
- Quartz jobs are mostly **one-shot, scheduled programmatically** by calling each job's static `StartTrigger(...)` from a handler; persistent store means they survive restarts.
- Namespaces are inconsistent across the codebase (`Core.Entities` vs `core.Entities` vs `eservice_core.Entities`, etc.) — match whatever the neighboring files use.

## Detailed docs (read on demand)

- `docs/architecture/overview.md` — composition, middleware pipeline, project layering
- `docs/architecture/request-lifecycle.md` — Flowable workflow, callbacks, Quartz status jobs, notifications
- `docs/architecture/data-access.md` — DbContext, migrations, repositories, UnitOfWork, audit
- `docs/architecture/adding-a-feature.md` — step-by-step checklists for new CRUD entities and service use-cases
- `docs/architecture/audit-log.md` — how to record a feature's actions in the generic audit log (`IAuditLogService`): who, when, JSON before/after, attachment
- `docs/architecture/integrations.md` — Nafath, SMS, Tahseel/SADAD, ministry lookups, config section names
- `eservice.flowable/Documentation/` — pre-existing BPMN workflow docs (`ApplicantWorkflowREADME.md`, `WebhookREADME.md`) + `.bpmn20.xml` per environment
