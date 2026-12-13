# E-Service Back

Backend API for SCEGA's event licensing e-services.

Organizations that want to run a business event in Saudi Arabia, an exhibition for example, apply for a license through the external portal. SCEGA staff review the request in the internal portal, approve it, reject it, or send it back to the applicant for changes. Approved requests from non-government applicants get a SADAD invoice, and the license is issued once it's paid. After a license is issued, the applicant can request a modification or a cancellation, or ask for visa attestation for foreign participants.

Applicants sign in with Nafath. Licenses are generated as Arabic/English PDFs with a QR code for verification. Applicants and staff get notified at each step by SMS, email, and in-app notifications.

The frontends live in separate repos: `eservice-external` (applicants) and `eservice-internal` (staff).

## Tech stack

- .NET 9 Web API, SQL Server, EF Core 9
- MediatR (CQRS), FluentValidation, AutoMapper
- Flowable BPM for the review workflow (external engine, called over REST)
- Quartz.NET for background jobs, SignalR for notifications
- JWT auth (RSA-signed) stored in cookies
- Integrations: Nafath, Tahseel/SADAD, SMS, Ministry of Commerce, Ministry of Tourism

## Projects

| Project | What's in it |
| --- | --- |
| `eservice.api` | Controllers, auth, middleware, startup |
| `eservice.application` | Business logic (MediatR handlers), jobs, SignalR hubs, templates |
| `eservice.core` | Entities, DTOs, enums, exceptions |
| `eservice.infrastructure` | DbContext, EF configurations, repositories |
| `eservice.flowable` | Flowable client and BPMN files |
| `eservice.integration` | External service clients |
| `eservice.migrations` | EF migrations (separate project, see below) |
| `eservice.tests` | Unit tests |

## Running locally

You need the .NET 9 SDK, SQL Server and, if you're working on the request workflow, a local Flowable instance. See [docs/flowable-local-windows.md](docs/flowable-local-windows.md).

Set the connection string (`ConnectionStrings__myConnection`), the Flowable settings (`FlowableConfiguration__*`) and the portal origins (`Cors:AllowedOrigins`). Put the RSA keys in `eservice.api/AuthenticationKeys/`.

```powershell
dotnet tool restore
dotnet build eservice-backend.sln
dotnet run --project eservice.api/eservice.Webapi.csproj --launch-profile http
```

Swagger is at `/swagger` and the health check is at `/api/healthcheck`.

## Migrations

Migrations live in `eservice.migrations`, not in infrastructure. Always run EF against that project:

```powershell
dotnet ef migrations add <Name> -p eservice.migrations -s eservice.migrations -o Migrations/Tables
dotnet ef database update -p eservice.migrations -s eservice.migrations
```

The API doesn't run migrations on startup. Don't move or rename old migrations.

## Deployment

GitHub Actions publishes the API and uploads it over FTP to IIS:

- push to `testing` deploys to the testing server
- push to `staging` deploys to the staging server

For manual deployment, see [scripts/backend/deploy.md](scripts/backend/deploy.md).

## Contributing

Branch off `dev` with `feat/SS-XXXX-...` or `fix/SS-XXXX-...` and open the PR against `dev`.

More docs are in [docs/architecture](docs/architecture/).
