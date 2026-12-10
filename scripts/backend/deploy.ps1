<#
.SYNOPSIS
  Builds the .NET backend of THIS repository on your PC and deploys it to an IIS server
  over the admin share (\\<server>\<drive>$). The server needs no internet access.

.DESCRIPTION
  Backend only: dotnet publish of the ASP.NET Core project, then robocopy to the site folder.
  The frontend is deployed separately by the frontend script, from the frontend repo.

  Project-specific values live in deploy.config.psd1 next to this script (see deploy.md).
  Anything left empty there is detected from the repo.
  The currently checked-out branch is deployed, including uncommitted changes.

.EXAMPLE
  .\scripts\deploy\backend\deploy.ps1
  .\scripts\deploy\backend\deploy.ps1 -BuildOnly
  .\scripts\deploy\backend\deploy.ps1 -Config .\scripts\deploy\backend\deploy.production.psd1
  .\scripts\deploy\backend\deploy.ps1 -Server 192.168.0.90 -SkipHealthCheck
#>
[CmdletBinding()]
param(
    # Defaults to deploy.config.psd1 next to this script
    [string]$Config,
    # Repo to build; defaults to the config value, else the repo this script lives in
    [string]$Repo,
    # Optional overrides of the config file
    [ValidateSet('', 'smb', 'ssh')]
    [string]$Transport,
    [string]$Server,
    [string]$SitePath,
    # Folder inside SitePath the API is deployed to ('.' = site root)
    [string]$TargetSubdir,
    [int]$Port,
    # Full URL; overrides Server/Port/HealthPath for the health check
    [string]$HealthUrl,
    [int]$OfflineWaitSeconds = -1,
    [pscredential]$Credential,
    [switch]$SkipHealthCheck,
    # Build only; do not connect to or change the server
    [switch]$BuildOnly
)

$ErrorActionPreference = 'Stop'

function Write-Step([string]$Message) {
    Write-Host ''
    Write-Host "==> $Message" -ForegroundColor Cyan
}

function Invoke-Native {
    param([string]$Exe, [string[]]$Arguments)
    # Exit codes are checked explicitly; don't treat stderr output as a terminating error
    $ErrorActionPreference = 'Continue'
    & $Exe @Arguments
    if ($LASTEXITCODE -ne 0) { throw "$Exe $($Arguments -join ' ') failed with exit code $LASTEXITCODE" }
}

# Config value, or $Default when the key is missing or an empty string ($false is kept)
function Get-Setting {
    param([hashtable]$Hash, [string]$Key, $Default)
    if (-not $Hash -or -not $Hash.ContainsKey($Key)) { return $Default }
    $value = $Hash[$Key]
    if ($null -eq $value) { return $Default }
    if (($value -is [string]) -and $value -eq '') { return $Default }
    return $value
}

# Mirrors $Source to $Destination. $KeepDirs / $KeepFiles are paths relative to both folders;
# robocopy only honours a full-path exclusion on the side it names, so both sides are passed.
function Invoke-Robocopy {
    param([string]$Source, [string]$Destination, [string[]]$KeepDirs = @(), [string[]]$KeepFiles = @())
    $robocopyArgs = @($Source, $Destination, '/MIR', '/R:5', '/W:5', '/NP', '/NFL', '/NDL')
    $KeepDirs = @($KeepDirs | Where-Object { $_ })
    $KeepFiles = @($KeepFiles | Where-Object { $_ })
    if ($KeepDirs.Count -gt 0) {
        $robocopyArgs += '/XD'
        foreach ($rel in $KeepDirs) { $robocopyArgs += (Join-Path $Source $rel), (Join-Path $Destination $rel) }
    }
    if ($KeepFiles.Count -gt 0) {
        $robocopyArgs += '/XF'
        foreach ($rel in $KeepFiles) { $robocopyArgs += (Join-Path $Source $rel), (Join-Path $Destination $rel) }
    }
    foreach ($rel in $KeepDirs + $KeepFiles) { Write-Host "  keeping $rel" }
    $ErrorActionPreference = 'Continue'
    & robocopy @robocopyArgs
    # robocopy exit codes 0-7 mean success
    if ($LASTEXITCODE -ge 8) { throw "robocopy $Source -> $Destination failed with exit code $LASTEXITCODE" }
    $global:LASTEXITCODE = 0
}

