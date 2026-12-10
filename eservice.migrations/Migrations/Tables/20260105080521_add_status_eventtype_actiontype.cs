using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class add_status_eventtype_actiontype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EventType",
                schema: "Services",
                table: "RequestActionLog",
                newName: "FkStatusId");

            migrationBuilder.RenameColumn(
                name: "ActionType",
                schema: "Services",
                table: "RequestActionLog",
                newName: "FkEventTypeId");

            migrationBuilder.AddColumn<int>(
                name: "FkActionTypeId",
                schema: "Services",
                table: "RequestActionLog",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_RequestActionLog_FkActionTypeId",
                schema: "Services",
                table: "RequestActionLog",
                column: "FkActionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestActionLog_FkEventTypeId",
                schema: "Services",
                table: "RequestActionLog",
                column: "FkEventTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_RequestActionLog_EnumValue_FkActionTypeId",
                schema: "Services",
                table: "RequestActionLog",
                column: "FkActionTypeId",
                principalSchema: "Setting",
                principalTable: "EnumValue",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RequestActionLog_EnumValue_FkEventTypeId",
                schema: "Services",
                table: "RequestActionLog",
                column: "FkEventTypeId",
                principalSchema: "Setting",
                principalTable: "EnumValue",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RequestActionLog_EnumValue_FkActionTypeId",
                schema: "Services",
                table: "RequestActionLog");

            migrationBuilder.DropForeignKey(
                name: "FK_RequestActionLog_EnumValue_FkEventTypeId",
                schema: "Services",
                table: "RequestActionLog");

            migrationBuilder.DropIndex(
                name: "IX_RequestActionLog_FkActionTypeId",
                schema: "Services",
                table: "RequestActionLog");

            migrationBuilder.DropIndex(
                name: "IX_RequestActionLog_FkEventTypeId",
                schema: "Services",
                table: "RequestActionLog");

            migrationBuilder.DropColumn(
                name: "FkActionTypeId",
                schema: "Services",
                table: "RequestActionLog");

            migrationBuilder.RenameColumn(
                name: "FkStatusId",
                schema: "Services",
                table: "RequestActionLog",
                newName: "EventType");

            migrationBuilder.RenameColumn(
                name: "FkEventTypeId",
                schema: "Services",
                table: "RequestActionLog",
                newName: "ActionType");
        }
    }
}
