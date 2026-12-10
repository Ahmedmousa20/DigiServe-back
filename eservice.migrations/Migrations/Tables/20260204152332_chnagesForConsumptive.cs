using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class chnagesForConsumptive : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "EventUInternationalOccurrencesPerYear",
            schema: "Exhibition",
            table: "Consumptive"
        );

        migrationBuilder.AddColumn<string>(
            name: "OtherPaymentMethod",
            schema: "Exhibition",
            table: "Consumptive",
            type: "nvarchar(max)",
            nullable: true
        );

        migrationBuilder.CreateTable(
            name: "ConsumptiveAttendanceType",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FkAttendanceType = table.Column<int>(type: "int", nullable: true),
                FkConsumptiveId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConsumptiveAttendanceType", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConsumptiveAttendanceType_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveAttendanceType_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveAttendanceType_Consumptive_FkConsumptiveId",
                    column: x => x.FkConsumptiveId,
                    principalSchema: "Exhibition",
                    principalTable: "Consumptive",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConsumptiveAttendanceType_Lookup_FkAttendanceType",
                    column: x => x.FkAttendanceType,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ConsumptivePaymentMethods",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FkPaymentMethod = table.Column<int>(type: "int", nullable: true),
                FkServiceId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConsumptivePaymentMethods", x => x.Id);
                table.ForeignKey(
                    name: "FK_ConsumptivePaymentMethods_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptivePaymentMethods_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_ConsumptivePaymentMethods_Consumptive_FkServiceId",
                    column: x => x.FkServiceId,
                    principalSchema: "Exhibition",
                    principalTable: "Consumptive",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_ConsumptivePaymentMethods_Lookup_FkPaymentMethod",
                    column: x => x.FkPaymentMethod,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveAttendanceType_CreationUserId",
            schema: "Exhibition",
            table: "ConsumptiveAttendanceType",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveAttendanceType_FkAttendanceType",
            schema: "Exhibition",
            table: "ConsumptiveAttendanceType",
            column: "FkAttendanceType"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveAttendanceType_FkConsumptiveId",
            schema: "Exhibition",
            table: "ConsumptiveAttendanceType",
            column: "FkConsumptiveId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptiveAttendanceType_LastUpdateUserId",
            schema: "Exhibition",
            table: "ConsumptiveAttendanceType",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptivePaymentMethods_CreationUserId",
            schema: "Exhibition",
            table: "ConsumptivePaymentMethods",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptivePaymentMethods_FkPaymentMethod",
            schema: "Exhibition",
            table: "ConsumptivePaymentMethods",
            column: "FkPaymentMethod"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptivePaymentMethods_FkServiceId",
            schema: "Exhibition",
            table: "ConsumptivePaymentMethods",
            column: "FkServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ConsumptivePaymentMethods_LastUpdateUserId",
            schema: "Exhibition",
            table: "ConsumptivePaymentMethods",
            column: "LastUpdateUserId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ConsumptiveAttendanceType", schema: "Exhibition");

        migrationBuilder.DropTable(name: "ConsumptivePaymentMethods", schema: "Exhibition");

        migrationBuilder.DropColumn(name: "OtherPaymentMethod", schema: "Exhibition", table: "Consumptive");

        migrationBuilder.AddColumn<int>(
            name: "EventUInternationalOccurrencesPerYear",
            schema: "Exhibition",
            table: "Consumptive",
            type: "int",
            nullable: false,
            defaultValue: 0
        );
    }
}
