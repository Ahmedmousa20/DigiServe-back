## Webhooks Reference (What fires, when it fires, and why)

All webhooks are HTTP `POST` calls to:
`http://eservice.Webapi:8080/api/flowable/callback`
Header: `Content-Type: application/json`

They are used to notify the external business system (Inbox/status/assignment/notifications) whenever the workflow state changes.

---

### Common Payload (shared fields)
Most webhooks include some or all of these fields:

- `status` (string) → business status to show in inbox
- `decision` (string) → action taken (Approve/Reject/ReturnToApplicant/Pick) (not in all webhooks)
- `applicantUserId`
- `linkedAccountId`
- `applicantUserProfileId`
- `applicationInboxId`
- `requestNumber`
- `isGovernment`
- `lastAssigneeUserId`
- `lastAssigneeRole`
- `currentAssigneeUserId`
- `currentAssigneeRole`
- `processInstanceId`
- `serviceType`

> Notes:
> - Some webhooks omit `decision` (ex: payment/citizen notify).
> - Some webhooks omit currentAssignee fields depending on your XML.
> - All webhooks are synchronous from Flowable’s perspective: if the endpoint times out, the process step fails.

---

# A) PICK Webhooks (Claim/Take ownership)

## 1) `employeePickWebhook` — **EMPLOYEE_PICKED**
**When it fires**
- When `employeeReviewTask` is completed with `decision == 'Pick'`.

**What it sends**
- `status` computed from `lastAssigneeRole`:
  - `GenManLic` → `AwaitingGeneralManagerDecision`
  - `ManLic` → `AwaitingLicensingManagerDecision`
  - else → `AwaitingLicenseEmployeeDecision`
- includes `decision`, assignee/user/role context.

**What happens after**
- Goes to `gw_employee_pick_route` gateway and routes back to the correct review task based on `lastAssigneeRole`:
  - `GenManLic` → `generalManagerReviewTask`
  - `ManLic` → `licenseManagerReviewTask`
  - `EmpLic`/null/empty → `employeeReviewTask`

**Business meaning**
- A user “picked/claimed” the request. Status is refreshed and the request returns to the correct level.

---

## 2) `managerPickWebhook` — **MANAGER_PICKED**
**When it fires**
- When `licenseManagerReviewTask` is completed with `decision == 'Pick'`.

**What it sends**
- Same computed status logic:
  - `GenManLic` → `AwaitingGeneralManagerDecision`
  - `ManLic` → `AwaitingLicensingManagerDecision`
  - else → `AwaitingLicenseEmployeeDecision`

**What happens after**
- Routes via `gw_manager_pick_route`:
  - `GenManLic` → `generalManagerReviewTask`
  - `EmpLic` → `employeeReviewTask`
  - `ManLic`/null/empty → `licenseManagerReviewTask`

**Business meaning**
- Manager-level claim/refresh of request and correct routing.

---

## 3) `generalPickWebhook` — **GENERAL_PICKED**
**When it fires**
- When `generalManagerReviewTask` is completed with `decision == 'Pick'`.

**What it sends**
- Same computed status logic:
  - `GenManLic` → `AwaitingGeneralManagerDecision`
  - `ManLic` → `AwaitingLicensingManagerDecision`
  - else → `AwaitingLicenseEmployeeDecision`

**What happens after**
- Routes via `gw_general_pick_route`:
  - `ManLic` → `licenseManagerReviewTask`
  - `EmpLic` → `employeeReviewTask`
  - `GenManLic`/null/empty → `generalManagerReviewTask`

**Business meaning**
- GM-level claim/refresh of request and correct routing.

---

# B) APPROVE Webhooks (Move forward / finalize)

## 4) `employeeApproveWebhook` — **EMPLOYEE_APPROVED**
**When it fires**
- When `employeeReviewTask` is completed with `decision == 'Approve'`.

**What it sends**
- `status = AwaitingLicensingManagerDecision`

**What happens after**
- Routing depends on `isFinal` and `lastAssigneeRole`:
  1) If `isFinal == true OR lastAssigneeRole == 'GenManLic'` → goes to `generalApproveWebhook` (final step)
  2) If `isFinal == false AND lastAssigneeRole == 'EmpLic'` → goes to `licenseManagerReviewTask`
  3) If `isFinal == false AND lastAssigneeRole == 'ManLic'` → goes to `generalManagerReviewTask`

**Business meaning**
- Employee approved; request proceeds to next required level or fast-tracks based on rules.

---

## 5) `managerApproveWebhook` — **MANAGER_APPROVED**
**When it fires**
- When `licenseManagerReviewTask` is completed with `decision == 'Approve'`.

**What it sends**
- `status = AwaitingGeneralManagerDecision`

**What happens after**
- If `isFinal == true` → goes to `generalApproveWebhook`
- Else → goes to `generalManagerReviewTask`

