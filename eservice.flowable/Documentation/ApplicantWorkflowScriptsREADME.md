## Scripts Reference (What scripts exist, when they execute, and what they affect)

In this BPMN, there is **one Script Task** that directly executes code:

-   `setReturnAssignee` — **Set Return Assignee** (Groovy)

There are **no other script tasks**; everything else is routing logic (gateways) and HTTP service tasks (webhooks).

---

# 1) Script Task: `setReturnAssignee` (Groovy)

### 1.1 Where it is in the process

It is in the **Citizen Update & Return to Last Role** section, after the process receives the `CitizenUpdated` message.

Relevant nodes:

-   `citizenUpdateWait` (Intermediate Catch Event for message `CitizenUpdated`)
-   `setReturnAssignee` (Groovy Script Task)
-   `citizenUpdatedNotifyWebhook` (HTTP Service Task — runs after script, per your change)
-   `gateway_return_to_last_role` (Exclusive Gateway to route back to the correct task)

---

### 1.2 When it executes (Trigger)

`setReturnAssignee` runs **only when** the process has been paused waiting for the citizen, and then receives the message:

✅ Trigger condition:

-   The process is currently waiting at `citizenUpdateWait`
-   A message with name/id `CitizenUpdated` is correlated to the process instance

Flow (new order after your change):

1. `citizenUpdateWait` receives `CitizenUpdated`
2. `setReturnAssignee` executes
3. `citizenUpdatedNotifyWebhook` executes
4. Route through `gateway_return_to_last_role` back to the correct review task

It does **not** run during normal approve/reject/pick paths.

---

### 1.3 What it does (Logic)

Groovy code:

```groovy
execution.setVariable("returnAssignee", execution.getVariable("lastAssigneeUserId"));
```
