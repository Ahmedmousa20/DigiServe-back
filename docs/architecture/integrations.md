# External Integrations

All in `eservice.integration` (DI: `Integration.cs` → `RegisterIntegration()`, named HttpClients from the `IntegrationHttpClient` enum) unless noted. Config lives in `eservice.api/appsettings.{Environment}.json`; **Development has the fullest set — Staging/Production omit several sections**, so check the target environment's file before relying on a section.

| Integration | Purpose | Entry point | Config section |
|---|---|---|---|
| **Nafath** | Saudi national SSO / identity verification. Login flow: `POST api/externalAuth/nafath/code/{nationalId}` → applicant approves in Nafath app → result pushed over SignalR `NafathAuthHub` (`/api/login-hub`, group `nafath-{transactionId}`) | `Nafath/Servcie/INafathService` (folder name sic) | `NafathConfiguration` (+ legacy `Nafath` section) |
| **SMS** | OTPs + notifications | `SMS/Service/ISMSService.SendAsync(phone, content)` — registered in `eservice.application/DependencyInjection/DependencyInjection.cs`, not `Integration.cs` | `SMSConfiguration` |
| **Tahseel / SADAD** | Payment invoices for approved non-government requests | `Sadad/Tahseel/Service/ITahseelPaymentGateway.SendInvoiceAsync` — wrapped in the only Polly retry policy (`eservice.core/Resilience/Tahseel/`, linear backoff) | `TahseelConfiguration` |
| **Ministry of Commerce** | Commercial-registration (CR) lookup: basic info, status, activities; distinct error codes for no-data / invalid / inactive CR | `SaudiMinistryCommerce/ISaudiMinistryCommerceService.FetchOrganizationInformationAsync` | `SaudiMinistryCommerceConfiguration` (`YeFI-Message-Id` header) |
| **Ministry of Tourism** | Tourist-accommodation licence lookup; error codes for invalid registry / expired licence | `SaudiMinistryTourism/ISaudiMinistryTourismService.FetchOrganizationInformationAsync` | `SaudiMinistryTourismConfiguration` (`YeFI-Message-Id` header) |
| **Flowable BPM** | Workflow engine — see [request-lifecycle.md](request-lifecycle.md) | `eservice.flowable` — `IWorkflowService` / `IFlowableClient` (Basic auth) | `FlowableConfiguration` |
| **Email** | MailKit SMTP; implementation switched by environment (Staging vs Production service) | `eservice.application/Common/Email/IEmailService` | `Email` |

## Auth-related config

- `JWT` — Issuer, Audience, expirations. Tokens are RSA-signed: keys at `eservice.api/AuthenticationKeys/{private_key,public_key}.pem`, loaded by `eservice.application/Certificates/Signing*Certificate.cs`.
- Access token travels in cookie `eservice_access_token_{prefix}` (prefix from `CookiesPrefix` config via `infra/Utilities/CookiesPrefix.cs`); `JwtCookieMiddleware` promotes it to a Bearer header and silently refreshes near expiry.
- `OTP` / `OTPConfiguration`, `LOGIN`, `Cors:AllowedOrigins`, `DOMAIN`, `EnvironmentUrls`, `FileConfiguration` / `PortalFileConfiguration` (upload paths), `QR_CODE`, `Quartz`.

## Known wrinkles

- Nafath, Tahseel and Commerce configs are registered both as options **and** as plain `AddSingleton<XConfiguration>()`; the plain singletons are not populated from config. Prefer the options path (`IOptions<X>`).
- `eservice.api/Extensions/ServiceCollection/IntegrationExtensions.cs` binds the Commerce/Tahseel sections on the API side; `Integration.cs` binds the rest — a new integration needs its binding added in one of these.
- The RSA key pair is duplicated under `eservice.api/wwwroot/AuthenticationKeys/` — with static files enabled this can expose the private key; do not add secrets under `wwwroot`.
