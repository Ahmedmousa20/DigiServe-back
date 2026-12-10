# Adding a Feature — Checklists

Registration in this codebase is mostly **manual**. Missing one of these steps produces runtime DI errors (`Unable to resolve IRequestHandler<...>`), not compile errors.

## A. New CRUD entity on the generic stack

The generic stack = `GenericController` + open-generic CQRS handlers. Use it for lookup/master-data style entities.

1. **Entity** — `eservice.core/Entities/<Group>/X.cs`, inherit `TransactionEntityBase` (audit) and implement `IActivatable` if it has an active flag. Match the namespace style of neighboring files.
2. **Model (DTO)** — `eservice.core/Models/<Group>/XModel.cs` (implement `IModelMarker` if neighbors do).
3. **Filter params** — `eservice.core/FilterParamsModels/<Group>/XFilterParams.cs` deriving `BaseFilterParams` (implement its abstract `Schema`).
4. **EF configuration** — `eservice.infrastructure/Persistence/Configuration/XConfiguration.cs`, then add `builder.ApplyConfiguration(new XConfiguration());` in `ApplicationDBContext.OnModelCreating` **and** a `DbSet<X>`.
5. **Migration** — `dotnet ef migrations add AddX -p eservice.migrations -s eservice.migrations -o Migrations/Tables`. Migrations live in `eservice.migrations`, not `eservice.infrastructure`; see [`data-access.md`](data-access.md#migrations). Seed data goes in a migration (`HasData`).
6. **AutoMapper** — add `CreateMap<X, XModel>().ReverseMap()` (or per-direction maps) in `eservice.application/Mapping/MappingProfile.cs`.
7. **Closed generic handler registrations** — new `#region X` in `eservice.application/application.cs` mirroring an existing entity's block, e.g.:
   ```csharp
   services.AddScoped<IRequestHandler<GetPagedQuery<X, XModel>, PagedResult<XModel>>, GetPagedHandler<X, XModel>>();
   services.AddScoped<IRequestHandler<CreateEntityCommand<X, XModel>, ...>, CreateEntityHandler<X, XModel>>();
   // + Update, Delete, GetById, Lookup, GetActive as needed
   ```
   Copy the exact generic shapes from a similar entity's region (e.g. City or Faq).
8. **Controller** — `eservice.api/Controllers/Modules/<Group>/XController.cs : GenericController<X, XModel, XFilterParams>` with a kebab-case `[Route("api/xs")]`.
9. **Role gating** — add the entity to the `Dictionary<Type, string[]>` in `eservice.api/Filters/RoleForTypeAttribute.cs`, or the `[RoleForType]`-guarded actions will reject everyone.
10. **Custom queries (optional)** — `IXRepository`/`XRepository` in `eservice.infrastructure/Repository/Modules/<Group>/`, registered in `eservice.application/DependencyInjection/DependencyInjection.cs`.

## B. New use-case in a service module (vertical slice)

Follow the pattern of `Modules/services/Exhbition/Commercials/New/Commands/Create/`:

1. Folder `Modules/services/<Service>/<Area>/Commands/<UseCase>/` containing `XCommand.cs` (record implementing `IRequest<TResponse>`), `XHandler.cs`, `XValidator.cs`.
2. Handlers are auto-discovered by MediatR assembly scanning — **no manual registration needed for non-generic handlers**.
3. Validators are auto-discovered too, but note: they only run via MVC auto-validation on controller-bound models — the MediatR `ValidationBehavior` is a no-op. Validate explicitly in the handler if the command is sent from a Quartz job or another handler.
4. Errors: throw `eservice.core/Exceptions/*` with a key from `ErrorMessages` (add new keys + default text to `eservice.application/Error/ErrorMessages.cs`). Return `ApiResponse<T>.Success(...)`.
5. Workflow interaction: inject `IWorkflowService` (start process / take decision / fire message). See [request-lifecycle.md](request-lifecycle.md).
6. Side effects on status change: schedule the matching one-shot Quartz job via its static `StartTrigger(...)` (`eservice.application/CronJobs/...`), or add a MediatR `INotification` + handler under an `Events/` folder.
7. Notifications: use `NotificationService` (SignalR + `NotificationAudit`); bilingual templates in `eservice.application/Templates/NotificationTemplateData.cs` / `EmailTemplates.cs` / `SMSTemplates.cs` (`TemplateEntry(SubjectAr, BodyAr, SubjectEn, BodyEn)`).
8. Endpoint: add an action on the relevant controller (most inject `IMediator` and simply `Send` the command, wrapping in `ApiResponse`).

## C. New Quartz job

Copy an existing job (e.g. `CronJobs/Accounts/LinkedAccountApproved/LinkedAccountApprovedJob.cs`):
- `sealed class XJob(IServiceScopeFactory) : IJob`; `Execute` deserializes `XJobData` from `JobDataMap`, creates a scope, resolves `IMediator`, sends a command.
- Add `public static StartTrigger(ISchedulerFactory, XJobData)` building a Guid-keyed one-shot trigger; call it from the handler that triggers the event. Jobs persist in the `quartz` schema and survive restarts.

## D. New external integration

Follow `eservice.integration/SMS/` or `Nafath/`: config class (bound section named after the class via `nameof`), service interface + impl, named `HttpClient` in `Integration.cs` (`RegisterIntegration`), config section added to `appsettings.Development.json` **and** Staging/Production. Prefer options binding with validate-on-start (note: some existing configs are also registered as plain singletons — that pattern doesn't populate from config; don't copy it).

## Conventions recap

- camelCase JSON; unmapped members disallowed (`UnmappedMemberHandling.Disallow`) — extra request properties cause 400s.
- Everything requires auth by default (global `AuthorizeFilter`); opt out with `[AllowAnonymous]`.
- Bilingual data = `*Ar`/`*En` property pairs on entities and models.
- Error message **keys** are the API contract with the frontend — never change existing keys.
- No test projects exist; verify by building and running the API.
