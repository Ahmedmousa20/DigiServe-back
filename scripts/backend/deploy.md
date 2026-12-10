# Backend IIS deploy

`deploy.ps1` builds the .NET backend of this repository on your PC and deploys it to an IIS
server over the Windows admin share (`\\<server>\c$`). The server does not need internet
access, and nothing runs on GitHub.

It deploys **whatever is currently checked out**, including uncommitted changes.

The Angular app is deployed separately, by the script in `..\frontend` once it has been
copied into the frontend repo. See `..\README.md` for how the two fit together.

| File                 | Purpose                                                          |
| :------------------- | :--------------------------------------------------------------- |
| `deploy.ps1`         | The script. Generic; no project values inside.                   |
| `deploy.cmd`         | Launcher that bypasses the PowerShell execution policy.          |
| `deploy.config.psd1` | **Project settings.** The only file you edit.                    |

## Quick start

From the repo root (`E:\mjd\latest\mjd-attend-back`):

```bat
scripts\deploy\backend\deploy.cmd
```

If your PC isn't connected to the server share yet, the script asks for a server admin
account, for example `192.168.0.88\Administrator`.

## Common usage

```bat
:: Build and deploy
scripts\backend\deploy.cmd

:: Build only, don't touch the server (check that everything compiles)
scripts\deploy\backend\deploy.cmd -Bui
:: Skip the health check
scripts\backend\deploy.cmd -SkipHealthCheck

:: One-off overrides of the config file
scripts\backend\deploy.cmd -Server 192.168.0.90 -Port 9090
scripts\backend\deploy.cmd -HealthUrl https://dev3pillars.org:8001/swagger/index.html

:: Wait longer for IIS to release the DLLs
scripts\backend\deploy.cmd -OfflineWaitSeconds 30

:: Use another config file (e.g. a second environment)
scripts\backend\deploy.cmd -Config scripts\backend\deploy.production.psd1
```

To pass credentials without the prompt (PowerShell only):

```powershell
.\scripts\deploy\backend\deploy.ps1 -Credential (Get-Credential 192.168.0.88\Administrator)
```

## Configuration (`deploy.config.psd1`)

Relative paths are resolved from the folder that contains the config file.
**An empty value (`''` or `@()`) means "detect it from the repo".**

| Setting              | Current value              | Description                                                                   |
| :------------------- | :------------------------- | :---------------------------------------------------------------------------- |
| `Name`               | `mujdn-api`                | Project name. The local build folder is `%LOCALAPPDATA%\iis-deploy\<Name>`. Keep it different from the frontend's. |
| `Repo`               | `''`                       | Repo to build. Empty = walk up from the script to the first folder with `.git` or a `*.sln`. |
| `Transport`          | `smb`                      | `smb` = the admin share (TCP 445, LAN), `ssh` = zip + scp over SSH (remote VPS). See *Deploying to a remote server over SSH*. |
| `Server`             | `192.168.0.88`             | IIS server host name or IP.                                                   |
| `SitePath`           | `C:\inetpub\wwwroot\mujdn` | Site folder **as seen on the server**. Reached through `\\<Server>\<drive>$\...`. |
| `TargetSubdir`       | `''`                       | Folder inside `SitePath` the API is copied to. `''` = site root.              |
| `Port`               | `8080`                     | Port the IIS site listens on. Used for the health check.                      |
| `UseAppOffline`      | `$true`                    | Put `app_offline.htm` in the site folder while copying, so IIS unloads the app and releases the DLLs. |
| `OfflineWaitSeconds` | `10`                       | How long to wait after writing `app_offline.htm` before copying.              |
| `HealthCheck`        | `$true`                    | Check the site after the deploy.                                              |
| `HealthPath`         | `/healthcheck`             | Checked at `http://<Server>:<Port><HealthPath>`.                              |
| `KeepFiles`          | `@('appsettings*.json')`   | Relative to the deploy target, wildcards allowed. Existing server files are never overwritten or deleted. |
| `KeepDirs`           | `@('logs', 'wwwroot')`     | Relative to the deploy target. Never touched. **`wwwroot` holds the Angular app — leave it here or a backend deploy wipes it.** |
| `Project`            | `WebApi\WebApi.csproj`     | Project to `dotnet publish`, relative to `Repo`. `''` = the single `Microsoft.NET.Sdk.Web` project in the repo. |
| `Configuration`      | `Release`                  | Build configuration.                                                          |
| `Environment`        | `Testing`                  | Written to `ASPNETCORE_ENVIRONMENT` in the published `web.config`. `''` leaves it as is. |
| `PublishArgs`        | `@()`                      | Extra `dotnet publish` arguments, e.g. `@('-r', 'win-x64', '--self-contained', 'false')`. |

