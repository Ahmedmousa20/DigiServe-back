# Data Access

SQL Server via EF Core 9. Single context: **`ApplicationDBContext`** — `eservice.infrastructure/Persistence/Data/ApplicationDBContext.cs` (RootNamespace `infra`). Extends `IdentityDbContext<ApplicationUser, ApplicationRole, string>`, ~130 DbSets. Connection string name: **`myConnection`** (also used by Quartz and raw SP calls in `eservice.application/Helper/ConnectionSP/`).

Note: the context is registered twice — `eservice.api/Extensions/ServiceCollection/PersistenceIdentityExtensions.cs` (plain) and `eservice.application/DependencyInjection/DependencyInjection.cs` (with `EServiceChangesInterceptor` + sensitive-data logging). The application-layer one carries the interceptor.

## Entity base classes (`eservice.core/Entities/`)

| Base | Use |
|---|---|
| `TransactionEntityBase` | The default (~121 subclasses): identity int `Id`, audit fields `CreationDate/CreationUserId/LastUpdateDate/LastUpdateUserId` with FKs to `UserProfile` |
| `NotIdentityTransactionEntityBase` | Same but non-generated Id |
| `InternalTransactionEntityBase` | Audit FKs point to `InternalUserProfile` |
| `EntityBase` / `BaseEntity` | Id only |
| `TransactionEntityBaseWithoutReleations` (sic) | Audit fields, no navigations |

- **No soft delete** — deletes are hard (`Remove`/`ExecuteDeleteAsync`). No global query filters.
- Audit stamping happens in the `SaveChangesAsync` override (resolves `UserProfile.Id` from the `uid` claim via `IHttpContextAccessor`). `SaveChangesAsyncForServicesMigrate` sets `SkipAuditInterceptor` to bypass it (honoured by `Persistence/Interceptors/EServiceChangesInterceptor.cs`).
- Marker interfaces in `eservice.core/Abstractions/` (`IEntityMarker`, `IModelMarker`, `IFilterMarker`) are used for generic constraints/scanning; `IActivatable` (`IsActive`) drives `GetActiveAsync`.

## Model configuration

~70 `IEntityTypeConfiguration<T>` classes in `eservice.infrastructure/Persistence/Configuration/`, applied **manually one-by-one** in `OnModelCreating` (no `ApplyConfigurationsFromAssembly`) — a new configuration must be added there by hand, plus `builder.ApplyCustomRelationships()` in `ModelBuilderExtensions.cs` for relationship conventions. `OnModelCreating` also maps Quartz tables into the `quartz` schema (AppAny.Quartz.EntityFrameworkCore).

## Migrations

Migrations live in their **own project, `eservice.migrations`**, not in `eservice.infrastructure`.

**Why they were split out:** 330 migrations, each with a `.Designer.cs` holding a complete snapshot of a 490-entity model (~26k lines apiece) — 4.8M of the solution's 4.9M lines of C#. Compiling them dominated every build. The project references `eservice.infrastructure`, is referenced by **nothing**, and is excluded from the **Debug** solution configuration (no `Debug|Any CPU.Build.0` entry in the `.sln`), so local Debug builds skip it entirely; Release still builds it, so CI keeps validating it. Clean Debug solution build went **7m53s → 1m53s**.

This is safe only because **nothing in the solution calls `Migrate()` or `MigrateAsync()`** — the running application never needs the migration assembly. If migrating on startup is ever added, `eservice.api` has to reference `eservice.migrations` and the build win disappears.

**Canonical folder: `eservice.migrations/Migrations/`** (subfolders `Tables/` (bulk + snapshot), `Seed/`, `Seeds/`, `StoredProcedure/`, `Triggers/`, `Functions/`, `Quartz/`). Seed data is done through migrations (`HasData`, or `InsertData`/`UpdateData` in dedicated seed migrations).

Strays that are still part of the migration chain (they carry `[DbContext(typeof(ApplicationDBContext))]` — **do not delete, rename or move them**), kept at their original relative paths inside the new project:
- `eservice.migrations/Migraions/Tables/` (typo folder, 1 migration)
- `eservice.migrations/Context/Tables/` (2 migrations)
- `eservice.migrations/Tables/Migrations/` (1 migration)

