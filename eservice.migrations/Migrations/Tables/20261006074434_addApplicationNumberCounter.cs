using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addApplicationNumberCounter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ApplicationNumberCounter",
                schema: "Services",
                columns: table => new
                {
                    Prefix = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    LastSeq = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationNumberCounter", x => new { x.Prefix, x.Year });
                });

            // Start every counter at the highest number already issued so existing requests are never duplicated.
            migrationBuilder.Sql(
                """
                INSERT INTO [Services].[ApplicationNumberCounter] ([Prefix], [Year], [LastSeq])
                SELECT p.[Prefix], p.[Year], MAX(p.[Seq])
                FROM (
                    -- The CASE guards (not the WHERE clause) keep LEFT/SUBSTRING from receiving a negative length on
                    -- non-standard numbers, since SQL Server may evaluate these expressions before filtering.
                    SELECT
                        CASE WHEN d.[Pos] > 5 THEN LEFT(r.[ApplicationNumber], d.[Pos] - 5) END                          AS [Prefix],
                        CASE WHEN d.[Pos] > 5 AND SUBSTRING(r.[ApplicationNumber], d.[Pos] - 4, 4) NOT LIKE '%[^0-9]%'
                             THEN TRY_CAST(SUBSTRING(r.[ApplicationNumber], d.[Pos] - 4, 4) AS int) END                  AS [Year],
                        CASE WHEN d.[Pos] > 5 AND SUBSTRING(r.[ApplicationNumber], d.[Pos] + 1, 20) LIKE '[0-9]%'
                             THEN TRY_CAST(SUBSTRING(r.[ApplicationNumber], d.[Pos] + 1, 20) AS bigint) END              AS [Seq]
                    FROM [Services].[ApplicationInboxRequest] r
                    CROSS APPLY (SELECT CHARINDEX('-', r.[ApplicationNumber]) AS [Pos]) d
                    WHERE r.[ApplicationNumber] IS NOT NULL
                ) p
                WHERE p.[Year] IS NOT NULL
                  AND p.[Seq] IS NOT NULL
                  AND p.[Prefix] NOT LIKE '%[^A-Za-z]%'
                  AND LEN(p.[Prefix]) <= 10
                GROUP BY p.[Prefix], p.[Year];
                """
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApplicationNumberCounter",
                schema: "Services");
        }
    }
}
