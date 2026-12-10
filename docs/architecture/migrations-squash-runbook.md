# Runbook: squashing the EF Core migration history

**Status:** not executed. This is a plan, written so the decision can be made with the
real costs visible. Read [§ Should you do this at all](#should-you-do-this-at-all) first —
for this repository the answer is "probably not yet".

**Context:** the migration history is the single largest input to build time. Numbers and
the alternative that has already been applied are in
[§ What has already been done](#what-has-already-been-done).

---

## The problem

| | lines | share |
|---|---:|---:|
| Hand-written application code | 171,215 | 3.4% |
| EF migrations | 4,824,767 | **96.6%** |
| └ of which `*.Designer.cs` snapshots | 4,752,345 | 95.1% |

`ApplicationDBContext` maps **490 entities**, so each `*.Designer.cs` is a complete
~26,000-line snapshot of the whole model, and there are **328** of them (185 MB on disk).
Every new migration adds another full snapshot. The cost grows with the number of
migrations, not with the size of the change.

Measured clean solution builds on `/mnt/d` (WSL):

| Configuration | Wall |
|---|---:|
| Original | 7m 53s |
| Analyzers/XML docs CI-only | 7m 28s |
| **Migrations not compiled** | **1m 32s** |

## What has already been done

Commit `b1364ebe` moved the migrations into their own project, `eservice.migrations`,
which is excluded from the Debug solution configuration and is not referenced by
`eservice.api` (nothing calls `Migrate()` at startup, so the running application never
needs it). Clean Debug build went **7m 53s → 1m 53s** without deleting any history.

**That recovers most of the win at a fraction of the risk.** A squash is now only worth
doing for the remaining benefits:

- Release/CI builds, which still compile the migrations project.
- Repository size: 185 MB of generated C#, and the clone/checkout cost that implies.
- Stopping the ~26k-line-per-migration growth permanently.

## Should you do this at all

Three conditions must hold. **The third currently does not.**

1. **Every environment is at the latest migration.** The squash replaces history with a
   single baseline; an environment that lags cannot be caught up afterwards, because the
   intermediate migrations no longer exist.

2. **A deliberate freeze window.** No migration may be added between generating the
   baseline and reconciling every database.

3. **The baseline must reproduce the schema completely — and here it would not.**
   `dotnet ef migrations add` generates a migration by diffing the **EF model**. Anything
   applied imperatively inside a migration body is invisible to it and would be silently
   dropped from the baseline:

   | What | Where | Captured by a model-generated baseline? |
   |---|---|---|
   | Tables, columns, keys, indexes | model | yes |
   | `HasData` seeds (36 in the snapshot) | model | yes |
   | `InsertData` / `UpdateData` seeds | 37 + 10 migration files | **no** |
   | Scalar function `SplitString` | `20250522122008_SplitString.cs` | **no** |
   | `Sp_Status` | `20250325101529_Sp_Status.cs` | **no** |
   | `SP_UserProfile` | `20251016103035_SP_UserProfile.cs` | **no** |
   | `SP_InternalUserProfile` | `20251021121222_SP_InternalUserProfile.cs` | **no** |
   | 3 Informative-Modification triggers | `20251229144501/144736/144931_*.cs` | **no** |
   | Data fix-up | `20260709085049_Capabilities…_To_SubLookup.cs` | **no** |

   A database created from a naive baseline would come up with the right tables and no
   stored procedures, functions or triggers, and with only the `HasData` subset of the
   reference data. This breaks **new** environments and CI databases, not existing ones,
   which is exactly the kind of failure that surfaces late.

   Handling it means hand-writing a companion migration that re-applies the eight raw-SQL
   objects, and reconciling which `InsertData` rows are not already covered by `HasData`.
   That is the real work in this squash, and it is manual.

## Procedure

Do not start until all three conditions above hold.

### 1. Confirm every environment is current

Against **each** database (local, dev, staging, production):

```sql
SELECT TOP 5 MigrationId FROM __EFMigrationsHistory ORDER BY MigrationId DESC;
```

Every one must report `20260927074421_fixServicePriceSeed` (the current head). Record the
results — this is the evidence the squash is safe.

### 2. Capture the current schema as a reference

```bash
dotnet ef migrations script \
  -p eservice.migrations -s eservice.migrations \
  -o /tmp/before-squash.sql --idempotent
```

Keep this. It is how you verify the baseline later, and the fallback if you need to
rebuild an environment mid-flight.

### 3. Generate the baseline

```bash
git checkout -b chore/squash-migrations
git rm -r eservice.migrations/Migrations eservice.migrations/Migraions

dotnet ef migrations add InitialBaseline \
  -p eservice.migrations -s eservice.migrations -o Migrations/Tables
```

### 4. Re-add everything the model does not carry

Hand-write a second migration restoring the eight raw-SQL objects listed above, copying
the `migrationBuilder.Sql(...)` bodies out of the deleted files (recover them with
`git show chore/ci-foundation:<path>`):

```bash
dotnet ef migrations add RestoreSqlObjects \
  -p eservice.migrations -s eservice.migrations -o Migrations/StoredProcedure
```

Then diff the seed coverage and add any missing `InsertData` rows.

### 5. Verify the baseline reproduces the schema

Against a **scratch** database, not a real one:

```bash
ConnectionStrings__myConnection="<scratch db>" \
  dotnet ef database update -p eservice.migrations -s eservice.migrations
```

Then schema-compare the scratch database against a current one (SSDT, Redgate, or
`mssql-scripter`). The comparison must come back empty, **including** procedures,
functions and triggers. Do not accept "tables match" as sufficient — tables are the part
that was never at risk.

### 6. Reconcile existing databases

For every database that already has the schema, the baseline must be recorded as applied
**without running it**:

```sql
BEGIN TRANSACTION;

DELETE FROM __EFMigrationsHistory;

INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion)
VALUES ('<timestamp>_InitialBaseline',  '9.0.3'),
       ('<timestamp>_RestoreSqlObjects','9.0.3');

SELECT * FROM __EFMigrationsHistory;
-- inspect, then COMMIT or ROLLBACK
COMMIT;
```

Take a backup first. Running the baseline against a populated database instead of
inserting the row would attempt to create every table and fail partway through.

### 7. Land it

Merge during the freeze. The first `dotnet ef database update` on each environment after
the merge must be a no-op — if it tries to apply anything, step 6 was missed there.

## Rollback

Before step 7, rollback is `git checkout` — nothing has changed in any database except the
history-table rows from step 6, which the recorded `__EFMigrationsHistory` contents let you
restore.

After step 7, rollback means reverting the merge, which brings the old migration files
back, and restoring each `__EFMigrationsHistory` from the values recorded in step 1. The
schemas themselves are never modified by this procedure, which is what makes it
recoverable at all.

## Open question for the team

Is a fresh database ever built from migrations — CI integration tests, a new environment,
onboarding? If yes, the raw-SQL gap in § 3 is a correctness problem and the companion
migration is mandatory. If every database is only ever restored from a backup of an
existing one, the gap is latent, and the squash is correspondingly less urgent and less
dangerous. Answer this before committing to the work.