**Business meaning**
- Manager approved; either finalizes or moves to GM.

---

## 6) `generalApproveWebhook` — **GENERAL_APPROVED**
**When it fires**
- When `generalManagerReviewTask` is completed with `decision == 'Approve'`,
  OR when earlier levels fast-track to final approval.

**What it sends**
- `status` depends on `isGovernment`:
  - If `isGovernment == true` → `Approved`
  - If `isGovernment == false` → `AwaitingForInvoicePayment`

**What happens after**
- If Government → process ends at `endPaid`
- If Non-Government → goes to `waitingPaymentService` (payment stage)

**Business meaning**
- Final decision. Either instantly approved (government) or approved pending payment (non-government).

---

# C) REJECT Webhooks (End with rejection)

## 7) `employeeRejectWebhook` — **EMPLOYEE_REJECTED**
**When it fires**
- When `employeeReviewTask` is completed with `decision == 'Reject'`.

**What it sends**
- `status = Rejected`

**What happens after**
- Ends at `endRejected`

---

## 8) `managerRejectWebhook` — **MANAGER_REJECTED**
**When it fires**
- When `licenseManagerReviewTask` is completed with `decision == 'Reject'`.

**What it sends**
- `status = Rejected`

**What happens after**
- Ends at `endRejected`

---

## 9) `generalRejectWebhook` — **GENERAL_REJECTED**
**When it fires**
- When `generalManagerReviewTask` is completed with `decision == 'Reject'`.

**What it sends**
- `status = Rejected`

**What happens after**
- Ends at `endRejected`

---

# D) RETURN-TO-CITIZEN Webhooks (Send back for edits)

## 10) `employeeReturnWebhook` — **EMPLOYEE_RETURNED**
**When it fires**
- When `employeeReviewTask` is completed with `decision == 'ReturnToApplicant'`.

**What it sends**
- `status = AwaitingForApplicantEditAfterReturn`

**What happens after**
- Process waits at `citizenUpdateWait` for message `CitizenUpdated`

---

## 11) `managerReturnWebhook` — **MANAGER_RETURNED**
**When it fires**
- When `licenseManagerReviewTask` is completed with `decision == 'ReturnToApplicant'`.

**What it sends**
- `status = AwaitingForApplicantEditAfterReturn`

**What happens after**
- Waits at `citizenUpdateWait` for message `CitizenUpdated`

---

## 12) `generalReturnWebhook` — **GENERAL_RETURNED**
**When it fires**
- When `generalManagerReviewTask` is completed with `decision == 'ReturnToApplicant'`.

**What it sends**
- `status = AwaitingForApplicantEditAfterReturn`

**What happens after**
- Waits at `citizenUpdateWait` for message `CitizenUpdated`

---

# E) Citizen Update Notify Webhook (After citizen edits)

## 13) `citizenUpdatedNotifyWebhook` — **CITIZEN_UPDATED_NOTIFY**
**When it fires**
- After Flowable receives the `CitizenUpdated` message **and after** `setReturnAssignee` script runs.
- Order is:
  1) `citizenUpdateWait` (message received)
  2) `setReturnAssignee` sets `returnAssignee = lastAssigneeUserId`
  3) `citizenUpdatedNotifyWebhook` fires
  4) gateway routes back to the correct review task

**What it sends**
- `status` computed from `lastAssigneeRole`:
  - `GenManLic` → `AwaitingGeneralManagerDecision`
  - `ManLic` → `AwaitingLicensingManagerDecision`
  - else → `AwaitingLicenseEmployeeDecision`
- includes request identifiers + `lastAssigneeRole/lastAssigneeUserId` + `processInstanceId`

**What happens after**
- `gateway_return_to_last_role` routes back to:
  - EmpLic → `employeeReviewTask`
  - ManLic → `licenseManagerReviewTask`
  - GenManLic → `generalManagerReviewTask`
  - fallback → `employeeReviewTask`
- Due to `returnAssignee`, the task is assigned to the same user who returned it.

**Business meaning**
- Citizen finished updates; system notifies that request is back in review at the correct level and assigned back to the correct reviewer.

---

# F) Payment Webhooks (Non-government only)

## 14) `waitingPaymentService` — **WAITING_FOR_PAYMENT**
**When it fires**
- After GM approval when `isGovernment == false`.

**What it sends**
- `status = AwaitingForInvoicePayment`

**What happens after**
- Process waits at `paymentCompletedEvent` for message `PaymentCompleted`

**Business meaning**
- The request is approved but waiting for invoice payment.

---

## 15) `paymentReceivedWebhook` — **PAYMENT_COMPLETED**
**When it fires**
- After Flowable receives message `PaymentCompleted`.

**What it sends**
- `status = Paid`

**What happens after**
- Process ends at `endPaid`

**Business meaning**
- Payment confirmed; request is completed.

---
