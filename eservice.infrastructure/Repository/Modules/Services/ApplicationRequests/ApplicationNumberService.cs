using System.Data;
using Infrastructure.Persistence.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Options;
using static core.Enum.Enum;

namespace infra.Repository.Modules.Services.ApplicationRequests;

/// <summary>
/// Allocates application numbers from the <c>Services.ApplicationNumberCounter</c> table using a single atomic
/// <c>UPDATE ... OUTPUT</c>, so concurrent requests can never receive the same number.
/// <para>
/// The counter is incremented on its own short-lived connection/transaction (not the handler's transaction) so the row
/// lock is released immediately instead of serializing every request until its handler commits. The trade-off is that
/// a request that fails after allocating a number leaves a gap in the sequence.
/// </para>
/// </summary>
public sealed partial class ApplicationNumberService(
    ApplicationDBContext context,
    IOptions<ApplicationNumberConfiguration> options
) : IApplicationNumberService
{
    private const int MaxPrefixLength = 10;

    // Creates the counter row (seeded from the highest number already in the inbox) the first time a prefix/year pair
    // is used. Guarded by an app lock so concurrent first calls cannot both seed it; sp_getapplock reports a timeout
    // through its return code rather than an error, so that is turned into one here.
    private const string EnsureCounterRowSql = """
        DECLARE @resource nvarchar(100) = N'ApplicationNumberCounter:' + @prefix + CAST(@year AS nvarchar(4));
        DECLARE @lock int;
        EXEC @lock = sp_getapplock @Resource = @resource, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 15000;

        IF @lock < 0
        BEGIN
            ROLLBACK;
            THROW 51000, N'Could not acquire the application number counter lock.', 1;
        END

        IF NOT EXISTS (SELECT 1 FROM [Services].[ApplicationNumberCounter] WHERE [Prefix] = @prefix AND [Year] = @year)
        BEGIN
            INSERT INTO [Services].[ApplicationNumberCounter] ([Prefix], [Year], [LastSeq])
            SELECT @prefix, @year, ISNULL(MAX(TRY_CAST(SUBSTRING([ApplicationNumber], LEN(@prefix) + 6, 20) AS bigint)), 0)
            FROM [Services].[ApplicationInboxRequest]
            WHERE [ApplicationNumber] LIKE @prefix + CAST(@year AS nvarchar(4)) + N'-%';
        END
        """;

    // Numbers below @first belong to legacy/migrated requests, so the sequence jumps to @first instead of continuing
    // from them.
    private const string IncrementSql = """
        UPDATE [Services].[ApplicationNumberCounter]
        SET @seq = [LastSeq] = CASE WHEN [LastSeq] < @first THEN @first ELSE [LastSeq] + 1 END
        WHERE [Prefix] = @prefix AND [Year] = @year;
        """;

    // First statement is the hot path; the counter row is only missing the first time a prefix/year pair is used.
    private const string NextSequenceSql = $"""
        SET XACT_ABORT ON;
        BEGIN TRAN;

        DECLARE @seq bigint;

        {IncrementSql}

        IF @seq IS NULL
        BEGIN
            {EnsureCounterRowSql}

            {IncrementSql}
        END

        COMMIT;
        SELECT @seq;
        """;

    // Runs inside the caller's transaction. The app lock (owner = Transaction) is held until that transaction commits or
    // rolls back, so every allocation of this prefix/year is serialized until its row is committed, and MAX() over the
    // inbox therefore sees every number in use. READCOMMITTEDLOCK makes the read wait for (and then see) in-flight
    // changes such as a draft moving to the other prefix, even under read-committed snapshot. The counter row is kept in
    // step for reporting and for the first-use seeding in NextAsync.
    private const string NextInTransactionSql = """
        DECLARE @resource nvarchar(100) = N'ApplicationNumberCounter:' + @prefix + CAST(@year AS nvarchar(4));
        DECLARE @lock int;
        EXEC @lock = sp_getapplock @Resource = @resource, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 15000;

        IF @lock < 0
            THROW 51000, N'Could not acquire the application number counter lock.', 1;

        DECLARE @last bigint = (
            SELECT MAX(TRY_CAST(SUBSTRING([ApplicationNumber], LEN(@prefix) + 6, 20) AS bigint))
            FROM [Services].[ApplicationInboxRequest] WITH (READCOMMITTEDLOCK)
            WHERE [ApplicationNumber] LIKE @prefix + CAST(@year AS nvarchar(4)) + N'-%'
        );

        DECLARE @seq bigint = CASE WHEN ISNULL(@last, 0) < @first THEN @first ELSE @last + 1 END;

        UPDATE [Services].[ApplicationNumberCounter] SET [LastSeq] = @seq WHERE [Prefix] = @prefix AND [Year] = @year;
        IF @@ROWCOUNT = 0
            INSERT INTO [Services].[ApplicationNumberCounter] ([Prefix], [Year], [LastSeq]) VALUES (@prefix, @year, @seq);

        SELECT @seq;
        """;

    public async Task<string> NextInTransactionAsync(
        ServiceType serviceType,
        ApplicationProcessType applicationProcessType,
        LocationCategory? locationCategory = null,
        CancellationToken cancellationToken = default
    )
    {
        var transaction =
            context.Database.CurrentTransaction?.GetDbTransaction()
            ?? throw new InvalidOperationException(
                $"{nameof(NextInTransactionAsync)} must be called inside an open transaction on the DbContext."
            );

        string prefix = serviceType.GetPrefix(applicationProcessType, locationCategory);
        int year = DateTime.UtcNow.Year;

        var connection = (SqlConnection)context.Database.GetDbConnection();
        await using var command = CreateCommand(connection, NextInTransactionSql, prefix, year);
        command.Transaction = (SqlTransaction)transaction;
        command.Parameters.Add(new SqlParameter("@first", SqlDbType.BigInt) { Value = options.Value.FirstSequence });

        var sequence = (long)(await command.ExecuteScalarAsync(cancellationToken))!;

        return $"{prefix}{year}-{sequence}";
    }

    public async Task<string> NextAsync(
        ServiceType serviceType,
        ApplicationProcessType applicationProcessType,
        LocationCategory? locationCategory = null,
        CancellationToken cancellationToken = default
    )
    {
        string prefix = serviceType.GetPrefix(applicationProcessType, locationCategory);
        int year = DateTime.UtcNow.Year;

        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = CreateCommand(connection, NextSequenceSql, prefix, year);
        command.Parameters.Add(new SqlParameter("@first", SqlDbType.BigInt) { Value = options.Value.FirstSequence });

        var sequence = (long)(await command.ExecuteScalarAsync(cancellationToken))!;

        return $"{prefix}{year}-{sequence}";
    }

    private async Task<SqlConnection> OpenConnectionAsync(CancellationToken cancellationToken)
    {
        var connectionString =
            context.Database.GetConnectionString()
            ?? throw new InvalidOperationException("Database connection string is not configured.");

        var connection = new SqlConnection(connectionString);
        try
        {
            await connection.OpenAsync(cancellationToken);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }

    private static SqlCommand CreateCommand(SqlConnection connection, string sql, string prefix, int year)
    {
        var command = new SqlCommand(sql, connection);
        command.Parameters.Add(new SqlParameter("@prefix", SqlDbType.NVarChar, MaxPrefixLength) { Value = prefix });
        command.Parameters.Add(new SqlParameter("@year", SqlDbType.Int) { Value = year });
        return command;
    }
}
