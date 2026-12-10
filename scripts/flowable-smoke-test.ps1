<#
.SYNOPSIS
    Smoke-tests a locally running Flowable REST engine against this backend's requirements.

.DESCRIPTION
    Runs staged checks and prints PASS / FAIL / WARN for each:
      1. Flowable port is listening
      2. REST auth works (rest-admin credentials)
      3. All four applicant process definitions are deployed
      4. The deployed definitions' HTTP-task callbacks point at your local API, not the Docker hostname
      5. The API port is listening (callback target)
      6. A process instance starts with the same variables the backend sends
      7. The instance lands on employeeReviewTask
      8. The test instance is deleted again

    Nothing is written to the SCEGA database: starting an instance and landing on the first
    user task fires no webhook. Only -CompleteTask goes further (see that switch).

.EXAMPLE
    .\flowable-smoke-test.ps1
.EXAMPLE
    .\flowable-smoke-test.ps1 -FlowablePort 8081 -ApiPort 5003 -Deploy
.NOTES
    Works on PowerShell 5.1 and 7+. Deployment needs curl.exe (ships with Windows 10/11).
#>
[CmdletBinding()]
param(
    [int]    $FlowablePort = 8081,
    [int]    $ApiPort      = 5003,
    [string] $FlowableHost = "localhost",
    [string] $User         = "rest-admin",
    [string] $Pass         = "test",

    # -Deploy rewrites the repo's Development BPMN files (Docker hostname -> localhost:$ApiPort)
    # into $BpmnOut and deploys them, creating a new version of each definition.
    [switch] $Deploy,
    [string] $BpmnSource   = "",
    [string] $BpmnOut      = "C:\flowable\bpmn",

    # Leave the test instance running instead of deleting it.
    [switch] $KeepInstance,

    # Also complete the first review task with Approve. This FIRES A REAL WEBHOOK into the
    # API, which writes to the SCEGA database using ApplicationInboxId. Off by default.
    [switch] $CompleteTask,
    [int]    $ApplicationInboxId = 0
)

$ErrorActionPreference = "Stop"

# $PSScriptRoot is not populated while param defaults are evaluated, so resolve it here.
if (-not $BpmnSource) {
    $scriptDir = $PSScriptRoot
    if (-not $scriptDir) { $scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Definition }
    $BpmnSource = Join-Path $scriptDir "..\eservice.flowable\Documentation\Development"
}
$svc   = "http://{0}:{1}/flowable-rest/service" -f $FlowableHost, $FlowablePort
$auth  = @{ Authorization = "Basic " + [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes("$User`:$Pass")) }
$keys  = @(
    "applicant_new_request_workflow",
    "applicant_modification_request_workflow",
    "applicant_cancellation_request_workflow",
    "applicant_visa_request_workflow"
)
$results = New-Object System.Collections.ArrayList

# ---------------------------------------------------------------- helpers

function Write-Result([string]$State, [string]$Name, [string]$Detail) {
    $color = "Green"; $tag = "PASS"
    if ($State -eq "fail") { $color = "Red";    $tag = "FAIL" }
    if ($State -eq "warn") { $color = "Yellow"; $tag = "WARN" }
    Write-Host ("[{0}] " -f $tag) -ForegroundColor $color -NoNewline
    Write-Host $Name -NoNewline
    if ($Detail) { Write-Host ("  -  " + $Detail) -ForegroundColor DarkGray } else { Write-Host "" }
    [void]$results.Add([pscustomobject]@{ State = $State; Name = $Name; Detail = $Detail })
}

function Get-ErrorBody($errorRecord) {
    # PowerShell 7 puts the response body here...
    if ($errorRecord.ErrorDetails -and $errorRecord.ErrorDetails.Message) {
        return $errorRecord.ErrorDetails.Message
    }
    # ...PowerShell 5.1 hides it behind the WebException's response stream.
    try {
        $resp = $errorRecord.Exception.Response
        if ($resp -and $resp.GetResponseStream) {
            $reader = New-Object System.IO.StreamReader($resp.GetResponseStream())
            return $reader.ReadToEnd()
        }
    } catch { }
    return $errorRecord.Exception.Message
}

function Invoke-Flowable {
    param([string]$Path, [string]$Method = "Get", $Body = $null)
    $uri = "$svc/$Path"
    if ($null -ne $Body) {
        return Invoke-RestMethod $uri -Method $Method -Headers $auth -ContentType "application/json" -Body $Body
    }
    return Invoke-RestMethod $uri -Method $Method -Headers $auth
}

function Test-Port([string]$TargetHost, [int]$Port) {
    $client = New-Object System.Net.Sockets.TcpClient
    try {
        $iar = $client.BeginConnect($TargetHost, $Port, $null, $null)
        if (-not $iar.AsyncWaitHandle.WaitOne(2000, $false)) { return $false }
        $client.EndConnect($iar)
        return $true
    } catch { return $false } finally { $client.Close() }
}

