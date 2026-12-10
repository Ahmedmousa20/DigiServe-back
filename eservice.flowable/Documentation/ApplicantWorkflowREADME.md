# Applicant Request Workflow (Flowable BPMN) — `applicant_request_workflow`

This README documents the BPMN workflow used for license application requests. It is written for **Business** and **Development** teams and explains **all cases, scenarios, routing rules, statuses, and message-based flows**.

---

## 1) What the workflow does (Business Overview)

The workflow starts when a request is submitted and goes through review steps. It ends in one of these final outcomes:

1. **Rejected**
2. **Approved (Government request)** → ends immediately (no payment)
3. **Approved (Non-government request)** → waits for invoice payment → ends as **Paid**

The workflow supports:

-   Multi-level review: **Employee → Manager → General Manager**
-   Returning the request to the Applicant for edits and then resuming at the **same reviewer**
-   “Pick” (claim) actions with notifications and re-routing
-   Webhook callbacks to update the business system (inbox, status, etc.)
-   External messages:
    -   `CitizenUpdated` (Applicant edited after return)
    -   `PaymentCompleted` (payment completed)

---

## 2) Swimlanes (Actors) and Responsibilities

### 2.1 Applicant (مقدم الطلب)

Applicant participates only when:

-   The request is returned for edits (Applicant must update)
-   The request needs payment (non-government approval)

Key BPMN nodes:

-   `citizenUpdateWait` (wait for `CitizenUpdated`)
-   `paymentCompletedEvent` (wait for `PaymentCompleted`)

### 2.2 License Employee (Employee Review)

Group: **EmpLic** (task also allows ManLic & GenManLic as candidates)

Actions:

-   `Pick`, `Approve`, `Reject`, `ReturnToApplicant`
-   Can route forward according to rules (`isFinal`, `forcedReviewLevel`, `lastAssigneeRole`)

Task:

-   `employeeReviewTask`

### 2.3 License Manager

Group: **ManLic** (task also allows GenManLic)

Actions:

-   `Pick`, `Approve`, `Reject`, `ReturnToApplicant`
-   Can route to GM or final approval according to `isFinal`

Task:

-   `licenseManagerReviewTask`

### 2.4 General Manager

Group: **GenManLic**

Actions:

-   `Pick`, `Approve`, `Reject`, `ReturnToApplicant`
-   Approval triggers finalization and possibly payment waiting

Task:

-   `generalManagerReviewTask`

### 2.5 System

Contains:

-   All HTTP callbacks (webhooks)
-   Gateways for routing
-   Script logic to set assignee after Applicant updates

---

## 3) Start of the workflow

### 3.1 Start Event

-   `startRequest` — “Request Submitted”

### 3.2 Start routing

-   `startRequest` → `employeeReviewTask`

Business meaning: every request begins at Employee Review.

---

## 4) Core Variables (Used throughout the process)

### 4.1 Review and routing variables

-   `decision` (string): One of:
    -   `Pick`
    -   `Approve`
    -   `Reject`
    -   `ReturnToApplicant`
-   `lastAssigneeRole` (string): One of:
    -   `EmpLic`
    -   `ManLic`
    -   `GenManLic`
    -   or empty/null
-   `lastAssigneeUserId` (string): The user ID of the last reviewer that handled/returned the request
-   `returnAssignee` (string): set after Applicant update to route back to the same user

### 4.2 Flow control

-   `isFinal` (boolean): allows skipping to final approval step
-   `forcedReviewLevel` (string): override routing:
    -   `LicenseEmployee`
    -   `LicenseManager`
    -   `GeneralManager`

### 4.3 Request data carried in callbacks

-   `applicantUserId`
-   `linkedAccountId`
-   `applicantUserProfileId`
-   `applicationInboxId`
-   `requestNumber`
-   `isGovernment`
-   `currentAssigneeUserId`
-   `currentAssigneeRole`
-   `serviceType`
-   `processInstanceId` (`execution.processInstanceId`)

---

## 5) Task Assignment Rules (Important for Business + Dev)

All user tasks use this assignee expression:

```text
flowable:assignee="${execution.hasVariable('returnAssignee') ? returnAssignee : null}"
```
