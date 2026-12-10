using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seed;

/// <inheritdoc />
public partial class seedRequestBasicApprovedViaEmployeeOrLicenseManagerInEnumValue : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AccountPrice",
            schema: "Payment",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FkEntityTypeId = table.Column<int>(type: "int", nullable: false),
                Price = table.Column<double>(type: "float", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccountPrice", x => x.Id);
                table.ForeignKey(
                    name: "FK_AccountPrice_AspNetInternalUserProfile_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetInternalUserProfile",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccountPrice_AspNetInternalUserProfile_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetInternalUserProfile",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_AccountPrice_EntityTypes_FkEntityTypeId",
                    column: x => x.FkEntityTypeId,
                    principalSchema: "Setting",
                    principalTable: "EntityTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.InsertData(
            schema: "Payment",
            table: "AccountPrice",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "FkEntityTypeId",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Price",
            },
            values: new object[,]
            {
                { 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null, null, 500.0 },
                { 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, null, null, 500.0 },
                { 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, null, null, 500.0 },
                { 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4, null, null, 500.0 },
                { 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5, null, null, 500.0 },
                { 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6, null, null, 500.0 },
                { 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7, null, null, 500.0 },
                { 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8, null, null, 500.0 },
                { 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9, null, null, 500.0 },
                { 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10, null, null, 500.0 },
                { 11, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11, null, null, 500.0 },
            }
        );

        migrationBuilder.InsertData(
            schema: "Setting",
            table: "EnumValue",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "Email",
                "FkEnumMainId",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Name",
                "NameAr",
            },
            values: new object[]
            {
                88,
                new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                null,
                null,
                13,
                true,
                null,
                null,
                "The request has been approved via employee or manager",
                " موافقة على الطلب من خلال الموظف او مدير التراخيص",
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccountPrice_CreationUserId",
            schema: "Payment",
            table: "AccountPrice",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccountPrice_FkEntityTypeId",
            schema: "Payment",
            table: "AccountPrice",
            column: "FkEntityTypeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_AccountPrice_LastUpdateUserId",
            schema: "Payment",
            table: "AccountPrice",
            column: "LastUpdateUserId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "AccountPrice", schema: "Payment");

        migrationBuilder.DeleteData(schema: "Setting", table: "EnumValue", keyColumn: "Id", keyValue: 88);
    }
}