EF discovers **330** migrations. A 331st `[Migration]` id exists on disk — `Migrations/Tables/20251222094800_SeedingOfServiceswithNonIdyntityService.Designer.cs` — but the file is commented out in its entirety and has never been part of the chain.

`eservice.migrations/MigrationsDbContextFactory.cs` is an `IDesignTimeDbContextFactory<ApplicationDBContext>`; it resolves the connection string from `ConnectionStrings__myConnection`, else `eservice.api/appsettings.{ASPNETCORE_ENVIRONMENT}.json`, else `appsettings.json`, so configuration is unchanged. `Microsoft.EntityFrameworkCore.Design` **and** `.Tools` are referenced by `eservice.migrations` (the tools look for them in the startup project); the copies still in `eservice.api` are now redundant.

Commands — both `-p` and `-s` are `eservice.migrations`, run from the repo root:

```bash
dotnet ef migrations add <Name> -p eservice.migrations -s eservice.migrations -o Migrations/Tables
dotnet ef database update -p eservice.migrations -s eservice.migrations
dotnet ef migrations list   -p eservice.migrations -s eservice.migrations
dotnet ef migrations remove -p eservice.migrations -s eservice.migrations
dotnet ef migrations script -p eservice.migrations -s eservice.migrations -o out.sql --idempotent
```

Visual Studio Package Manager Console:

```powershell
Add-Migration <Name> -Project eservice.migrations -StartupProject eservice.migrations -OutputDir Migrations\Tables
Update-Database -Project eservice.migrations -StartupProject eservice.migrations
```

> **Never point the EF tools at `eservice.infrastructure`.** No `ModelSnapshot` remains there, so EF finds no history and scaffolds a migration that recreates the entire schema — silent, and destructive if applied. Both `AddDbContext` registrations (`eservice.api/Extensions/ServiceCollection/PersistenceIdentityExtensions.cs`, `eservice.application/DependencyInjection/DependencyInjection.cs`) name `MigrationsAssembly("eservice.migrations")` as a string, which needs no project reference. Because `eservice.api` cannot resolve that assembly, the stale command now fails with *"Unable to find assembly 'eservice.migrations'"* instead.

Squashing the history is deliberately **not** done — see [`migrations-squash-runbook.md`](migrations-squash-runbook.md). A model-generated baseline would silently drop the 8 raw-SQL objects (3 stored procedures, 1 scalar function, 3 triggers, 1 data fix-up) and every `InsertData`/`UpdateData` seed, because `migrations add` diffs the model and cannot see migration bodies.

(If the globally installed `dotnet-ef` is older than the EF Core 9 runtime, update it: `dotnet tool update --global dotnet-ef`. This repo also pins it as a local tool — `dotnet tool restore` then `dotnet ef …`.)

## Repositories & UnitOfWork

- **`IGenericRepository<TEntity>`** (`eservice.infrastructure/Repository/IGenericRepository.cs`): `GetAllAsync`, `Query()`, `GetByIdAsync`, `FindByConditionAsync` (expression predicates + `Func<IQueryable, IIncludableQueryable>` includes, tracking flags), `GetByFilterAsync`, `GetActiveAsync`, `AnyAsync`/`CountAsync`, `AddAsync`/`Update`/`Remove`/`ExecuteDeleteAsync`, and `PaginateAsync(...) → PaginatedResult<TEntity>`. No specification pattern.
- **Module repositories**: `Repository/Modules/` (~132 files, grouped Accounts/Admin/Authentication/Lookup/Payments/Services/Setting) for custom queries; each must be registered manually in `eservice.application/DependencyInjection/DependencyInjection.cs`.
- **`IUnitOfWork`** (`UnitOfWork/IUnitOfWork.cs`): thin wrapper — `SaveChangesAsync` (incl. an overload asserting modified-row count), `SaveChangesAsyncForServicesMigrate`, `BeginTransactionAsync`. It does **not** expose repositories; handlers inject repositories and `IUnitOfWork` separately.
- **`IUserContext`** (`UserContext/`): current request's claims (UserId, ProfileId, roles, LinkedAccountId, CompanyId, tokens, remote IP).

## Concurrency & errors

Optimistic-concurrency `Timestamp` on the base entity is commented out. `DbUpdateConcurrencyException`, `DbUpdateException` and SQL snapshot-isolation error 3960 are mapped by the global exception middleware to HTTP 409 `RECORD_MODIFIED_BY_ANOTHER_USER`.