# The exact variable set eservice.flowable/Models/StartProcessRequestModel.cs sends on start.
# Every gateway in the BPMN reads one of these; omitting any of them makes Flowable throw
# "Unknown property" and return HTTP 500.
function New-StartVariables([string]$ServiceType, [int]$InboxId) {
    $v = @()
    $bools = [ordered]@{
        isGovernment                          = $false
        requireLog                            = $true
        returnedForModification               = $false
        returnedAfterModification             = $false
        requiredPaymentOnCreate               = $false
        isDateChanged                         = $false
        isPlaceChanged                        = $false
        isEventHeldOnSeparateDays             = $false
        isNeedCivilDefenseBeforeLicenseIssued = $false
    }
    foreach ($k in $bools.Keys) { $v += @{ name = $k; value = $bools[$k]; type = "boolean" } }

    $ints = [ordered]@{
        linkedAccountId        = 1
        applicantUserProfileId = 1
        applicationInboxId     = $InboxId
    }
    foreach ($k in $ints.Keys) { $v += @{ name = $k; value = $ints[$k]; type = "integer" } }

    $strings = [ordered]@{
        requestNumber         = ("SMOKE-" + (Get-Date -Format "yyyyMMdd-HHmmss"))
        applicantUserId       = "1"
        forcedReviewLevel     = ""
        currentAssigneeUserId = ""
        currentAssigneeRole   = ""
        lastAssigneeUserId    = ""
        lastAssigneeRole      = ""
        decision              = ""
        serviceType           = $ServiceType
        externalMessage       = ""
        internalMessage       = ""
    }
    foreach ($k in $strings.Keys) { $v += @{ name = $k; value = $strings[$k]; type = "string" } }
    return $v
}

# ---------------------------------------------------------------- start

Write-Host ""
Write-Host "Flowable smoke test" -ForegroundColor Cyan
Write-Host ("  engine : {0}" -f $svc)          -ForegroundColor DarkGray
Write-Host ("  api    : http://localhost:{0}" -f $ApiPort) -ForegroundColor DarkGray
Write-Host ""

# 1. port listening
if (Test-Port $FlowableHost $FlowablePort) {
    Write-Result "pass" "Flowable port $FlowablePort is listening"
} else {
    Write-Result "fail" "Flowable port $FlowablePort is not listening" "start it: cd C:\flowable; java -Xmx512m -jar flowable-rest.war --server.port=$FlowablePort"
    Write-Host ""
    exit 1
}

# 2. authentication
try {
    $defs = (Invoke-Flowable "repository/process-definitions?latest=true&size=100").data
    Write-Result "pass" "REST auth as '$User' works"
} catch {
    Write-Result "fail" "REST auth as '$User' failed" (Get-ErrorBody $_)
    Write-Host ""
    Write-Host "The admin user is created only on FIRST boot. If the H2 database was bootstrapped" -ForegroundColor Yellow
    Write-Host "before application.properties existed, stop Flowable, delete C:\flowable\db\*, restart," -ForegroundColor Yellow
    Write-Host "then re-run this script with -Deploy." -ForegroundColor Yellow
    exit 1
}

# 3. optional (re)deploy
if ($Deploy) {
    if (-not (Test-Path $BpmnSource)) {
        Write-Result "fail" "BPMN source folder not found" $BpmnSource
    } else {
        New-Item -ItemType Directory -Force $BpmnOut | Out-Null
        $utf8NoBom = New-Object System.Text.UTF8Encoding($false)   # a BOM breaks Flowable's parser
        $deployed = 0
        foreach ($f in (Get-ChildItem "$BpmnSource\*.bpmn20.xml")) {
            $xml  = (Get-Content $f.FullName -Raw) -replace 'http://eservice\.Webapi:8080', ("http://localhost:{0}" -f $ApiPort)
            $dest = Join-Path $BpmnOut $f.Name
            [IO.File]::WriteAllText($dest, $xml, $utf8NoBom)
            $out = curl.exe -s -u "$User`:$Pass" -F "file=@$dest" "$svc/repository/deployments"
            if ($LASTEXITCODE -eq 0 -and $out -match '"id"') { $deployed++ }
            else { Write-Result "fail" ("deploy " + $f.Name) $out }
        }
        Write-Result "pass" "Deployed $deployed BPMN file(s)" "callbacks rewritten to http://localhost:$ApiPort"
        $defs = (Invoke-Flowable "repository/process-definitions?latest=true&size=100").data
    }
}

# 4. all four definitions present
$found   = @($defs | Select-Object -ExpandProperty key -Unique)
$missing = @($keys | Where-Object { $found -notcontains $_ })
if ($missing.Count -eq 0) {
    $versions = ($defs | Where-Object { $keys -contains $_.key } | ForEach-Object { "$($_.key) v$($_.version)" }) -join ", "
    Write-Result "pass" "All 4 process definitions deployed" $versions
} else {
    Write-Result "fail" "Missing process definition(s)" (($missing -join ", ") + "  -  re-run with -Deploy")
}

