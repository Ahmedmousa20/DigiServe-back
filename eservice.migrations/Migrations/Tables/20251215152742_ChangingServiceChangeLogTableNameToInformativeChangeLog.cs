using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class ChangingServiceChangeLogTableNameToInformativeChangeLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "ServiceChangeLog", schema: "Log");

            migrationBuilder.CreateTable(
                name: "InformativeChangeLog",
                schema: "Log",
                columns: table => new
                {
                    TRowNumber = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestID = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    FKStatusNew = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    FKStatusOld = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    FieldName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    FieldValueWas = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FieldValueIs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ChangeUserID = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ChangeUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    RequestType = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    TableName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IsAttachment = table.Column<bool>(type: "bit", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InformativeChangeLog", x => x.TRowNumber);
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "InformativeChangeLog", schema: "Log");

            migrationBuilder.CreateTable(
                name: "ServiceChangeLog",
                schema: "Log",
                columns: table => new
                {
                    TRowNumber = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChangeUserID = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ChangeUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FKStatusNew = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    FKStatusOld = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    FieldName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    FieldValueIs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FieldValueWas = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsAttachment = table.Column<bool>(type: "bit", nullable: true),
                    RequestID = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RequestType = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    TableName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    TransactionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceChangeLog", x => x.TRowNumber);
                }
            );
        }
    }
}