The copy mirrors the build output, so anything on the server that is neither in the build nor
in `KeepFiles` / `KeepDirs` is deleted.

## Deploying to a remote server over SSH

The default transport is the Windows admin share (`\\<Server>\c$`), which needs TCP **445**
open all the way to the server. That works on a LAN, but almost never over the internet: the
VPS firewall blocks it, and most ISPs block outbound 445 as well. The symptom is

```
System error 67 has occurred.
The network name cannot be found.
```

which means "the share could not be reached" — not "wrong password" (that would be error 1326
or 5). For a remote VPS, switch the transport to SSH:

```powershell
Transport = 'ssh'
Ssh       = @{ User = 'Administrator'; Host = ''; Port = 22; KeyFile = ''; Options = @(); RemoteTemp = 'C:/Windows/Temp' }
```

| Setting          | Default            | Description                                                            |
| :--------------- | :----------------- | :---------------------------------------------------------------------- |
| `Transport`      | `smb`              | `smb` = admin share, `ssh` = zip + `scp` + a script run over SSH. Override once with `-Transport ssh`. |
| `Ssh.User`       | `Administrator`    | SSH user. Must be able to write to `SitePath` on the server.           |
| `Ssh.Host`       | `''`               | `''` = the `Server` value.                                             |
| `Ssh.Port`       | `22`               | SSH port.                                                              |
| `Ssh.KeyFile`    | `''`               | Private key. `''` = ssh defaults / agent / password prompt.            |
| `Ssh.Options`    | `@()`              | Extra `ssh`/`scp` options, e.g. `@('-o', 'StrictHostKeyChecking=accept-new')`. |
| `Ssh.RemoteTemp` | `C:/Windows/Temp`  | Scratch folder on the server for the upload. Must not contain spaces.  |
| `HealthFrom`     | `auto`             | `auto` = from the server when the transport is SSH, otherwise from this PC. `server` checks `http://localhost...` over SSH — use it when the site isn't reachable from your network. |

`SitePath`, `TargetSubdir`, `KeepFiles`, `KeepDirs` and `UseAppOffline` mean exactly the same
as with SMB; they are just applied on the server instead of over the share.

### What the SSH transport does

1. Zips the build output into `%LOCALAPPDATA%\iis-deploy\<Name>\<Name>-deploy.zip`.
2. `scp`s the zip **and** a generated one-off script to `Ssh.RemoteTemp`.
3. Runs that script once over `ssh`. On the server it unzips into a staging folder, writes
   `app_offline.htm` if configured, mirrors staging into `SitePath\TargetSubdir` with the same
   `robocopy /MIR` + keep lists, removes `app_offline.htm`, deletes the staging folder, the zip
   and itself, and (with `HealthFrom = server`) runs the health check against `localhost`.

The password is asked for at most twice — once by `scp`, once by `ssh`. Use a key or
`ssh-agent` to avoid both.

### Server setup (once, on the VPS)

In an elevated PowerShell on the server:

```powershell
# OpenSSH Server
Add-WindowsCapability -Online -Name OpenSSH.Server~~~~0.0.1.0
Set-Service sshd -StartupType Automatic
Start-Service sshd

# Let only your office/home IP in (safer than opening 22 to the world)
New-NetFirewallRule -Name sshd -DisplayName 'OpenSSH Server (sshd)' -Enabled True `
    -Direction Inbound -Protocol TCP -Action Allow -LocalPort 22 -RemoteAddress <your-public-ip>
```

Then check from your PC: `Test-NetConnection <server> -Port 22`, and `ssh Administrator@<server>`
once by hand to accept the host key.

Key-based login for an **administrator** account is a special case on Windows — the key goes
into a shared file, not the user's `.ssh` folder:

```powershell
# on the server, with your public key contents
Add-Content C:\ProgramData\ssh\administrators_authorized_keys '<contents of id_ed25519.pub>'
icacls C:\ProgramData\ssh\administrators_authorized_keys /inheritance:r /grant 'Administrators:F' /grant 'SYSTEM:F'
```

Your PC needs the OpenSSH **client** (`ssh`/`scp`), which Windows 10/11 and Server 2019+ ship
by default: `Add-WindowsCapability -Online -Name OpenSSH.Client~~~~0.0.1.0` if missing.

Nothing else has to be open: IIS keeps serving on its own port, and the deploy no longer needs
SMB at all.

## What the script does

1. **Shows the source.** Prints the repo, its branch and last commit, and warns about
   uncommitted changes.
2. **Builds.** `dotnet publish` into `%LOCALAPPDATA%\iis-deploy\<Name>\backend`, then writes
   `ASPNETCORE_ENVIRONMENT` into the published `web.config`.
3. *(`-BuildOnly` stops here.)*
4. **Connects** to `\\<Server>\<drive>$`, asking for credentials if needed.
5. **Takes the site offline.** Writes `app_offline.htm`.
6. **Copies the files** to `SitePath\TargetSubdir` with `robocopy /MIR`, which also deletes
   server files that are no longer in the build, except the keep lists.
7. **Brings the site back online.** Always deletes `app_offline.htm`, even when the copy failed.
8. **Runs the health check.** Calls `http://<Server>:<Port><HealthPath>` up to 10 times and
   fails if it never returns HTTP 200.

