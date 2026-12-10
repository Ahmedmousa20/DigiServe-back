# Request Lifecycle & Flowable Workflow

Every applicant service request (new / modification / cancellation / visa attestation) is driven by a BPMN process running on an **external Flowable engine**. The API starts processes, completes tasks and fires messages; Flowable calls webhooks back into the API to update state.

Primary reference docs (kept next to the BPMN files): `eservice.flowable/Documentation/`
- `ApplicantWorkflowREADME.md` — swimlanes, outcomes, routing, variables, assignment rules
- `WebhookREADME.md` — every webhook Flowable POSTs back + payload shape
- `ApplicantWorkflowScriptsREADME.md` — the `setReturnAssignee` Groovy script task
- `{Development,Testing,Production}/*.bpmn20.xml` — 4 process definitions per env: `applicant-new-request`, `applicant-modification-request`, `applicant-cancellation-request`, `applicant-visa-request`

## Outbound: API → Flowable

- `IFlowableClient` (`eservice.flowable/Client/FlowableClient.cs`) — typed HttpClient over the Flowable REST API (start process, complete/assign task, query executions, get/update variables). Configured in `eservice.api/Extensions/ServiceCollection/FlowabelExtensions.cs` with Basic auth from config section **`FlowableConfiguration`** (`BaseUrl`, `Username`, `Password`, process keys `New`/`Cancellation`/`Modification`/`Visa`).
- `IWorkflowService` (`eservice.flowable/Service/WorkflowService.cs`) — business-facing operations, registered by `FlowableDependencies.RegisterFlowable()`:
  - `StartApplicantRequestAsync` — picks process key from `RequestProcessType`, builds start variables via `StartProcessRequestModel`. Called by service create handlers (e.g. `Modules/services/Cancellation/Commend/Create/CreateCancellationHandler.cs`, Exhibition/Commercial create handlers).
  - `PickByProcessInstanceIdAsync` / `AssignTaskToAsync` — employee picks/assigns an inbox request.
  - `TakeDecicionByProcessInstanceIdAsync` / `CompleteApprovalTaskAsync` — approve/reject/return with `decision`, `forcedReviewLevel`, role variables.
  - `FireMessageAsync` — resumes the process on applicant update, civil-defense document attach, invoice payment.
- Process variable names: `eservice.flowable/Helpers/FlowableConstants.Variables` (requestNumber, applicationInboxId, decision, currentAssigneeUserId/Role, returnedForModification, requiredPaymentOnCreate, …).

## Inbound: Flowable → API

`eservice.api/Controllers/Integration/FlowableController.cs`, route `api/flowable` (target URL in BPMN: `http://eservice.Webapi:8080/api/flowable/callback`):

- `new/callback`, `modification/callback`, `cancellation/callback`, `visa/callback` — dispatch `Update*ApplicationInboxRequestCommand` (MediatR) to update inbox status + assignment.
- Manual/ops endpoints: `start`, `task/{id}/complete`, `task/{id}/pick/{userId}`, `{pid}/applicant-updated`, `{pid}/civil-defense-attached`.
- Webhook kinds (see `WebhookREADME.md`): pick (employee/manager/general), approve, reject, return, citizen-updated notify, waiting-payment, payment-received.

## Typical flow (non-government new request)

1. Applicant submits → create handler persists entities, `StartApplicantRequestAsync` starts the BPMN instance.
2. License employee picks (`PickApplicationInboxRequestHandler` → `PickByProcessInstanceIdAsync`); Flowable pick-webhook updates inbox status.
3. Decision at each review level (`TakeDecisionHandler`); return-for-modification loops back to the applicant via message events.
4. On approval: government requests finish; non-government get a SADAD/Tahseel invoice (waiting-payment webhook) and finish on `paymentReceivedWebhook` after `PayInvoiceForApplicationInboxRequestHandler` fires the payment message.
5. License PDF is generated from Ar/En HTML templates (`Templates/Sevices Templates/...`) via DinkToPdf; QR code via QRCoder.

## Side effects on status changes

- **Quartz one-shot jobs** (`eservice.application/CronJobs/ApplicationInboxRequests/Jobs/`): a job per status (Approved, Rejected, Picked, FeesPaid, PendingForInvoicePayment, ReturnedForModification, Resubmitted, CivilDefenseAttached, …) scheduled programmatically via its static `StartTrigger`; each resolves `IMediator` in a scope and sends a command (typically notifications/emails/SMS).
- **SignalR** notifications via `NotificationService` to applicant profile groups and internal role groups; audited in `NotificationAudit`.
- **RequestActionLog** entities record the audit trail of actions per request.
