# Running Flowable locally on Windows without Docker

Run Flowable as a Java process, start the .NET API, then use [`flowable-smoke-test.ps1`](../scripts/flowable-smoke-test.ps1) to deploy and test the workflows. No Docker, Tomcat, or Maven is needed.

Use **Flowable 6.8.1 and JDK 17** for this backend. The WAR includes Groovy support used by the workflow files. Newer Flowable versions have not been verified against these processes.

This guide uses these addresses throughout:

| Service | Address |
|---|---|
| Flowable REST | `http://localhost:8081/flowable-rest/service/` |
| .NET API | `http://localhost:5000` |
| API Swagger | `http://localhost:5000/swagger` |

Run the commands in **PowerShell**. Examples assume the backend is at `D:\3Pillars Company\scega\eservice_backend`; replace that path with your clone's location.

## 1. Install Java and download Flowable

Install a JDK:

```powershell
winget install --id EclipseAdoptium.Temurin.17.JDK -e
```

Open a new PowerShell terminal and confirm Java is available:

```powershell
java -version
```

It should report Java 17. Download the REST application once:

```powershell
$dir = "C:\flowable"
New-Item -ItemType Directory -Force $dir | Out-Null
Invoke-WebRequest `
  -Uri "https://repo1.maven.org/maven2/org/flowable/flowable-app-rest/6.8.1/flowable-app-rest-6.8.1.war" `
  -OutFile "$dir\flowable-rest.war"
```

The deployment script works with PowerShell 5.1 and 7+. It uses `curl.exe`, which ships with Windows 10/11.

## 2. Configure Flowable and choose its database

Create `C:\flowable\application.properties` with the following content. Ensure the filename is **application.properties**, not `application.properties.txt`.

```properties
server.port=8081

# Local H2 file database; survives restarts
spring.datasource.driver-class-name=org.h2.Driver
spring.datasource.url=jdbc:h2:C:/flowable/db/flowable;DB_CLOSE_DELAY=-1;AUTO_SERVER=TRUE
spring.datasource.username=flowable
spring.datasource.password=flowable

# REST credentials used by the backend and the deployment script
flowable.rest.app.admin.user-id=rest-admin
flowable.rest.app.admin.password=test
flowable.rest.app.create-demo-definitions=false

# Create/update Flowable's tables in the configured database
flowable.database-schema-update=true
flowable.async-executor-activate=true
flowable.history-level=activity

spring.datasource.hikari.minimumIdle=1
spring.datasource.hikari.maximumPoolSize=5
```

### Where is the database?

With the configuration above, Flowable creates **`C:\flowable\db\flowable.mv.db`** on first startup. H2 is an embedded database, so there is no separate database service to install. Other files such as `.lock.db` and `.trace.db` may appear alongside the main file.

Flowable stores deployed workflow definitions, process instances, tasks, history, and its REST user in this database. Stop Flowable before copying the H2 files for a backup. Deleting them resets your local engine and loses its workflow data.

There are two independent database connections:

| Component | Configuration | Stores |
|---|---|---|
| Flowable Java server | `C:\flowable\application.properties` → `spring.datasource.*` | Workflow definitions, instances, tasks, and engine history |
| .NET backend | `ConnectionStrings:myConnection` in its appsettings or environment | SCEGA application data |

Changing the backend connection string does not change Flowable's database. `FlowableConfiguration:BaseUrl` tells the backend where the Flowable REST server is; it is not a database connection.

