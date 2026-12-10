# CI, pre-commit hooks and secret handling

What runs automatically on this repo, what a developer has to install once, and the
security debt that is still outstanding.

Written 2026-09-30 against `dev` at `32edac48`.

---

## 1. One-time setup for each developer

```bash
dotnet tool restore     # installs husky and dotnet-ef from .config/dotnet-tools.json
dotnet husky install    # points core.hooksPath at .husky/
```

Both are safe to re-run. Without the second command the hooks simply do not fire, so if
a teammate says "CI caught something my machine didn't", that is the first thing to
check.

### What the hooks do

| Hook | Check | Matches the CI job |
|---|---|---|
| `pre-commit` | Refuses staged `.pem`, `.pfx`, `.key`, `.cer`, `.p12`, `.jks`, `.env` | secret scan step |
| `pre-commit` | `dotnet format whitespace` on staged `.cs` files, then re-stages them | `dotnet format whitespace (changed files only)` step |
| `commit-msg` | Rejects messages that say nothing (`fixing bugs`, `SS-3581`, `merge`, under 12 chars) | — |

`git commit --no-verify` skips them. That is deliberate: hooks shorten the feedback
loop, the pull request is where things are actually enforced.

---

## 2. What CI runs

> **2026-10-12: the GitHub Actions workflows were removed** (`ci.yml`, `pr-hygiene.yml`
> and `.gitleaks.toml`) to stop spending runner minutes; CI/CD will be revisited later.
> The rest of this section describes the last version that ran and is kept as the
> starting point for that work. The pre-commit hooks in section 1 still apply.

Design goal: **spend as few runner minutes as possible per PR.** One Linux job, one
checkout, and every expensive step is skipped when the PR cannot have affected it.

`.github/workflows/ci.yml` on every PR into `dev` or `production` (and on demand via
*Run workflow*), as a single job `build, test & analyze` on `ubuntu-latest`:

| Step | Runs when | What it does |
|---|---|---|
| Classify changed files | always | diffs the PR against its base and decides which of the steps below are needed |
| Secret scan | always | gitleaks over **only the commits this PR adds**; `.gitleaks.toml` allowlists `eservice.api/appsettings*.json` and the `keyValue:` / `PasswordHash =` seed values in migration files |
| Restore, build, test | any non-docs file changed | `dotnet build` in **Debug** (the migrations project is excluded there, ~4x faster) then `dotnet test` |
| `dotnet format whitespace` | any `.cs` file changed | only the changed files, in `--folder` mode so the solution is never loaded |
| EF model matches migrations | `eservice.core/`, `eservice.infrastructure/` or `eservice.migrations/` changed | switches the build to **Release** so `eservice.migrations` compiles, then `dotnet ef migrations has-pending-model-changes` |

So a docs-only PR costs about one billed minute, an ordinary application-layer PR a
Debug build, and only entity/configuration/migration PRs pay for compiling the 330
migrations. A new push cancels the previous run of the same branch.

`.github/workflows/pr-hygiene.yml` on `opened`, `edited` and `reopened` only (not on
pushes: nothing it checks changes on a push), with no checkout, so it finishes in
seconds. **All checks are case-insensitive.**

- PR targets `dev` (or `production`, which is noted but allowed) — error otherwise
- Branch name matches `<type>/<description>`, where type is one of `feat`, `feature`,
  `fix`, `bugfix`, `hotfix`, `chore`, `refactor`, `docs`, `perf`, `test`, `ci`, `build`,
  `style`, `revert`, `edit` — error otherwise. `dev` and `release/*` are exempt.
- PR title follows Conventional Commits, `<type>(<scope>): <description>`, optionally
  prefixed with a ticket (`SS-1234 ` or `[SS-1234] `) — error otherwise. It becomes the
  squash-merge commit message.
- Warning only: no `SS-XXXX` ticket id in the branch name or title.

### Why the build runs on Linux

`eservice.api/Extensions/ServiceCollection/RateLimitExtensions.cs:51` configures
`IISServerOptions`, from `Microsoft.AspNetCore.Server.IIS`. An earlier version of this
document claimed that assembly ships only on Windows and moved the build to
`windows-latest`, which bills at **2x** the Linux minute rate.

