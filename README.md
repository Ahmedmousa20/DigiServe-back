# E-Service Back

The ASP.NET Core Web API for SCEGA event licensing. It serves the external applicant portal and internal staff portal, stores applications in SQL Server, and coordinates review and decision workflows through Flowable BPM.

## Functional scope

| Area | Features |
| --- | --- |
| Licensing | Exhibitions, meetings, workshops, lectures, gatherings, internships, seminars, conferences, forums, and related visa attestation. Supports new, modification, and cancellation requests |
| Request processing | Drafts and submissions, request numbering, inboxes, role-based decisions, review notes, action logs, history, and service calendars |
| Accounts and administration | Internal and external authentication, linked organizations and individuals, user and role management, lookups, economic classifications, settings, and privileges |
| Documents and payments | Attachments and file metadata, QR-linked license PDFs and verification, registration and service invoices, Tahseel/SADAD payment integration |
| Notifications and integrations | SignalR notifications and Nafath sign-in events, email and SMS, Ministry of Commerce and Tourism lookups, and portal file and event integration |
| Operations | Admin reports, scheduled reporting and reminders, audit history, exception handling, and a health endpoint |

## Technical architecture

| Project | Responsibility |
| --- | --- |
| `eservice.api` | .NET 9 Web API, controllers, Identity and JWT-cookie authentication, authorization, CORS, rate limiting, OpenAPI, and middleware |
| `eservice.application` | MediatR CQRS, domain-specific and generic CRUD handlers, FluentValidation, AutoMapper, Quartz jobs, SignalR hubs, and license templates |
| `eservice.core` | Domain entities, transfer models, filters, errors, and the `ApiResponse<T>` envelope |
| `eservice.infrastructure` | EF Core 9 SQL Server context, entity mappings, repositories, unit of work, and persistence audit data |
| `eservice.flowable` | Flowable REST client, BPMN definitions, and workflow contracts |
| `eservice.integration` | External identity, payment, messaging, and government service adapters |
| `eservice.migrations` | Separate EF design-time project with schema migrations, reference data, SQL objects, and scheduler schema |
| `eservice.tests` | xUnit tests for API contracts, EF registration, and request regressions |
| `eservice.cronjobs` | Project placeholder. Job implementations are in `eservice.application/CronJobs/` |

A controller sends a command or query through MediatR. The handler applies business rules and writes through EF Core or delegates workflow actions to Flowable. Flowable callbacks update application state for new, modification, cancellation, and visa workflows. Quartz persists scheduled work in SQL Server. The notifications and Nafath hubs are at `/api/notificationhub` and `/api/login-hub`. API failures carry stable error keys for the portals to localize, and bilingual records commonly use paired `Ar` and `En` fields.

## Local setup

Use the .NET 9 SDK selected by [global.json](global.json), a SQL Server database for development, and Flowable REST 6.8.1 with JDK 17 if you are exercising request workflows. The [local Flowable guide](docs/flowable-local-windows.md) covers starting Flowable on port 8081 with an embedded H2 database. The application's SQL Server database and Flowable's database are separate.

1. Supply the local database connection in `ConnectionStrings__myConnection`. Configure `Cors:AllowedOrigins` for the external and internal portal origins, typically `http://localhost:8002` and `http://localhost:8003`. If you are using isolated portal environments, configure their cookie domain and prefix as well.
2. Configure development RSA signing material under `eservice.api/AuthenticationKeys/`. Supply `private_key.pem` securely for the environment and keep a corresponding public key where your hosting setup requires it. Configure third-party endpoints and credentials only for integrations under test.
3. Set `FlowableConfiguration__BaseUrl`, `FlowableConfiguration__Username`, and `FlowableConfiguration__Password` for the local engine. Deploy the matching BPMN definitions with callbacks that can reach your local API.

```powershell
dotnet tool restore
dotnet build eservice-backend.sln
dotnet test eservice.tests/eservice.tests.csproj

$env:FlowableConfiguration__BaseUrl = "http://localhost:8081/flowable-rest/service/"
dotnet run --project eservice.api/eservice.Webapi.csproj --launch-profile http -- --urls "http://localhost:5000"
```

The `http` launch profile sets `ASPNETCORE_ENVIRONMENT=Development`. Open [Swagger](http://localhost:5000/swagger) or check [the API health endpoint](http://localhost:5000/api/healthcheck). Swagger is available in Development, Staging, and Testing. Confirm database and workflow integration by submitting a test request in the external portal and reviewing it in the internal portal.

### Smoke-test Flowable

Run from the repository root after the API and Flowable are running.

```powershell
.\scripts\flowable-smoke-test.ps1 -Deploy -FlowablePort 8081 -ApiPort 5000
```

`-Deploy` rewrites callback URLs in local copies of the four development BPMN definitions and deploys a new definition version. For a smoke test against an existing local deployment, omit `-Deploy`. Keep the API port and callback target in sync. Existing Flowable instances retain the callback URL from their definition version. The [smoke-test guide](docs/flowable-local-windows.md) covers options for authentication and exercising decision callbacks on test data.

## Database migrations

The API and migrations are built independently. Debug solution builds skip the migrations project. Release builds include it. The API does not apply migrations at startup. Set `ConnectionStrings__myConnection` to the intended database before running any EF command that accesses it.

```powershell
dotnet ef migrations list -p eservice.migrations -s eservice.migrations
dotnet ef migrations add <Name> -p eservice.migrations -s eservice.migrations -o Migrations/Tables
dotnet ef database update -p eservice.migrations -s eservice.migrations
dotnet ef migrations script -p eservice.migrations -s eservice.migrations -o out.sql --idempotent
```

Keep historical migrations at their existing paths. They include seeds, stored procedures, functions, triggers, and the Quartz schema. Add new EF entity configurations explicitly in `ApplicationDBContext.OnModelCreating`. [Data access and migrations](docs/architecture/data-access.md)

## Build and deploy

Publish the API as a framework-dependent release. Apply database changes separately through the migrations project.

```powershell
dotnet publish eservice.api/eservice.Webapi.csproj -c Release --no-self-contained -p:UseAppHost=false -o publish/api
```

Run with the ASP.NET Core 9 Runtime or the .NET 9 Hosting Bundle for IIS. For containers, use the repository root as the build context for `eservice.api/Dockerfile`. Supply environment-specific configuration and signing material through the hosting environment, configure portal CORS and cookie settings, provide the wkhtmltopdf native dependencies used by license rendering, and deploy the corresponding BPMN definitions. Verify the health endpoint and a complete request decision against the deployed environment. [Deployment guide](scripts/backend/deploy.md)

## Developer guide

- [Architecture and request routing](docs/architecture/overview.md)
- [Request lifecycle and Flowable callbacks](docs/architecture/request-lifecycle.md)
- [External integrations and configuration](docs/architecture/integrations.md)
- [Audit log](docs/architecture/audit-log.md)
- [Adding a backend feature](docs/architecture/adding-a-feature.md)
- [Flowable definitions and documentation](eservice.flowable/Documentation/)

The companion repositories are `eservice-internal` for staff and `eservice-external` for applicants. Both use cookie-authenticated requests to the API and provide Arabic and English interfaces.