**Want to use your own SQL Server database?** Follow [Use your own SQL Server database](#use-your-own-sql-server-database) before starting Flowable. Otherwise, keep H2 and continue below.

## 3. Start Flowable

For H2, run this in **terminal 1**:

```powershell
cd C:\flowable
java -Xms128m -Xmx512m -XX:MaxMetaspaceSize=256m -jar flowable-rest.war
```

For SQL Server, use the Java command in the [SQL Server section](#use-your-own-sql-server-database) instead; it includes the database driver.

Leave the terminal running and wait for the application to finish starting. The first startup creates the tables and REST admin user. Spring Boot reads `application.properties` from the working directory, which is why `cd C:\flowable` matters. You can also append `--spring.config.additional-location=file:C:/flowable/application.properties` to either startup command.

## 4. Start the backend on port 5000

In **terminal 2**:

```powershell
cd "D:\3Pillars Company\scega\eservice_backend"
$env:FlowableConfiguration__BaseUrl = "http://localhost:8081/flowable-rest/service/"
dotnet run --project eservice.api --launch-profile http -- --urls "http://localhost:5000"
```

Leave this terminal running too. The backend also needs access to its configured SCEGA SQL Server database; see the [backend README](../README.md).

`--launch-profile http` selects Development. The final `-- --urls` overrides the profile's default port 5003 so that the API and workflow callbacks use port 5000 consistently. Avoid `--no-launch-profile` unless you explicitly set `ASPNETCORE_ENVIRONMENT=Development`; otherwise the backend can load the wrong environment settings.

Open <http://localhost:5000/swagger> or <http://localhost:5000/api/healthcheck>. Configure the frontends to call this API address as well.

## 5. Deploy and test with one script

In **terminal 3**, run:

```powershell
cd "D:\3Pillars Company\scega\eservice_backend\scripts"
.\flowable-smoke-test.ps1 -Deploy -FlowablePort 8081 -ApiPort 5000
```

Use this command for your first deployment, after changing the BPMN files or API port, and after switching to an empty Flowable database.

The script:

1. Checks the Flowable port and REST credentials.
2. Copies the four Development BPMN files into `C:\flowable\bpmn`, rewrites Docker callback URLs to `http://localhost:5000`, and uploads them. The repository files stay unchanged.
3. Confirms all four process definitions exist, then reads back the new-request definition to check its callback target.
4. Checks that the API port is listening.
5. Starts a temporary new-request process, checks it reaches `employeeReviewTask`, then deletes the running test instance.

The four definition keys are `applicant_new_request_workflow`, `applicant_modification_request_workflow`, `applicant_cancellation_request_workflow`, and `applicant_visa_request_workflow`.

Successful output includes:

```text
[PASS] Flowable port 8081 is listening
[PASS] REST auth as 'rest-admin' works
[PASS] Deployed 4 BPMN file(s)
[PASS] All 4 process definitions deployed
[PASS] Deployed callbacks target http://localhost:5000
[PASS] API port 5000 is listening (webhook target)
[PASS] Process instance started
[PASS] Instance is waiting on employeeReviewTask
[PASS] Test instance deleted
All 9 checks passed
```

Read any `FAIL` or `WARN` lines even if the script exits successfully. For example, an unavailable API produces a warning: Flowable can start the test process, but real decisions need the API for callbacks.

**This default test writes to Flowable's database**, including when Flowable uses SQL Server. It does not fire a decision callback or write SCEGA application data. Deleting the test instance can leave history according to the engine's history settings.

Use `-Deploy` only against your local engine. The generated callbacks target `localhost` from Flowable's machine; they are not suitable for the shared dev/test server.

## 6. Everyday testing and changes

Once the workflows are deployed, start Flowable and the API, then run the script **without `-Deploy`** to test the existing deployment:

```powershell
cd "D:\3Pillars Company\scega\eservice_backend\scripts"
.\flowable-smoke-test.ps1 -FlowablePort 8081 -ApiPort 5000
```

Expect eight passing checks when both services are up. Omitting `-Deploy` avoids creating another workflow definition version on every test.

| Option | When to use it |
|---|---|
| `-Deploy` | Deploy/redeploy all four workflows, then run the checks |
| `-FlowablePort 8081 -ApiPort 5000` | Explicitly match the running services; the script's API port default is **5003** |
| `-User <user> -Pass <password>` | Use REST credentials other than `rest-admin` / `test` |
| `-KeepInstance` | Leave the temporary instance running for inspection |
| `-BpmnOut <folder>` | Change the generated BPMN output folder |
| `-CompleteTask -ApplicationInboxId <id>` | Approve the temporary process's first review task and send a real callback for that SCEGA inbox record |

Use `-CompleteTask` only with a suitable test record: it can change SCEGA application data, and deleting the temporary Flowable instance does not undo those changes. For a full application check, submit a test request through the external portal and approve it in the internal portal. The normal smoke test checks startup and the first user task; it does not prove that a decision callback succeeds.

If you change the API port, change **both** the backend `--urls` argument and the script's `-ApiPort`, then run with `-Deploy`. Use an HTTP callback address because Flowable's HTTP tasks do not trust the API's development HTTPS certificate.

Redeploying creates a new definition version. Existing process instances keep their previous definition and callback URLs; use a newly submitted request to verify the new version.

## Use your own SQL Server database

These steps replace H2 with an existing SQL Server database for the local Flowable engine. A separate database such as `flowable_local` keeps engine tables separate from SCEGA application tables.

### A. Prepare the connection and driver

Stop Flowable with **Ctrl+C** in its terminal if it is already running, and keep a copy of your existing properties file and H2 data if needed.

Ensure the target database exists. Its SQL login needs access to that database, permission to create/alter Flowable tables during startup, and read/write access afterward. The example below uses **SQL authentication**, with SQL Server reachable over TCP; use the actual TCP port for your instance rather than assuming 1433.

Download the [Microsoft JDBC driver for SQL Server](https://learn.microsoft.com/en-us/sql/connect/jdbc/download-microsoft-jdbc-driver-for-sql-server). Extract the download and copy the **`mssql-jdbc-<version>.jre11.jar`** into `C:\flowable\lib`. The `jre11` build supports JDK 17. The Flowable WAR used here bundles H2's driver; adding the SQL Server driver is a separate step.

Create the driver folder if needed:

```powershell
New-Item -ItemType Directory -Force "C:\flowable\lib" | Out-Null
```

### B. Replace the datasource settings

In `C:\flowable\application.properties`, replace the four H2 `spring.datasource.*` connection settings with:

```properties
spring.datasource.driver-class-name=com.microsoft.sqlserver.jdbc.SQLServerDriver
spring.datasource.url=jdbc:sqlserver://localhost:1433;databaseName=flowable_local;encrypt=true;trustServerCertificate=true
spring.datasource.username=YOUR_SQL_LOGIN
spring.datasource.password=YOUR_SQL_PASSWORD
```

Replace the host, port, database name, and credentials. `trustServerCertificate=true` is for local development with a self-signed server certificate; use certificate validation for a deployed server. See Microsoft's [JDBC connection URL guide](https://learn.microsoft.com/en-us/sql/connect/jdbc/building-the-connection-url) for named instances and Windows authentication, which requires additional setup.

Keep the other settings from step 2, including `server.port=8081` and `flowable.database-schema-update=true`. Flowable creates its own tables in the existing database on startup; you do not run this backend's EF migrations for those tables. For a shared or deployed database, provision the schema through the team's database change process instead of enabling automatic changes without review.

The SQL login above is **different from** `flowable.rest.app.admin.user-id/password`. Keep the REST credentials aligned with the backend's `FlowableConfiguration` and the script's `-User` / `-Pass` arguments.

### C. Start with the driver, then deploy and test

Run this command in the Flowable terminal:

```powershell
cd C:\flowable
java -Xms128m -Xmx512m -XX:MaxMetaspaceSize=256m -cp "flowable-rest.war;lib/*" org.springframework.boot.loader.WarLauncher
```

This command includes the external driver JARs and starts the launcher used by this **Flowable 6.8.1 WAR**. Use it on subsequent starts too, including in any startup wrapper. The plain `java -jar` command does not add the JARs in `lib` to the classpath.

When startup succeeds, return to steps 4 and 5 to start the API and run the deployment script. In SQL Server Management Studio, refresh the target database's Tables folder; Flowable creates engine tables such as `ACT_RE_PROCDEF` and `ACT_RU_EXECUTION`.

**Changing the connection does not migrate H2 data.** An empty SQL Server database has no previous deployments, running instances, or history. Redeploy the workflows with `-Deploy`; keep the H2 files if you need the old engine data. Existing SCEGA requests tied to old process instance IDs will not automatically connect to new instances. Moving running workflows requires a separate migration plan.

If the Flowable port and REST credentials stay the same, the backend's Flowable settings do not need to change. For another supported database, the same sequence applies with its JDBC driver and connection settings; see [Flowable database configuration](https://www.flowable.com/open-source/docs/bpmn/ch03-Configuration/).

## Troubleshooting

| Symptom | What to check |
|---|---|
| PowerShell blocks the script | If permitted by your workstation policy, run `Set-ExecutionPolicy -Scope Process -ExecutionPolicy RemoteSigned` in the script terminal, then retry. Organization policy may require your administrator's help. |
| Flowable port is not listening | Wait for startup to finish or inspect the Java terminal's error. Confirm `server.port=8081` and the script's `-FlowablePort`. |
| Properties seem ignored or the DB is in another folder | Start from `C:\flowable` and check the filename. Append `--spring.config.additional-location=file:C:/flowable/application.properties` to make the location explicit. Without this file, the WAR has its own datasource defaults. |
| SQL Server driver class cannot be loaded | Check that the `jre11` JDBC JAR is in `C:\flowable\lib` and use the `-cp` / `WarLauncher` startup command. |
| SQL Server connection/login/schema creation fails | Check the server's TCP port, SQL authentication settings, database name, user mapping, and table creation permissions. |
| REST returns 401 | Check the backend and script REST credentials. The REST admin is created on first initialization; editing the bootstrap password later does not change an existing user. Use the existing credentials or update that user through Flowable's user management API. Do not delete the database to fix an authentication error. |
| Missing definitions or callbacks still target Docker | Run the script with `-Deploy -FlowablePort 8081 -ApiPort 5000`. |
| API port warning or an approval returns 500 | Start the API on the callback port. Redeploy if the port changed, and test with a new request because old instances keep the old callback. |
| Flowable port is already in use | Stop the other instance or choose another `server.port`; update the backend's Flowable URL and script's `-FlowablePort` to match. |
| H2 reports the database is already in use | Check for another Flowable process using the same files. Stop the duplicate process before restarting. |
| Starting a process manually returns 500 | A gateway may reference a missing variable. Use the script, which supplies the start variables, or consult `StartProcessRequestModel.GetVariablesToStartProcess`. |
| Unsupported Java class version | Confirm `java -version` reports JDK 17 in the same terminal used to start Flowable. |

## Optional: keep Flowable running without a terminal

After the foreground startup works, create `C:\flowable\start-flowable.bat` for the H2 setup:

```bat
@echo off
cd /d C:\flowable
javaw -Xms128m -Xmx512m -XX:MaxMetaspaceSize=256m -jar flowable-rest.war
```

For SQL Server, replace the `javaw` line with:

```bat
javaw -Xms128m -Xmx512m -XX:MaxMetaspaceSize=256m -cp "flowable-rest.war;lib/*" org.springframework.boot.loader.WarLauncher
```

Run the wrapper at logon through Windows Task Scheduler if desired. Use the foreground `java` command again when you need to see startup errors. When stopping a background process, identify the Flowable Java process in Task Manager so other Java applications are not stopped.

The REST API reference is at <http://localhost:8081/flowable-rest/docs>. For workflow diagrams and instance inspection, see the [Flowable applications guide](https://www.flowable.com/open-source/docs/bpmn/ch13-Applications).

Related: [backend setup](../README.md) · [deployment/test script](../scripts/flowable-smoke-test.ps1) · [request lifecycle](architecture/request-lifecycle.md) · [integrations](architecture/integrations.md).
