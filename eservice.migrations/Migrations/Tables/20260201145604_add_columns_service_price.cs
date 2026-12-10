using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class add_columns_service_price : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServicePrices_AspNetUserProfiles_CreationUserId",
                table: "ServicePrices");

            migrationBuilder.DropForeignKey(
                name: "FK_ServicePrices_AspNetUserProfiles_LastUpdateUserId",
                table: "ServicePrices");

            migrationBuilder.DropForeignKey(
                name: "FK_ServicePrices_Service_FkServiceId",
                table: "ServicePrices");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ServicePrices",
                table: "ServicePrices");

            migrationBuilder.DropColumn(
                name: "InternationalCancellationPrice",
                table: "ServicePrices");

            migrationBuilder.DropColumn(
                name: "InternationalModificatonPrice",
                table: "ServicePrices");

            migrationBuilder.RenameTable(
                name: "ServicePrices",
                newName: "ServicePrice",
                newSchema: "Payment");

            migrationBuilder.RenameColumn(
                name: "LocalNewPrice",
                schema: "Payment",
                table: "ServicePrice",
                newName: "New");

            migrationBuilder.RenameColumn(
                name: "LocalModificatonPrice",
                schema: "Payment",
                table: "ServicePrice",
                newName: "Modificaton");

            migrationBuilder.RenameColumn(
                name: "InternationalNewPrice",
                schema: "Payment",
                table: "ServicePrice",
                newName: "Cancellation");

            migrationBuilder.RenameIndex(
                name: "IX_ServicePrices_LastUpdateUserId",
                schema: "Payment",
                table: "ServicePrice",
                newName: "IX_ServicePrice_LastUpdateUserId");

            migrationBuilder.RenameIndex(
                name: "IX_ServicePrices_FkServiceId",
                schema: "Payment",
                table: "ServicePrice",
                newName: "IX_ServicePrice_FkServiceId");

            migrationBuilder.RenameIndex(
                name: "IX_ServicePrices_CreationUserId",
                schema: "Payment",
                table: "ServicePrice",
                newName: "IX_ServicePrice_CreationUserId");

            migrationBuilder.AlterColumn<bool>(
                name: "Local",
                schema: "Payment",
                table: "ServicePrice",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ServicePrice",
                schema: "Payment",
                table: "ServicePrice",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ServicePrice_AspNetInternalUserProfile_CreationUserId",
                schema: "Payment",
                table: "ServicePrice",
                column: "CreationUserId",
                principalTable: "AspNetInternalUserProfile",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ServicePrice_AspNetInternalUserProfile_LastUpdateUserId",
                schema: "Payment",
                table: "ServicePrice",
                column: "LastUpdateUserId",
                principalTable: "AspNetInternalUserProfile",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ServicePrice_Service_FkServiceId",
                schema: "Payment",
                table: "ServicePrice",
                column: "FkServiceId",
                principalSchema: "Master",
                principalTable: "Service",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServicePrice_AspNetInternalUserProfile_CreationUserId",
                schema: "Payment",
                table: "ServicePrice");

            migrationBuilder.DropForeignKey(
                name: "FK_ServicePrice_AspNetInternalUserProfile_LastUpdateUserId",
                schema: "Payment",
                table: "ServicePrice");

            migrationBuilder.DropForeignKey(
                name: "FK_ServicePrice_Service_FkServiceId",
                schema: "Payment",
                table: "ServicePrice");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ServicePrice",
                schema: "Payment",
                table: "ServicePrice");

            migrationBuilder.RenameTable(
                name: "ServicePrice",
                schema: "Payment",
                newName: "ServicePrices");

            migrationBuilder.RenameColumn(
                name: "New",
                table: "ServicePrices",
                newName: "LocalNewPrice");

            migrationBuilder.RenameColumn(
                name: "Modificaton",
                table: "ServicePrices",
                newName: "LocalModificatonPrice");

            migrationBuilder.RenameColumn(
                name: "Cancellation",
                table: "ServicePrices",
                newName: "InternationalNewPrice");

            migrationBuilder.RenameIndex(
                name: "IX_ServicePrice_LastUpdateUserId",
                table: "ServicePrices",
                newName: "IX_ServicePrices_LastUpdateUserId");

            migrationBuilder.RenameIndex(
                name: "IX_ServicePrice_FkServiceId",
                table: "ServicePrices",
                newName: "IX_ServicePrices_FkServiceId");

            migrationBuilder.RenameIndex(
                name: "IX_ServicePrice_CreationUserId",
                table: "ServicePrices",
                newName: "IX_ServicePrices_CreationUserId");

            migrationBuilder.AlterColumn<bool>(
                name: "Local",
                table: "ServicePrices",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AddColumn<double>(
                name: "InternationalCancellationPrice",
                table: "ServicePrices",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "InternationalModificatonPrice",
                table: "ServicePrices",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ServicePrices",
                table: "ServicePrices",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ServicePrices_AspNetUserProfiles_CreationUserId",
                table: "ServicePrices",
                column: "CreationUserId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ServicePrices_AspNetUserProfiles_LastUpdateUserId",
                table: "ServicePrices",
                column: "LastUpdateUserId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ServicePrices_Service_FkServiceId",
                table: "ServicePrices",
                column: "FkServiceId",
                principalSchema: "Master",
                principalTable: "Service",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
