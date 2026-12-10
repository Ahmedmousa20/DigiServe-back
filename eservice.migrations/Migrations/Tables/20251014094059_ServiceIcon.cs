using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class ServiceIcon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Service_Service_ParentServiceId",
                schema: "Master",
                table: "Service"
            );

            migrationBuilder.DropPrimaryKey(name: "PK_ServiceEntityType", schema: "Master", table: "ServiceEntityType");

            migrationBuilder.AddColumn<string>(
                name: "Icon",
                schema: "Master",
                table: "Service",
                type: "nvarchar(1500)",
                maxLength: 1500,
                nullable: true
            );

            migrationBuilder.AddPrimaryKey(
                name: "PK_ServiceEntityType",
                schema: "Master",
                table: "ServiceEntityType",
                column: "Id"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Service_Service_ParentServiceId",
                schema: "Master",
                table: "Service",
                column: "ParentServiceId",
                principalSchema: "Master",
                principalTable: "Service",
                principalColumn: "Id"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Service_Service_ParentServiceId",
                schema: "Master",
                table: "Service"
            );

            migrationBuilder.DropPrimaryKey(name: "PK_ServiceEntityType", schema: "Master", table: "ServiceEntityType");

            migrationBuilder.DropIndex(
                name: "IX_ServiceEntityType_FkServiceId",
                schema: "Master",
                table: "ServiceEntityType"
            );

            migrationBuilder.DropColumn(name: "Icon", schema: "Master", table: "Service");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ServiceEntityType",
                schema: "Master",
                table: "ServiceEntityType",
                columns: new[] { "FkServiceId", "FkEntityTypeId" }
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Service_Service_ParentServiceId",
                schema: "Master",
                table: "Service",
                column: "ParentServiceId",
                principalSchema: "Master",
                principalTable: "Service",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict
            );
        }
    }
}
