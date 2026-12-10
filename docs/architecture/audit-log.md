# Audit Log — Implementation Guide

How to record a feature's actions in the platform's generic audit log. Written for developers and AI agents adding audit logging to a new or existing feature.

The audit log answers four questions about a business action: **who** did it, **when**, **what changed** (JSON before and after), and **on what evidence** (an optional attachment).

## When to use it

Use the audit log when staff or a system process changes data outside a request's normal workflow, and someone may later need to prove who changed what. Examples: correcting an account's data, overriding a fee, regenerating a license, suspending an account.

Do not use it for:

| Need | Use instead |
|---|---|
| A decision on a license request (approve, return, reject) | `RequestActionLog` — it feeds the "decisions history" timeline |
| Who created or last updated a row | The `CreationUserId` / `LastUpdateUserId` stamps, set automatically |
| Errors and exceptions | The exception log (`JsonExceptionLogger`) |
| Notifications sent to users | `NotificationAudit` |

## How it works

| Piece | Location |
|---|---|
| Table `[Audit].[AuditLog]`, entity `AuditLog` | `eservice.core/Entities/Audit/AuditLog.cs` |
| Writer `IAuditLogService` | `eservice.application/Common/Audit/` |
| Read repository `IAuditLogRepository` | `eservice.infrastructure/Repository/Modules/Audit/` |
| Read endpoints (Admin only) | `eservice.api/Controllers/Modules/Audit/AuditLogsController.cs` |
| Reference implementation | `eservice.application/Modules/Accounts/ExternalAccountData/Commands/UpdateExternalAccountData/` |

`IAuditLogService.LogAsync` **adds one row to the scoped `ApplicationDBContext` and never saves**. Your handler's own `SaveChangesAsync` then commits the business change and the audit row in one database transaction: either both are saved or neither is.

`LogAsync` fills these columns for you:

- `BeforeJson`, `AfterJson` — your snapshots, serialized camelCase.
- `ChangedFields` — the top-level snapshot properties that differ.
- `ActorProfileId`, `ActorUserId`, `ActorNameAr`, `ActorNameEn`, `ActorRoles`, `ActorIp` — from the current HTTP user.
- `OccurredAtUtc`.

You supply the rest:

| Field | Required | Max length | Meaning |
|---|---|---|---|
| `EntityType` | yes | 100 | The audited record's type, e.g. `"UserProfile"` |
| `EntityId` | yes | 100 | The record's key as text |
| `Action` | yes | 100 | Business action code, e.g. `"EXTERNAL_ACCOUNT_DATA_UPDATED"` |
| `Before` / `After` | one of them | — | Snapshot DTOs; `null` for create (before) or delete (after) |
| `Module` | recommended | 100 | The owning service, e.g. `"Accounts"` |
| `ReferenceNumber` | optional | 250 | A business reference people search by (request number, national ID) |
| `AttachmentDocId` | optional | 450 | File-server id of the supporting document |
| `Notes` | optional | 1000 | Free-text reason |

Values longer than the maximum are not truncated; the save fails. Keep codes short.

## Adding audit logging to a feature

### 1. Define a snapshot DTO

Create a flat record next to your handler holding every value the action can change.

```csharp
internal sealed record HallSnapshot
{
    public string NameAr { get; init; }
    public string NameEn { get; init; }
    public int Capacity { get; init; }
    public List<string> PhotoDocIds { get; init; } = [];

    public static HallSnapshot From(Hall hall) =>
        new()
        {
            NameAr = hall.NameAr,
            NameEn = hall.NameEn,
            Capacity = hall.Capacity,
            PhotoDocIds = hall.Photos.OrderBy(x => x.Id).Select(x => x.DocId).ToList(),
        };
}
```

Rules for snapshots:

- **Never pass an EF entity.** Entities have navigation cycles and the serializer has no loop handling.
- **Include only what the action can change**, plus what a reader needs to make sense of it. The snapshot is what an auditor will read.
- **Never include secrets**: password hashes, security stamps, tokens, OTPs.
- **Sort collections deterministically** (`OrderBy(x => x.Id)`). A reordered list counts as a change.
- **Treat the shape as a contract.** Old rows keep the old shape forever, so add properties rather than renaming them.