# 5. deployed callbacks point at the local API
$newDef = $defs | Where-Object { $_.key -eq "applicant_new_request_workflow" } | Select-Object -First 1
if ($newDef) {
    try {
        $resp = Invoke-WebRequest "$svc/repository/process-definitions/$($newDef.id)/resourcedata" -Headers $auth -UseBasicParsing
        # PowerShell 5.1 hands back a byte[] for XML content; 7+ gives a string.
        if ($resp.Content -is [byte[]]) { $xmlText = [Text.Encoding]::UTF8.GetString($resp.Content) }
        else                            { $xmlText = [string]$resp.Content }
        $stale = ([regex]::Matches($xmlText, 'eservice\.Webapi')).Count
        $local = ([regex]::Matches($xmlText, ("localhost:{0}" -f $ApiPort))).Count
        if ($stale -gt 0) {
            Write-Result "fail" "Deployed BPMN still targets the Docker hostname" "$stale occurrence(s) of eservice.Webapi - re-run with -Deploy"
        } elseif ($local -gt 0) {
            Write-Result "pass" "Deployed callbacks target http://localhost:$ApiPort" "$local HTTP task URL(s)"
        } else {
            Write-Result "warn" "Deployed callbacks point at neither eservice.Webapi nor localhost:$ApiPort" "check the requestUrl fields"
        }
    } catch {
        Write-Result "warn" "Could not read the deployed BPMN resource" (Get-ErrorBody $_)
    }
}

# 6. API reachable (webhook target)
if (Test-Port "localhost" $ApiPort) {
    Write-Result "pass" "API port $ApiPort is listening (webhook target)"
} else {
    Write-Result "warn" "API port $ApiPort is not listening" "start it: dotnet run --project eservice.api --launch-profile http  -  decisions will fail until it is up"
}

# 7. start an instance
$instanceId = $null
try {
    $body = @{
        processDefinitionKey = "applicant_new_request_workflow"
        variables            = (New-StartVariables "Test" $ApplicationInboxId)
    } | ConvertTo-Json -Depth 6

    $pi = Invoke-Flowable "runtime/process-instances" "Post" $body
    $instanceId = $pi.id
    Write-Result "pass" "Process instance started" "id $instanceId"
} catch {
    Write-Result "fail" "Could not start a process instance" (Get-ErrorBody $_)
}

# 8. landed on the first review task
if ($instanceId) {
    try {
        $tasks = (Invoke-Flowable "runtime/tasks?processInstanceId=$instanceId").data
        $first = $tasks | Select-Object -First 1
        if ($first -and $first.taskDefinitionKey -eq "employeeReviewTask") {
            Write-Result "pass" "Instance is waiting on employeeReviewTask" ("taskId " + $first.id)
        } elseif ($first) {
            Write-Result "warn" "Instance is on an unexpected task" $first.taskDefinitionKey
        } else {
            Write-Result "fail" "Instance has no active user task" "the process may have failed on a gateway or HTTP task"
        }

        # 9. optional: fire a real decision (writes to the SCEGA database via the webhook)
        if ($CompleteTask -and $first) {
            if ($ApplicationInboxId -le 0) {
                Write-Result "warn" "-CompleteTask skipped" "pass -ApplicationInboxId <real id> so the webhook can resolve a request"
            } else {
                $complete = @{
                    action    = "complete"
                    variables = @(
                        @{ name = "decision";           value = "Approve"; type = "string" },
                        @{ name = "lastAssigneeRole";   value = "EmpLic";  type = "string" },
                        @{ name = "lastAssigneeUserId"; value = "1";       type = "string" },
                        @{ name = "isFinal";            value = $false;    type = "boolean" }
                    )
                } | ConvertTo-Json -Depth 6
                Invoke-Flowable ("runtime/tasks/" + $first.id) "Post" $complete | Out-Null
                Write-Result "pass" "Employee Approve completed - webhook reached the API" "HTTP tasks are synchronous, so this proves the callback round-trip"
            }
        }
    } catch {
        Write-Result "fail" "Task step failed" (Get-ErrorBody $_)
    }
}

# 10. cleanup
if ($instanceId -and -not $KeepInstance) {
    try {
        Invoke-Flowable ("runtime/process-instances/" + $instanceId) "Delete" | Out-Null
        Write-Result "pass" "Test instance deleted"
    } catch {
        Write-Result "warn" "Could not delete the test instance" ("$instanceId  -  " + (Get-ErrorBody $_))
    }
} elseif ($instanceId) {
    Write-Result "warn" "Test instance left running" $instanceId
}

# ---------------------------------------------------------------- summary

$failed = @($results | Where-Object { $_.State -eq "fail" })
$warned = @($results | Where-Object { $_.State -eq "warn" })
Write-Host ""
if ($failed.Count -eq 0) {
    Write-Host ("All {0} checks passed" -f $results.Count) -ForegroundColor Green -NoNewline
    if ($warned.Count -gt 0) { Write-Host (", {0} warning(s)" -f $warned.Count) -ForegroundColor Yellow } else { Write-Host "" }
    Write-Host "Flowable is wired up correctly for local development." -ForegroundColor Green
    Write-Host ""
    exit 0
}
Write-Host ("{0} of {1} checks failed:" -f $failed.Count, $results.Count) -ForegroundColor Red
foreach ($f in $failed) { Write-Host ("  - " + $f.Name) -ForegroundColor Red }
Write-Host ""
exit 1
