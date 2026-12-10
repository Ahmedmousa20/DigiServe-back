# Settings for deploy.ps1 in THIS repository (the MJD Attendance API).
# Relative paths are resolved from the folder that contains this file.
# An empty value ('' or @()) means "work it out from the repo".
@{
    # Used for the local build folder: %LOCALAPPDATA%\iis-deploy\<Name>
    Name               = 'eserv_backend'

    # Repo to build. '' = the repo this script lives in.
    Repo               = ''

    # ---------------------------------------------------------------- server
    Server             = '46.225.174.82'
    # Site folder as seen on the server; deployed through \\<Server>\<drive>$\...
    SitePath           = 'C:\inetpub\wwwroot\Scega\scega_eservice\eserv_backend'
    # Folder inside SitePath the API is deployed to ('' = site root)
    TargetSubdir       = ''
    # Put app_offline.htm in the site folder while copying (ASP.NET Core apps)
    UseAppOffline      = $true
    OfflineWaitSeconds = 10
    # Port the IIS site listens on
    Port               = 8001

    # ---------------------------------------------------------------- transport
    # How the files reach the server:
    #   'smb' - \\<Server>\<drive>$ admin share. Needs TCP 445 open to the server
    #           (fine on a LAN, usually blocked over the internet).
    #   'ssh' - zip + scp + a short script run over SSH. Needs OpenSSH Server on the
    #           VPS and its port open. See deploy.md.
    Transport          = 'ssh'
    Ssh                = @{
        User       = 'Administrator'
        # '' = the Server value above
        Host       = ''
        Port       = 22
        # Private key for key-based login ('' = ssh defaults / agent / password prompt)
        KeyFile    = ''
        # Extra ssh/scp options, e.g. @('-o', 'StrictHostKeyChecking=accept-new')
        Options    = @()
        # Scratch folder on the server for the upload. No spaces.
        RemoteTemp = 'C:/Windows/Temp'
    }

    # ---------------------------------------------------------------- health check
    # After deploying, GET http://<Server>:<Port><HealthPath> until it returns 200
    HealthCheck        = $true
    HealthPath         = '/healthcheck'
    # Where the health check runs: 'auto' (server for ssh, local for smb), 'local' or 'server'.
    # 'server' checks http://localhost... over SSH, for a site that is not reachable from here.
    HealthFrom         = 'auto'

    # ---------------------------------------------------------------- what to preserve
    # Relative to the deploy target. The copy mirrors the build output, so anything on the
    # server that is not listed here and not in the build is deleted.
    # Existing files matching KeepFiles are never overwritten or deleted.
    KeepFiles          = @('appsettings*.json', 'web.config')
    # KeepDirs are never touched. 'wwwroot' holds the Angular app, deployed separately by
    # the frontend script in the frontend repo - leave it here or this deploy wipes it.
    KeepDirs           = @('logs', 'wwwroot')

    # ---------------------------------------------------------------- build
    # Project to publish, relative to Repo. '' = the single ASP.NET Core project found.
    Project            = 'eservice.api\eservice.Webapi.csproj'
    Configuration      = 'Release'
    # Written to ASPNETCORE_ENVIRONMENT in the published web.config ('' = leave as is)
    Environment        = 'Testing'
    # Extra arguments for dotnet publish, e.g. @('-r', 'win-x64', '--self-contained', 'false')
    PublishArgs        = @()
}