### 2. Declare the codes as constants

```csharp
public const string AuditEntityType = "Hall";
public const string AuditAction = "HALL_UPDATED";
public const string AuditModule = "Accounts";
```

Conventions:

- `EntityType`: the entity class name, PascalCase.
- `Action`: `UPPER_SNAKE_CASE`, past tense, specific to the business action (`HALL_UPDATED`, not `UPDATE`).
- `Module`: the top-level folder under `eservice.application/Modules/`.

Add the action to the [registry](#action-code-registry) at the end of this file.

### 3. Call the service inside the handler

Inject `IAuditLogService` (namespace `services.Common.Audit`) and follow this order: load, snapshot, mutate, snapshot, log, save.

```csharp
await using var transaction = await unitOfWork.BeginTransactionAsync(IsolationLevel.Snapshot, cancellationToken);

var hall = await hallRepository.GetForUpdateAsync(request.Id, cancellationToken)
    ?? throw new NotFoundException(ErrorMessages.NotFound);

var before = HallSnapshot.From(hall);      // 1. before any mutation

hall.NameAr = model.NameAr;                // 2. mutate the tracked entity
hall.Capacity = model.Capacity;

var logged = await auditLogService.LogAsync(   // 3. adds the row, does not save
    new AuditLogRequest<HallSnapshot>(
        AuditEntityType,
        hall.Id.ToString(),
        AuditAction,
        before,
        HallSnapshot.From(hall)
    )
    {
        Module = AuditModule,
        ReferenceNumber = hall.LinkedAccount.RequestNumber,
        AttachmentDocId = model.AttachmentDocId,
    },
    cancellationToken
);

if (!logged)
    throw new BusinessValidationException(ErrorMessages.NO_CHANGES_DETECTED);

await unitOfWork.SaveChangesAsync(cancellationToken);   // 4. one save commits both
await transaction.CommitAsync(cancellationToken);
```

`LogAsync` returns `false` and adds nothing when the two snapshots are identical. Decide what that means for your feature: reject the request with `NO_CHANGES_DETECTED` (as above), or return success without saving.

### 4. Enforce the attachment, if your feature requires one

The audit log stores whatever `AttachmentDocId` you pass and does not check that it is present. If the business rule says evidence is mandatory, validate it in the handler:

```csharp
if (!model.AttachmentDocId.HasValue())
    throw new BusinessValidationException(ErrorMessages.ATTACHMENT_IS_REQUIRED);
```

Validate in the handler, not in a FluentValidation validator on the command: the MediatR `ValidationBehavior` is a no-op, so those validators never run.

The id is the `FileID` returned by `POST api/fileupload/Upload`. It is a plain string with no foreign key, like every other `*DocId` column.

### 5. Nothing else to register

No migration, DbSet, DI registration or mapping is needed for a new audited action. The table and service already exist.

## Other shapes of action

**Create.** Pass `Before: null`. The new row's id is not known until it is saved, so save twice inside one explicit transaction:

```csharp
await using var transaction = await unitOfWork.BeginTransactionAsync(IsolationLevel.Snapshot, cancellationToken);
await repository.AddAsync(entity, cancellationToken);
await unitOfWork.SaveChangesAsync(cancellationToken);            // assigns entity.Id
await auditLogService.LogAsync(
    new AuditLogRequest<HallSnapshot>("Hall", entity.Id.ToString(), "HALL_CREATED", null, HallSnapshot.From(entity)),
    cancellationToken
);
await unitOfWork.SaveChangesAsync(cancellationToken);
await transaction.CommitAsync(cancellationToken);
```

**Delete.** Take the snapshot before deleting and pass `After: null`.

**An action with no data change** (for example "license regenerated"). Use a small snapshot that captures the outcome, such as the old and new document ids, so before and after differ.

**Several records in one action.** Call `LogAsync` once per record before the single save. All rows commit together.

**Background jobs.** Outside an HTTP request there is no current user, so the actor columns stay null. Say what triggered the action in `Notes`.

## Rules that keep the log trustworthy

- **Do not call `SaveChangesAsync` between the mutation and `LogAsync`.** That would commit the change without its audit row.
- **Do not use `UserManager.Set*Async`, `UpdateAsync` or similar helpers in an audited handler.** They save immediately. Change the tracked entity directly instead (see `UpdateLogin` in the reference handler).
- **Do not wrap `LogAsync` in a try/catch that swallows the error.** If the audit row cannot be written, the business change must fail too.
- **Never update or delete audit rows.** The repository is read-only by design; do not add write methods to it or expose the entity through `GenericController`.
- **Do not add columns named `CreationDate`, `CreationUserId`, `LastUpdateDate`, `LastUpdateUserId` or `IsActive` to `AuditLog`.** `EServiceChangesInterceptor` stamps and soft-deletes by those names.
- **Do not add foreign keys from `AuditLog` to other tables.** Rows must outlive the records they describe.

## Reading the log

Both endpoints require the Admin role, because snapshots contain personal data.

| Endpoint | Purpose |
|---|---|
| `POST api/audit-logs/paging?pageNumber=1&pageSize=10` | Paged list, newest first |
| `GET api/audit-logs/{id}` | One entry |

The paging body accepts any combination of these filters:

```json
{
  "entityType": "UserProfile",
  "entityId": "1042",
  "action": "EXTERNAL_ACCOUNT_DATA_UPDATED",
  "module": "Accounts",
  "referenceNumber": "1012345678",
  "actorProfileId": 7,
  "actorUserId": null,
  "fromDate": "2026-10-01",
  "toDate": "2026-10-31"
}
```

Text filters match exactly. `fromDate` and `toDate` are inclusive days in UTC.

To show one record's history inside a feature screen, add a query in your own module that calls `IAuditLogRepository.GetAuditLogsAsync` with `EntityType` and `EntityId` fixed, and put your feature's own role restriction on that endpoint. Return only what that screen's users are allowed to see.

There is no audit-log screen in the internal portal yet.

## Frontend side (internal portal)

The frontend never writes audit rows. It only needs to:

1. Collect the attachment with `<app-file-upload formControlName="attachments" [autoUpload]="true" [multiple]="false">`. The control's value is a `string[]` of file ids; send the first one as `attachmentDocId`.
2. Send only the properties the backend model declares. The API rejects unknown members.
3. Translate the error keys the handler can return (`NO_CHANGES_DETECTED`, `ATTACHMENT_IS_REQUIRED`, …) under `COMMON` in `public/assets/i18n/en.json` and `ar.json`.

`src/features/employees/pages/update-account-data/` is the reference page.

## Verifying your change

1. `dotnet build eservice-backend.sln` and `dotnet test eservice.tests`.
2. Perform the action, then check the row:
   ```sql
   SELECT TOP 5 * FROM [Audit].[AuditLog] WHERE Action = 'HALL_UPDATED' ORDER BY Id DESC;
   ```
   Confirm the actor columns, `ChangedFields`, `AttachmentDocId`, and that `BeforeJson` and `AfterJson` hold what an auditor would need.
3. Repeat the action with identical data and confirm no new row appears.
4. Force a failure after the mutation (for example a duplicate value) and confirm neither the change nor an audit row was saved.

## Checklist

- [ ] Snapshot DTO is flat, has no secrets, and sorts its collections.
- [ ] `EntityType`, `Action`, `Module` are constants and the action is in the registry below.
- [ ] "Before" snapshot is taken before any mutation.
- [ ] `LogAsync` is called before the single `SaveChangesAsync`, inside the handler's transaction.
- [ ] The `false` return (no change) is handled deliberately.
- [ ] A mandatory attachment is validated in the handler.
- [ ] No helper that saves on its own is used in the handler.
- [ ] New error keys are added to `ErrorMessages.cs` (constant and `DefaultTexts`) and translated in both frontends that can receive them.
- [ ] The BRD for the service describes the new audited action.

## Action code registry

Add a row whenever a feature starts writing to the audit log.

| Action | EntityType | Module | Written by | Attachment |
|---|---|---|---|---|
| `EXTERNAL_ACCOUNT_DATA_UPDATED` | `UserProfile` | `Accounts` | `UpdateExternalAccountDataHandler` | Mandatory |
