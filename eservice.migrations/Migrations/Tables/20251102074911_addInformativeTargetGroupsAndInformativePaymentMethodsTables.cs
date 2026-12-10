using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class addInformativeTargetGroupsAndInformativePaymentMethodsTables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Informative_Lookup_FkPaymentMethod",
            schema: "Exhibition",
            table: "Informative"
        );

        migrationBuilder.DropForeignKey(
            name: "FK_Informative_Lookup_FkTargetGroups",
            schema: "Exhibition",
            table: "Informative"
        );

        migrationBuilder.DropIndex(name: "IX_Informative_FkPaymentMethod", schema: "Exhibition", table: "Informative");

        migrationBuilder.DropIndex(name: "IX_Informative_FkTargetGroups", schema: "Exhibition", table: "Informative");

        migrationBuilder.DropColumn(name: "FkPaymentMethod", schema: "Exhibition", table: "Informative");

        migrationBuilder.DropColumn(name: "FkTargetGroups", schema: "Exhibition", table: "Informative");

        migrationBuilder.AddColumn<int>(
            name: "FKServiceId",
            schema: "Exhibition",
            table: "Informative",
            type: "int",
            nullable: false,
            defaultValue: 0
        );

        migrationBuilder.AddColumn<string>(
            name: "RequestNumber",
            schema: "Exhibition",
            table: "Informative",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: ""
        );

        migrationBuilder.CreateTable(
            name: "InformativePaymentMethods",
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
                table.PrimaryKey("PK_InformativePaymentMethods", x => x.Id);
                table.ForeignKey(
                    name: "FK_InformativePaymentMethods_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_InformativePaymentMethods_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_InformativePaymentMethods_Informative_FkServiceId",
                    column: x => x.FkServiceId,
                    principalSchema: "Exhibition",
                    principalTable: "Informative",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_InformativePaymentMethods_Lookup_FkPaymentMethod",
                    column: x => x.FkPaymentMethod,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "InformativeTargetGroups",
            schema: "Exhibition",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FkTargetGroup = table.Column<int>(type: "int", nullable: false),
                FkServiceId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InformativeTargetGroups", x => x.Id);
                table.ForeignKey(
                    name: "FK_InformativeTargetGroups_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_InformativeTargetGroups_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_InformativeTargetGroups_Informative_FkServiceId",
                    column: x => x.FkServiceId,
                    principalSchema: "Exhibition",
                    principalTable: "Informative",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
                table.ForeignKey(
                    name: "FK_InformativeTargetGroups_Lookup_FkTargetGroup",
                    column: x => x.FkTargetGroup,
                    principalSchema: "Lookup",
                    principalTable: "Lookup",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_InformativePaymentMethods_CreationUserId",
            schema: "Exhibition",
            table: "InformativePaymentMethods",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_InformativePaymentMethods_FkPaymentMethod",
            schema: "Exhibition",
            table: "InformativePaymentMethods",
            column: "FkPaymentMethod"
        );

        migrationBuilder.CreateIndex(
            name: "IX_InformativePaymentMethods_FkServiceId",
            schema: "Exhibition",
            table: "InformativePaymentMethods",
            column: "FkServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_InformativePaymentMethods_LastUpdateUserId",
            schema: "Exhibition",
            table: "InformativePaymentMethods",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_InformativeTargetGroups_CreationUserId",
            schema: "Exhibition",
            table: "InformativeTargetGroups",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_InformativeTargetGroups_FkServiceId",
            schema: "Exhibition",
            table: "InformativeTargetGroups",
            column: "FkServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_InformativeTargetGroups_FkTargetGroup",
            schema: "Exhibition",
            table: "InformativeTargetGroups",
            column: "FkTargetGroup"
        );

        migrationBuilder.CreateIndex(
            name: "IX_InformativeTargetGroups_LastUpdateUserId",
            schema: "Exhibition",
            table: "InformativeTargetGroups",
            column: "LastUpdateUserId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "InformativePaymentMethods", schema: "Exhibition");

        migrationBuilder.DropTable(name: "InformativeTargetGroups", schema: "Exhibition");

        migrationBuilder.DropColumn(name: "FKServiceId", schema: "Exhibition", table: "Informative");

        migrationBuilder.DropColumn(name: "RequestNumber", schema: "Exhibition", table: "Informative");

        migrationBuilder.AddColumn<int>(
            name: "FkPaymentMethod",
            schema: "Exhibition",
            table: "Informative",
            type: "int",
            nullable: true
        );

        migrationBuilder.AddColumn<int>(
            name: "FkTargetGroups",
            schema: "Exhibition",
            table: "Informative",
            type: "int",
            nullable: true
        );

        migrationBuilder.CreateIndex(
            name: "IX_Informative_FkPaymentMethod",
            schema: "Exhibition",
            table: "Informative",
            column: "FkPaymentMethod"
        );

        migrationBuilder.CreateIndex(
            name: "IX_Informative_FkTargetGroups",
            schema: "Exhibition",
            table: "Informative",
            column: "FkTargetGroups"
        );

        migrationBuilder.AddForeignKey(
            name: "FK_Informative_Lookup_FkPaymentMethod",
            schema: "Exhibition",
            table: "Informative",
            column: "FkPaymentMethod",
            principalSchema: "Lookup",
            principalTable: "Lookup",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict
        );

        migrationBuilder.AddForeignKey(
            name: "FK_Informative_Lookup_FkTargetGroups",
            schema: "Exhibition",
            table: "Informative",
            column: "FkTargetGroups",
            principalSchema: "Lookup",
            principalTable: "Lookup",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict
        );
    }
}
