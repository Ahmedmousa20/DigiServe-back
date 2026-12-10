# Application number duplicates under concurrent requests

## The problem

Creating a request (Workshop, Lecture, Seminar, ...) failed under load with:

```
DbUpdateException -> Cannot insert duplicate key row in object 'Services.ApplicationInboxRequest'
with unique index 'IX_ApplicationInboxRequest_ApplicationNumber'. The duplicate key value is (MW2026-702260).
```

Root cause: a read-then-increment race. Every handler did

1. `SELECT` the last application number (`GetLastApplicationNumber...Async`)
2. compute `last + 1` (`GenerateApplicationNumber`)
3. insert the new inbox row later, in `SaveChanges`

Under concurrency many requests read the same "last" number before any of them inserts, so they all compute the same
next number and only one insert survives. The rate limiter was hiding this. It affected every service that uses the
application-number strategy (all New, Modification, SaveDraft, Cancellation and VisaAttestation handlers).

## Applicable solutions

### 1. Counter table with an atomic increment (IMPLEMENTED)

A table `Services.ApplicationNumberCounter (Prefix, Year, LastSeq)` holds the last issued sequence per prefix and year.
A number is allocated with a single statement:

```sql
UPDATE [Services].[ApplicationNumberCounter]
SET @seq = LastSeq = LastSeq + 1
WHERE Prefix = @prefix AND Year = @year;
```

- Pros: correct under any concurrency, keeps the existing format `{prefix}{year}-{seq}`, yearly reset and shared prefixes
  (`MW` for Workshop/Internship/Gathering) work naturally, one cheap indexed update per request.
- Cons: a failed request leaves a gap in the sequence; needs a migration and a seed; the increment runs on its own
  connection, so it is not rolled back with the handler's transaction.
- Where: `ApplicationNumberService` / `IApplicationNumberService`, entity `ApplicationNumberCounter`, migration
  `addApplicationNumberCounter` (seeds each counter from the current max).

### 2. SQL Server `SEQUENCE` objects

One `CREATE SEQUENCE` per prefix, `NEXT VALUE FOR` to take a number.

- Pros: built into SQL Server, fastest, no row locking.
- Cons: no automatic yearly reset (needs one sequence per prefix and year, created on demand, or a scheduled reset);
  gaps on rollback or restart; EF Core cannot generate them dynamically, so more raw SQL.
- Use when: yearly reset is not required or can be handled by a yearly job.

### 3. Lock around "read last + insert" (`sp_getapplock` or `SERIALIZABLE`)

Keep the current "max + 1" logic but serialize it: take an application lock (or run the transaction at `SERIALIZABLE`)
from the read until the commit.

- Pros: smallest code change, gap-free numbers.
- Cons: every create request for that prefix is serialized for the whole handler transaction (including the workflow
  call), so throughput collapses under load; a long handler blocks everyone; deadlock risk with `SERIALIZABLE`.
- Use when: low volume and strict gap-free numbering is a hard requirement.

### 4. Retry on duplicate key

Catch the unique-index violation, regenerate the number and retry the save.

- Pros: no schema change.
- Cons: a patch, not a fix. Under 1000 parallel requests most attempts collide repeatedly (wasted work, long tails,
  eventual failures). The workflow may already have been started when the save fails (`StartWorkflowAsync`), leaving
  orphaned process instances. Needs careful cleanup of the EF change tracker between retries.
- Use when: only as a safety net on top of another solution, never alone.

### 5. Derive the number from the row's identity (insert first, number second)

Insert the inbox row first (the identity `Id` is unique by definition), then set
`ApplicationNumber = prefix + year + "-" + (Id + offset)` in the same transaction, or use a computed column.

- Pros: no counter and no race.
- Cons: numbers are no longer per-prefix or per-year (they are global), so the format and the 70000 start point change;
  needs a second update or a computed column; existing numbers cannot be preserved consistently.
- Use when: the business accepts globally increasing numbers.

### 6. Random or GUID based numbers

Generate the suffix randomly (for example a timestamp plus random digits) and rely on the unique index to catch the rare
collision.

- Pros: no shared state.
- Cons: not sequential, which does not match the current business format (`MW2026-70001`); still needs retry on collision.
- Use when: sequential numbers are not required.

### 7. Allocate numbers in a single application-level queue

Funnel number allocation through one in-memory lock or a single background worker.

- Pros: simple.
- Cons: only works with one API instance. It breaks as soon as the API is scaled out or restarted, so it does not solve
  the problem in production. Not recommended.

## Comparison

| # | Solution | Correct under load | Scales out | Keeps current format | Yearly reset | Gap-free |
|---|----------|--------------------|-----------|----------------------|--------------|----------|
| 1 | Counter table (implemented) | Yes | Yes | Yes | Yes | No |
| 2 | SQL `SEQUENCE` | Yes | Yes | Yes | Manual | No |
| 3 | Lock around read + insert | Yes | Yes | Yes | Yes | Yes |
| 4 | Retry on duplicate | Weak | Yes | Yes | Yes | Yes |
| 5 | Identity-derived | Yes | Yes | No | No | No |
| 6 | Random / GUID | Mostly | Yes | No | n/a | No |
| 7 | In-process lock | Single instance only | No | Yes | Yes | Yes |

## Why solution 1 was chosen

It is the only option that is correct under concurrency, works with multiple API instances, keeps the existing number
format, resets per year, and does not serialize request handling. The only trade-off, gaps in the sequence, also exists
in the old design (any rolled-back request already skipped its number in practice).

## Operations notes

- The migration seeds each counter from the highest existing number per prefix and year, so existing requests are not
  affected and numbers are never reused.
- To set or correct a counter manually (for example so the next `MW` number is `MW2026-75736`):

  ```sql
  UPDATE [Services].[ApplicationNumberCounter]
  SET LastSeq = 75735
  WHERE Prefix = 'MW' AND Year = 2026;
  ```

  Never set `LastSeq` lower than the highest number already in `ApplicationInboxRequest`.
- Deploy order: run the migration first, then deploy the API (all instances together, so old and new logic do not run
  side by side).
- If the counter row for a prefix and year does not exist, the service creates it from the current max (or `70000`).
- New numbers never start below the configured first sequence (`ApplicationNumberConfiguration:FirstSequence` in
  `appsettings.json`, default `70000`): if a counter holds a lower (legacy) value, the next number issued is that value.
- The `Migrate*` handlers insert caller-supplied numbers without moving the counter. If a migrated or manually inserted
  number is higher than the counter, correct the counter as shown above.
- Verify after deploy: `SELECT * FROM [Services].[ApplicationNumberCounter] ORDER BY Prefix, Year;`