function Resolve-ConfigPath([string]$Path) {
    if ([System.IO.Path]::IsPathRooted($Path)) { return $Path }
    return [System.IO.Path]::GetFullPath((Join-Path $configDir $Path))
}

# Existing files under $Root matching the (wildcard) patterns, as paths relative to $Root
function Get-KeptFiles([string]$Root, [string[]]$Patterns) {
    foreach ($pattern in @($Patterns | Where-Object { $_ })) {
        $dir = Split-Path $pattern -Parent
        Get-Item -Path (Join-Path $Root $pattern) -ErrorAction SilentlyContinue |
            Where-Object { -not $_.PSIsContainer } |
            ForEach-Object { if ($dir) { Join-Path $dir $_.Name } else { $_.Name } }
    }
}

# Prints the branch/commit being deployed
function Show-Source([string]$Path) {
    $ErrorActionPreference = 'Continue'
    $branch = (& git -C $Path rev-parse --abbrev-ref HEAD 2>$null)
    if ($LASTEXITCODE -ne 0) { Write-Host "source : $Path (not a git repo)"; $global:LASTEXITCODE = 0; return }
    $commit = (& git -C $Path log -1 --format='%h %s')
    Write-Host "source : $Path"
    Write-Host "branch : $branch @ $commit"
    if (& git -C $Path status --porcelain) {
        Write-Warning 'This repo has uncommitted changes; they will be deployed too'
    }
}

# Walks up from $Start to the first folder that looks like the backend repo root
function Find-RepoRoot([string]$Start) {
    $dir = Get-Item -LiteralPath $Start
    while ($dir) {
        if (Test-Path (Join-Path $dir.FullName '.git')) { return $dir.FullName }
        if (Get-ChildItem -LiteralPath $dir.FullName -Filter '*.sln' -File -ErrorAction SilentlyContinue | Select-Object -First 1) {
            return $dir.FullName
        }
        $dir = $dir.Parent
    }
    throw "Could not find the repo root above $Start; set 'Repo' in the config or pass -Repo"
}