That was wrong for the SDK GitHub installs. `Microsoft.AspNetCore.App.Ref` is one
platform-neutral NuGet package and its `Microsoft.AspNetCore.Server.IIS.dll` (120 KB)
contains the type, so the official Microsoft SDK compiles this project on Linux. What
*does* fail is Ubuntu's **source-built** SDK from `apt` (`dotnet-sdk-9.0` under
`/usr/lib/dotnet`): source-build strips the Windows-only IIS server and leaves a 9 KB
stub, so `dotnet build` there stops with `CS0246: IISServerOptions`. If you hit that
locally on Linux or WSL, install the SDK from `dot.net` instead of `apt`.

`eservice.api/Dockerfile` uses the official `mcr.microsoft.com/dotnet/sdk:9.0` image,
so it is not affected either.

### Why the migrations project is built only when it can have changed

`eservice.migrations` holds 330 migrations and ~96% of the solution's C#; it is the
reason a clean Release build takes ~8 minutes and a Debug build ~2. The EF model is
derived from `eservice.core` (entities) and `eservice.infrastructure` (configurations,
`ApplicationDBContext`) only, and the snapshot it is compared against lives in
`eservice.migrations`. A PR that touches none of those three directories cannot make the
model and the snapshot drift, so for it the Release build and the
`has-pending-model-changes` check are skipped. `Directory.Build.props`, `global.json` and
`.config/dotnet-tools.json` also trigger the check, because they change how everything
compiles.

### Why `secret-scan` only scans the PR's commits

The history already contains credentials (section 4). A full-history scan would fail
every pull request, and a gate that is always red is a gate everyone learns to ignore.
Scanning `base..head` means new secrets are blocked while the existing debt is tracked
separately.

### Why `dotnet format whitespace` and not `dotnet format`

Plain `dotnet format` also runs the *style* phase, which tries to apply the `IDE0130`
fix for namespaces that do not match their folder. That fix relocates documents, and
`MSBuildWorkspace` cannot do that, so the whole run aborts with:

```
Unhandled exception: System.NotSupportedException: Changing document properties is not supported
```

Namespaces deliberately do not track folders here (`core.Models` lives in
`eservice.core/`, and the misspelled folder names are load-bearing), so `IDE0130` is set
to `none` in `.editorconfig` and the formatter is limited to the whitespace phase.

Two related `.editorconfig` settings were also unset, for the same reason — the value
declared did not match the repository and made `dotnet format` fail on files nobody had
touched:

| Setting | Why it was unset |
|---|---|
| `end_of_line = lf` | `.gitattributes` is `* text=auto`, so Windows working copies are CRLF. Every existing file reported `ENDOFLINE`. Git owns line endings. |
| `charset = utf-8` | 728 of 3,158 `.cs` files carry a UTF-8 BOM, 498 of them EF-generated migrations — and EF keeps writing it. Every new migration reported `CHARSET`. |

---

## 3. The quality ratchet

`dotnet build -c Release` on 2026-09-30 produced **14,116 warnings**, so
`TreatWarningsAsErrors` is not usable: it would leave the build permanently red. Instead
`.editorconfig` promotes individual diagnostics to `error` once their count is zero.

Currently errors: `IDE0005`, `IDE0065` (pre-existing), `CS4014`, `CS8073`.

After the changes on this branch a clean `dotnet build -c Release` reports **14,144**
warnings and the one pre-existing `CS0246`. The rise from 14,116 comes from newly
enabling `CA2100` (18 findings) and `CA5394` (18 findings). Silencing `IDE0130` changed
nothing here — it reports through `dotnet format`, not through the build. No existing
warning was suppressed to make a gate pass.

The largest warning contributors, for whoever picks up the next batch:

