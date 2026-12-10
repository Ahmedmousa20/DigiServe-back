using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class Add_Manager_GeneralManager_Employee_Ids : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RequestAssigneeName",
                schema: "Services",
                table: "ApplicationInboxRequest",
                newName: "ManagerLicenceUserId");

            migrationBuilder.RenameColumn(
                name: "ManagerName",
                schema: "Services",
                table: "ApplicationInboxRequest",
                newName: "ManagerLicenceNameEn");

            migrationBuilder.AddColumn<string>(
                name: "EmployeeNameAr",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeNameEn",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeUserId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralManagerNameAr",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralManagerNameEn",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralManagerUserId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManagerLicenceNameAr",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmployeeNameAr",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropColumn(
                name: "EmployeeNameEn",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropColumn(
                name: "EmployeeUserId",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropColumn(
                name: "GeneralManagerNameAr",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropColumn(
                name: "GeneralManagerNameEn",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropColumn(
                name: "GeneralManagerUserId",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.DropColumn(
                name: "ManagerLicenceNameAr",
                schema: "Services",
                table: "ApplicationInboxRequest");

            migrationBuilder.RenameColumn(
                name: "ManagerLicenceUserId",
                schema: "Services",
                table: "ApplicationInboxRequest",
                newName: "RequestAssigneeName");

            migrationBuilder.RenameColumn(
                name: "ManagerLicenceNameEn",
                schema: "Services",
                table: "ApplicationInboxRequest",
                newName: "ManagerName");
        }
    }
}