# The single ASP.NET Core project of the repo
function Find-WebProject([string]$Root) {
    $projects = @(Get-ChildItem -LiteralPath $Root -Recurse -Depth 3 -File -Filter '*.csproj' -ErrorAction SilentlyContinue |
            Where-Object { $_.FullName -notmatch '\\(bin|obj|node_modules)\\' })
    if ($projects.Count -eq 0) { throw "No .csproj found under $Root; is this the backend repo?" }
    $web = @($projects | Where-Object { (Get-Content $_.FullName -Raw) -match 'Sdk\s*=\s*"Microsoft\.NET\.Sdk\.Web"' })
    if ($web.Count -eq 1) { return $web[0].FullName }
    if ($web.Count -eq 0 -and $projects.Count -eq 1) { return $projects[0].FullName }
    $names = ($projects | ForEach-Object { $_.FullName.Substring($Root.Length).TrimStart('\') }) -join ', '
    throw "Could not pick the project to publish in $Root; set 'Project' in the config. Candidates: $names"
}

# ---------------------------------------------------------------- remote (ssh) helpers
function ConvertTo-PsLiteral($Value) {
    "'" + ([string]$Value -replace "'", "''") + "'"
}

function ConvertTo-PsArrayLiteral([string[]]$Values) {
    $items = @($Values | Where-Object { $_ })
    if ($items.Count -eq 0) { return '@()' }
    '@(' + (($items | ForEach-Object { ConvertTo-PsLiteral $_ }) -join ', ') + ')'
}

# Builds the script that runs on the server: unzip, mirror into the site, health check.
# Every value is injected as a literal, so the script needs no arguments but -Zip.
function New-RemoteDeployScript {
    param(
        [string]$Zip, [string]$Staging, [string]$Site, [string]$Target,
        [string[]]$KeepDirs, [string[]]$KeepFiles,
        [bool]$UseAppOffline, [int]$OfflineWait, [string]$HealthUrl
    )
    $header = @(
        'param([string]$Zip)'
        "if (-not `$Zip) { `$Zip = $(ConvertTo-PsLiteral $Zip) }"
        "`$staging       = $(ConvertTo-PsLiteral $Staging)"
        "`$site          = $(ConvertTo-PsLiteral $Site)"
        "`$target        = $(ConvertTo-PsLiteral $Target)"
        "`$keepDirs      = $(ConvertTo-PsArrayLiteral $KeepDirs)"
        "`$keepFiles     = $(ConvertTo-PsArrayLiteral $KeepFiles)"
        "`$useAppOffline = `$$($UseAppOffline.ToString().ToLower())"
        "`$offlineWait   = $OfflineWait"
        "`$healthUrl     = $(ConvertTo-PsLiteral $HealthUrl)"
    ) -join "`r`n"
    return $header + "`r`n" + $remoteDeployBody
}

# Runs on the server through 'powershell -File'. Mirrors $staging into $target with the same
# keep lists as a local deploy, then checks the site from the server itself.
$remoteDeployBody = @'

$ErrorActionPreference = 'Stop'
if (-not (Test-Path $zip)) { throw "Uploaded package not found: $zip" }
if (-not (Test-Path $site)) { throw "Site folder not found on the server: $site" }

if (Test-Path $staging) { Remove-Item $staging -Recurse -Force }
New-Item -ItemType Directory -Force -Path $staging | Out-Null
Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::ExtractToDirectory($zip, $staging)
New-Item -ItemType Directory -Force -Path $target | Out-Null

# robocopy only honours a full-path exclusion on the side it names, so both sides are passed
$xd = @()
foreach ($rel in $keepDirs) {
    $xd += (Join-Path $staging $rel), (Join-Path $target $rel)
    Write-Host "  keeping $rel"
}
$xf = @()
foreach ($pattern in $keepFiles) {
    $dir = Split-Path $pattern -Parent
    Get-Item -Path (Join-Path $target $pattern) -ErrorAction SilentlyContinue |
        Where-Object { -not $_.PSIsContainer } |
        ForEach-Object {
            $rel = if ($dir) { Join-Path $dir $_.Name } else { $_.Name }
            $xf += (Join-Path $staging $rel), (Join-Path $target $rel)
            Write-Host "  keeping $rel"
        }
}

$appOffline = Join-Path $site 'app_offline.htm'
if ($useAppOffline) {
    Write-Host 'Taking site offline'
    Set-Content $appOffline '<html><body>Site is updating...</body></html>'
    # A copy into the site root must not remove the offline page mid-deploy
    if ($target -eq $site) { $xf += (Join-Path $staging 'app_offline.htm'), $appOffline }
    Start-Sleep -Seconds $offlineWait
}
try {
    Write-Host "Copying to $target"
    $rcArgs = @($staging, $target, '/MIR', '/R:5', '/W:5', '/NP', '/NFL', '/NDL')
    if ($xd.Count -gt 0) { $rcArgs += '/XD'; $rcArgs += $xd }
    if ($xf.Count -gt 0) { $rcArgs += '/XF'; $rcArgs += $xf }
    $ErrorActionPreference = 'Continue'
    & robocopy @rcArgs
    $code = $LASTEXITCODE
    $global:LASTEXITCODE = 0
    $ErrorActionPreference = 'Stop'
    # robocopy exit codes 0-7 mean success
    if ($code -ge 8) { throw "robocopy failed with exit code $code" }
} finally {
    if ($useAppOffline) {
        Write-Host 'Bringing site back online'
        Remove-Item $appOffline -Force -ErrorAction SilentlyContinue
    }
    Remove-Item $staging -Recurse -Force -ErrorAction SilentlyContinue
    Remove-Item $zip -Force -ErrorAction SilentlyContinue
}
Write-Host 'REMOTE-COPY-OK'

if ($healthUrl) {
    Write-Host "Health check $healthUrl"
    $healthy = $false
    for ($i = 1; $i -le 10 -and -not $healthy; $i++) {
        try {
            $healthy = (Invoke-WebRequest $healthUrl -UseBasicParsing -TimeoutSec 15).StatusCode -eq 200
        } catch {
            Write-Host "  attempt $i failed: $($_.Exception.Message)"
            Start-Sleep -Seconds 5
        }
    }
    if (-not $healthy) { throw "Health check failed on the server: $healthUrl" }
    Write-Host 'REMOTE-HEALTH-OK'
}
Remove-Item $PSCommandPath -Force -ErrorAction SilentlyContinue
'@

# ---------------------------------------------------------------- config
$scriptDir = if ($PSScriptRoot) { $PSScriptRoot } else { Split-Path -Parent $MyInvocation.MyCommand.Definition }
if (-not $Config) { $Config = Join-Path $scriptDir 'deploy.config.psd1' }
if (Test-Path $Config) {
    $Config = (Resolve-Path $Config).Path
    $configDir = Split-Path $Config -Parent
    $cfg = Import-PowerShellDataFile $Config
} else {
    if ($PSBoundParameters.ContainsKey('Config')) { throw "Config file not found: $Config" }
    Write-Warning "No config file at $Config; using the command line and repo detection only"
    $configDir = $scriptDir
    $cfg = @{}
}

if ($Transport) { $cfg.Transport = $Transport }
if ($PSBoundParameters.ContainsKey('Server')) { $cfg.Server = $Server }
if ($PSBoundParameters.ContainsKey('SitePath')) { $cfg.SitePath = $SitePath }
if ($PSBoundParameters.ContainsKey('TargetSubdir')) { $cfg.TargetSubdir = $TargetSubdir }
if ($PSBoundParameters.ContainsKey('Port')) { $cfg.Port = $Port }
if ($PSBoundParameters.ContainsKey('Repo')) { $cfg.Repo = $Repo }
if ($OfflineWaitSeconds -ge 0) { $cfg.OfflineWaitSeconds = $OfflineWaitSeconds }

if (-not $BuildOnly) {
    foreach ($key in 'Server', 'SitePath') {
        if (-not (Get-Setting $cfg $key $null)) { throw "'$key' is missing in $Config (or pass -$key)" }
    }
}

$repoRoot = Get-Setting $cfg 'Repo' $null
if ($repoRoot) { $repoRoot = Resolve-ConfigPath $repoRoot } else { $repoRoot = Find-RepoRoot $scriptDir }
if (-not (Test-Path $repoRoot)) { throw "Repo folder not found: $repoRoot" }
$repoRoot = (Resolve-Path $repoRoot).Path

$name = Get-Setting $cfg 'Name' (Split-Path $repoRoot -Leaf)
$workDir = Join-Path $env:LOCALAPPDATA "iis-deploy\$name"
New-Item -ItemType Directory -Force -Path $workDir | Out-Null

$targetSubdir = Get-Setting $cfg 'TargetSubdir' ''
if ($targetSubdir -eq '.') { $targetSubdir = '' }

Write-Step "Deploying backend '$name'"
Show-Source $repoRoot

# ---------------------------------------------------------------- build
$project = Get-Setting $cfg 'Project' $null
if ($project) { $project = Join-Path $repoRoot $project } else { $project = Find-WebProject $repoRoot }
if (-not (Test-Path $project)) { throw "Project file not found: $project" }

Write-Step "Building $(Split-Path $project -Leaf)"
$buildOut = Join-Path $workDir 'backend'
if (Test-Path $buildOut) { Remove-Item $buildOut -Recurse -Force }
$configuration = Get-Setting $cfg 'Configuration' 'Release'
$publishArgs = @('publish', $project, '-c', $configuration, '-o', $buildOut) + @((Get-Setting $cfg 'PublishArgs' @()) | Where-Object { $_ })
Invoke-Native dotnet $publishArgs

$environment = Get-Setting $cfg 'Environment' ''
if ($environment) {
    $webConfig = Join-Path $buildOut 'web.config'
    $pattern = '(name="ASPNETCORE_ENVIRONMENT"\s+value=")[^"]*(")'
    $content = if (Test-Path $webConfig) { Get-Content $webConfig -Raw } else { '' }
    if ($content -match $pattern) {
        Set-Content $webConfig ($content -replace $pattern, "`${1}$environment`${2}") -NoNewline
        Write-Host "ASPNETCORE_ENVIRONMENT = $environment"
    } else {
        Write-Warning 'ASPNETCORE_ENVIRONMENT not found in web.config; environment left unchanged'
    }
}

if ($BuildOnly) {
    Write-Host ''
    Write-Host "Output: $buildOut"
    Write-Host 'Build finished (-BuildOnly, nothing deployed).' -ForegroundColor Green
    return
}
# ---------------------------------------------------------------- deploy
$transport = ([string](Get-Setting $cfg 'Transport' 'smb')).ToLower()
if ($transport -notin 'smb', 'ssh') { throw "'Transport' must be smb or ssh, not '$transport'" }
$useAppOffline = [bool](Get-Setting $cfg 'UseAppOffline' $true)
$offlineWait = [int](Get-Setting $cfg 'OfflineWaitSeconds' 10)
$keepDirs = @(@(Get-Setting $cfg 'KeepDirs' @()) | Where-Object { $_ })
$keepFiles = @(@(Get-Setting $cfg 'KeepFiles' @()) | Where-Object { $_ })

# Paths as seen ON the server
$sitePath = $cfg.SitePath
$targetPath = if ($targetSubdir) { Join-Path $sitePath $targetSubdir } else { $sitePath }

# Where the health check runs: 'local' = from this PC, 'server' = over SSH on the server
$healthFrom = ([string](Get-Setting $cfg 'HealthFrom' 'auto')).ToLower()
if ($healthFrom -eq 'auto') { $healthFrom = if ($transport -eq 'ssh') { 'server' } else { 'local' } }
if ($healthFrom -eq 'server' -and $transport -ne 'ssh') { throw "'HealthFrom = server' needs Transport = ssh" }
$healthEnabled = [bool](Get-Setting $cfg 'HealthCheck' $false) -and -not $SkipHealthCheck
$portPart = if ($cfg.Port -and $cfg.Port -ne 80) { ":$($cfg.Port)" } else { '' }
$healthUrl = if ($HealthUrl) { $HealthUrl } else {
    $healthHost = if ($healthFrom -eq 'server') { 'localhost' } else { $cfg.Server }
    "http://$healthHost$portPart$(Get-Setting $cfg 'HealthPath' '/')"
}

if ($transport -eq 'smb') {
    # ------------------------------------------------------------ over the admin share
    # C:\inetpub\wwwroot\app -> \\server\c$\inetpub\wwwroot\app
    $shareRoot = "\\$($cfg.Server)\$($sitePath.Substring(0, 1).ToLower())`$"
    $remoteSite = $shareRoot + $sitePath.Substring(2)
    $remoteTarget = if ($targetSubdir) { Join-Path $remoteSite $targetSubdir } else { $remoteSite }

    Write-Step "Connecting to $shareRoot"
    if (-not (Test-Path $shareRoot)) {
        if (-not $Credential) { $Credential = Get-Credential -Message "Admin account on $($cfg.Server) (e.g. $($cfg.Server)\Administrator)" }
        $password = $Credential.GetNetworkCredential().Password
        & net use $shareRoot $password "/user:$($Credential.UserName)" /persistent:no | Out-Null
        if ($LASTEXITCODE -ne 0) {
            throw "Could not connect to $shareRoot. The admin share needs TCP 445 open all the way to the server; over the internet use Transport = 'ssh' instead (see deploy.md)."
        }
    }
    New-Item -ItemType Directory -Force -Path $remoteTarget | Out-Null

    $appOffline = Join-Path $remoteSite 'app_offline.htm'
    if ($useAppOffline) {
        Write-Step 'Taking site offline'
        Set-Content $appOffline '<html><body>Site is updating...</body></html>'
    }
    try {
        if ($useAppOffline) { Start-Sleep -Seconds $offlineWait }

        Write-Step "Copying backend to $remoteTarget"
        $xf = @(Get-KeptFiles $remoteTarget $keepFiles)
        # A copy into the site root must not remove the offline page mid-deploy
        if ($useAppOffline -and -not $targetSubdir) { $xf += 'app_offline.htm' }
        Invoke-Robocopy -Source $buildOut -Destination $remoteTarget -KeepDirs $keepDirs -KeepFiles $xf
    } finally {
        if ($useAppOffline) {
            Write-Step 'Bringing site back online'
            Remove-Item $appOffline -ErrorAction SilentlyContinue
        }
    }
} else {
    # ------------------------------------------------------------ over SSH
    $ssh = Get-Setting $cfg 'Ssh' @{}
    $sshHost = Get-Setting $ssh 'Host' $cfg.Server
    $sshUser = Get-Setting $ssh 'User' 'Administrator'
    $sshPort = [int](Get-Setting $ssh 'Port' 22)
    $sshKey = Get-Setting $ssh 'KeyFile' ''
    $sshOptions = @(@(Get-Setting $ssh 'Options' @()) | Where-Object { $_ })
    # Remote scratch folder, forward slashes for scp
    $remoteTemp = ([string](Get-Setting $ssh 'RemoteTemp' 'C:/Windows/Temp')).TrimEnd('/', '\') -replace '\\', '/'

    $sshArgs = @('-p', "$sshPort") + $sshOptions
    $scpArgs = @('-P', "$sshPort") + $sshOptions
    if ($sshKey) {
        $sshArgs += @('-i', $sshKey)
        $scpArgs += @('-i', $sshKey)
    }
    $sshTarget = '{0}@{1}' -f $sshUser, $sshHost
    $remoteZip = "$remoteTemp/$name-deploy.zip"
    $remoteScriptPath = "$remoteTemp/$name-deploy.ps1"

    # The remote command line is not quoted, so these paths must not contain spaces
    if ("$remoteZip$remoteScriptPath" -match '\s') {
        throw "'Name' and Ssh.RemoteTemp must not contain spaces (remote path: $remoteScriptPath)"
    }

    Write-Step 'Packing the build output'
    # scp keeps the file name, so name the local files exactly as they land on the server
    $zipLocal = Join-Path $workDir "$name-deploy.zip"
    $scriptLocal = Join-Path $workDir "$name-deploy.ps1"
    if (Test-Path $zipLocal) { Remove-Item $zipLocal -Force }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [System.IO.Compression.ZipFile]::CreateFromDirectory($buildOut, $zipLocal)
    Write-Host "  $zipLocal ($([math]::Round((Get-Item $zipLocal).Length / 1MB, 1)) MB)"

    Set-Content -Path $scriptLocal -Encoding UTF8 -Value (New-RemoteDeployScript `
            -Zip ($remoteZip -replace '/', '\') `
            -Staging "$($remoteTemp -replace '/', '\')\$name-deploy" `
            -Site $sitePath `
            -Target $targetPath `
            -KeepDirs $keepDirs `
            -KeepFiles $keepFiles `
            -UseAppOffline $useAppOffline `
            -OfflineWait $offlineWait `
            -HealthUrl $(if ($healthEnabled -and $healthFrom -eq 'server') { $healthUrl } else { '' }))

    Write-Step "Uploading to ${sshTarget}:$remoteTemp"
    Invoke-Native scp ($scpArgs + @($zipLocal, $scriptLocal, ('{0}:{1}/' -f $sshTarget, $remoteTemp)))

    # One command, so a password is asked for at most twice (scp + ssh). Use a key to avoid both.
    $remoteCommand = 'powershell -NoProfile -NonInteractive -ExecutionPolicy Bypass -File {0} -Zip {1}' -f `
        ($remoteScriptPath -replace '/', '\'), ($remoteZip -replace '/', '\')
    Write-Step "Deploying on $sshHost"
    Invoke-Native ssh ($sshArgs + @($sshTarget, $remoteCommand))
}

# ---------------------------------------------------------------- verify
if ($healthEnabled -and $healthFrom -eq 'local') {
    Write-Step "Health check $healthUrl"
    $healthy = $false
    for ($i = 1; $i -le 10 -and -not $healthy; $i++) {
        try {
            $healthy = (Invoke-WebRequest $healthUrl -UseBasicParsing -TimeoutSec 15).StatusCode -eq 200
        } catch {
            Write-Host "  attempt $i failed: $($_.Exception.Message)"
            Start-Sleep -Seconds 5
        }
    }
    if (-not $healthy) { throw "Health check failed: $healthUrl" }
}

Write-Host ''
Write-Host 'Backend deployment finished.' -ForegroundColor Green