| Count | Rule | |
|---|---|---|
| 6,386 | `IDE0008` | use explicit type instead of `var` |
| 3,606 | `CS8618` | non-nullable field uninitialised |
| 2,502 | `CS8602` | dereference of a possibly-null reference |
| 1,854 | `IDE1006` | naming rule violation |
| 1,242 | `CS8629` | nullable value type may be null |
| 1,058 | `IDE0055` | formatting |

**`IDE0008` alone is 45% of the total** and comes from
`csharp_style_var_elsewhere = false` in `.editorconfig`, which disagrees with how most
of this codebase is written. Until the team decides whether to change the preference or
change the code, the warning count is not a useful signal. This was left as-is because
it is a style decision, not a defect.

To promote a rule:

```bash
dotnet build eservice-backend.sln -c Release 2>&1 | grep -c "warning CS8602"
# zero? add dotnet_diagnostic.CS8602.severity = error to .editorconfig
```

---

## 4. Outstanding security items

These need a person with access to the deployment environments. Nothing here was changed
automatically, because redacting a secret without rotating it provides no protection, and
rotating a live signing key invalidates every session.

### 4a. Committed credentials — rotate, then redact

`appsettings.json`, `appsettings.Development.json`, `appsettings.Staging.json` and
`appsettings.Production.json` are all tracked and all contain `Password` and `Key`
values. Everyone who has ever cloned the repo has them.

Order of operations:

1. **Rotate first**: change the SQL logins, the integration credentials (Nafath, SMS,
   Tahseel/SADAD, Ministry of Commerce/Tourism) and the email account.
2. Set the new values as environment variables in each environment.
   ASP.NET Core's default configuration already reads them, with `__` for nesting and
   environment variables taking precedence over the JSON files:
   ```
   ConnectionStrings__myConnection=...
   FlowableConfiguration__Password=...
   ```
3. Replace the values in the JSON files with empty strings, keeping the keys so the
   shape stays documented.
4. Add an `appsettings.Local.json` (already git-ignored) for per-developer overrides.

Redacting before step 2 breaks every environment on merge.

Until step 3 is done these files keep being updated in ordinary commits, so
`.gitleaks.toml` allowlists `eservice.api/appsettings*.json` in the CI secret scan.
**Remove that allowlist entry as part of step 3**, otherwise a real credential pasted
into a config file later would go unnoticed.

### 4b. JWT signing keys in the repository

`eservice.api/AuthenticationKeys/private_key.pem` is the **live RSA private key** that
signs every access token. It is tracked, so anyone with repo access — past or present —
can mint a valid token for any user.

`SigningAudienceCertificate` reads it from `ContentRootPath/AuthenticationKeys/`, so:

- `eservice.api/AuthenticationKeys/*.pem` — **live**. Rotate the keypair, deliver it to
  each environment as a mounted secret or from Key Vault, then untrack it.
- `eservice.api/wwwroot/AuthenticationKeys/{private,public}_key.pem` — **an unused
  duplicate**. Nothing in the codebase references it. It is not reachable over HTTP
  (`UseStaticFiles` is on, but `ServeUnknownFileTypes` is not set, so `.pem` returns
  404). Delete it:
  ```bash
  git rm "eservice.api/wwwroot/AuthenticationKeys/private_key.pem" \
         "eservice.api/wwwroot/AuthenticationKeys/public_key.pem"
  ```
  `eservice.api/wwwroot/AuthenticationKeys/NAFATH APP test.cer` is also unreferenced;
  confirm before removing it.

Rotating the keypair signs out every logged-in user, so it needs a deployment window.

`*.pem`, `*.key`, `*.p12`, `*.jks`, `.env` are now in `.gitignore`, and the pre-commit
hook refuses them — but neither affects files that are **already** tracked.

### 4c. Passwords generated with a non-cryptographic RNG

Enabling `CA5394` surfaced 18 findings. Two are real:

- `eservice.application/Common/Password/PasswordGenerator.cs:59` — `new Random()`
- `eservice.application/Constansts/Constants.cs:84` — `new Random()`, and the result ends
  with `DateTime.Now.Ticks.ToString().Substring(0, 10)`, whose leading digits barely
  change between calls, so a large part of each password is predictable.