Database migrations are applied by the API itself on startup outside Development
(see `WebApi/Program.cs`).

## Prerequisites

**On your PC:** Windows PowerShell 5.1+, git, the .NET SDK.

**On the server:**

- The IIS site, pointing at `SitePath`
- File sharing enabled, with port 445 reachable from your PC
- An administrator account (the `c$` admin share only accepts admins)
- For a first-time setup, put the server-specific config files (the `KeepFiles`) in place on
  the server. Deploys never overwrite them.

## Files that are preserved

| Location on server                        | Why                                         |
| :---------------------------------------- | :------------------------------------------ |
| `mujdn\appsettings*.json` (existing ones) | Server-specific credentials edited by hand. |
| `mujdn\logs\`                             | Server logs.                                |
| `mujdn\wwwroot\`                          | Holds the Angular app, deployed separately. |

> **Adding new config keys:** because `appsettings*.json` is kept, a key that you add to
> `appsettings.Testing.json` in the repo **is not deployed**. Add it on the server by hand too.
>
> A kept file that doesn't exist on the server yet (e.g. a new `appsettings.X.json`) **is** copied.

## Side effects on your PC

The publish goes to `%LOCALAPPDATA%\iis-deploy\<Name>\backend`, which is emptied on every
run. Nothing in the repo is modified, apart from the usual `bin` / `obj` build output.

## Troubleshooting

| Symptom                                            | Fix                                                                                                                                                       |
| :------------------------------------------------- | :---------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `System error 67` / `The network name cannot be found` | TCP 445 is not reachable (typical for a VPS over the internet). Use `Transport = 'ssh'` — see *Deploying to a remote server over SSH*. |
| `Permission denied (publickey,password)`           | Wrong SSH user/key. For an admin account the key belongs in `C:\ProgramData\ssh\administrators_authorized_keys` with the ACLs shown above.                 |
| `scp ... Permission denied` / `No such file`        | `Ssh.RemoteTemp` doesn't exist or isn't writable by `Ssh.User`. Pick a folder that is, without spaces.                                                        |
| `Site folder not found on the server`               | `SitePath` is the path **on the server**, and it must already exist.                                                                                          |
| `'Name' and Ssh.RemoteTemp must not contain spaces` | The remote command line isn't quoted. Rename, or point `RemoteTemp` at e.g. `C:/Windows/Temp`.                                                                |
| `Could not pick the project to publish`            | The repo has several `.csproj` files and none is uniquely web. Set `Project`.                                                                            |
| `Could not find the repo root above ...`           | The script was moved out of the repo. Set `Repo` in the config or pass `-Repo`.                                                                          |
| `Could not connect to \\<Server>\c$`               | Check the password and that the account is a server admin. For a local (non-domain) account, set `LocalAccountTokenFilterPolicy=1` on the server, or use the built-in Administrator. Test with `net use \\192.168.0.88\c$ /user:192.168.0.88\Administrator`. |
| Connection times out                               | Port 445 is blocked. Test with `Test-NetConnection 192.168.0.88 -Port 445`, and enable *File and Printer Sharing* in the server firewall.                |
| `robocopy ... failed with exit code 8` or higher   | Files are still locked. Retry with `-OfflineWaitSeconds 30`, or recycle the app pool on the server.                                                      |
| `Health check failed`                              | Check `Port` and `HealthPath`. Open the URL in a browser, then check the site logs and Event Viewer on the server.                                       |
| Site keeps showing "Site is updating..."           | The script was killed before cleanup. Delete `app_offline.htm` from the site folder on the server.                                                       |
| `running scripts is disabled on this system`       | Use `deploy.cmd` instead of calling the `.ps1` directly.                                                                                                 |
| The Angular app disappeared after a deploy         | `'wwwroot'` is missing from `KeepDirs`. Add it and redeploy the frontend.                                                                                |
| Wrong branch deployed                              | The script deploys what is checked out. Run `git switch <branch>` first.                                                                                 |