These generate passwords that are **emailed to real users**:
`externalAuthService.cs:363` (Nafath login flow) and
`AddInternalUserProfileHandler.cs:121` (internal user creation).

`System.Random` is seeded from the clock and is not cryptographically secure, so a
generated password is guessable by anyone who can estimate when the account was created.
Replace both with `RandomNumberGenerator.GetString(...)` or
`RandomNumberGenerator.GetInt32(...)`.

### 4d. SQL built as strings

`CA5394`'s sibling `CA2100` reports 18 findings, all in
`eservice.application/Helper/ConnectionSP/ConnectionSP.cs` — `SqlCommand.CommandText`
assigned from a string in `ExcuteStoreProcedure`, `ExcuteStoreProcedureReturnOne` and
`ExcuteStoreProcedureReturnThree`. Confirm each call site passes a fixed procedure name
and parameters rather than interpolated user input.

Both rules are set to `warning`, not `error`, so they are visible and countable without
blocking the build. Promote them once the counts reach zero.

### 4e. Leftover scaffolding

`eservice.api/Controllers/WeatherForecastController.cs` is the `dotnet new webapi`
template controller and is still present.

---

## 5. GitHub settings that are not in this repo

Workflows cannot configure themselves. These are manual, in repository and organization
settings.

### Rulesets — Settings > Rules > Rulesets

Target `dev` and `production`:

- Require a pull request before merging; **1 approval** on `dev`, **2** on `production`
- Dismiss stale approvals when new commits are pushed
- Require conversation resolution before merging
- Require review from Code Owners
- Require status checks: `build, test & analyze`, `branch, title & target`
- Require branches to be up to date before merging
- Block force pushes, restrict deletions, require linear history

Add the status checks only **after** a few PRs have shown them passing. A gate that
fails for reasons unrelated to the change teaches people to bypass it.

### Repository settings

- **Allow squash merging only**, with the commit message defaulting to the PR title.
  This is what makes `pr-hygiene.yml`'s title check worth having.
- Enable "Automatically delete head branches".
- Set the default branch to `dev`.

### Organization settings

- Base permission **Read**; grant Write through teams
- Admin for one or two people
- Require 2FA
- Default `GITHUB_TOKEN` permissions: read-only
- Disable "Allow GitHub Actions to create and approve pull requests"

### Teams referenced by CODEOWNERS

`.github/CODEOWNERS` references teams that **do not exist yet**. GitHub silently ignores
rules naming an unknown team, so create these (or replace them with individual
usernames) before turning on the Code Owners rule:

`backend-maintainers`, `backend-architects`, `backend-db`, `backend-workflow`,
`backend-integrations`, `frontend-leads`, `devops`

### Housekeeping

`origin` currently carries branches that predate the naming convention:
`dev-kareem`, `dev-tttttttttt`, `gohary-calender-bugs`, `gohary-high-bugs`,
`services-calender`, `dev-calender`, `testing`, `testing-angular`, `testing-deploy`,
`fix/fix-bugs`. Merge or delete them, so the convention starts from a clean list.

---

## 6. Tests

`eservice.tests` is the first test project in the solution. 13 tests, no database
required. They deliberately cover the failure modes that this codebase's compiler cannot
catch:

| Test | Guards against |
|---|---|
| `ApiResponseTests` | the response envelope both frontends parse |
| `ErrorKeyContractTests` | blank, duplicated or mixed-case error keys — the keys are the API contract |
| `EntityConfigurationRegistrationTests` | an `IEntityTypeConfiguration` written but never registered in `OnModelCreating`, which compiles and then silently does nothing |

`ErrorKeyContractTests` holds a `GrandfatheredKeys` list of 15 keys that already break
the casing convention (`AUTH_Email_EXISTS`, `FKRequestId_is_required`, ...). New keys
must be `UPPER_SNAKE_CASE`; the existing ones are frozen because renaming them is a
breaking change for both frontends. A companion test fails if an entry in that list is
no longer needed, so the list can only shrink.

```bash
dotnet test eservice.tests/eservice.tests.csproj
```
