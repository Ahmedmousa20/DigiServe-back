using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class OTP_CHANGE_EMAIL_AND_PHONE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OTPs_AspNetUserProfiles_CreationUserId",
                table: "OTPs");

            migrationBuilder.DropForeignKey(
                name: "FK_OTPs_AspNetUserProfiles_LastUpdateUserId",
                table: "OTPs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OTPs",
                table: "OTPs");

            migrationBuilder.RenameTable(
                name: "OTPs",
                newName: "Otp",
                newSchema: "Setting");

            migrationBuilder.RenameIndex(
                name: "IX_OTPs_LastUpdateUserId",
                schema: "Setting",
                table: "Otp",
                newName: "IX_Otp_LastUpdateUserId");

            migrationBuilder.RenameIndex(
                name: "IX_OTPs_CreationUserId",
                schema: "Setting",
                table: "Otp",
                newName: "IX_Otp_CreationUserId");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                schema: "Setting",
                table: "Otp",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                schema: "Setting",
                table: "Otp",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Otp",
                schema: "Setting",
                table: "Otp",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Otp_AspNetUserProfiles_CreationUserId",
                schema: "Setting",
                table: "Otp",
                column: "CreationUserId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Otp_AspNetUserProfiles_LastUpdateUserId",
                schema: "Setting",
                table: "Otp",
                column: "LastUpdateUserId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Otp_AspNetUserProfiles_CreationUserId",
                schema: "Setting",
                table: "Otp");

            migrationBuilder.DropForeignKey(
                name: "FK_Otp_AspNetUserProfiles_LastUpdateUserId",
                schema: "Setting",
                table: "Otp");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Otp",
                schema: "Setting",
                table: "Otp");

            migrationBuilder.RenameTable(
                name: "Otp",
                schema: "Setting",
                newName: "OTPs");

            migrationBuilder.RenameIndex(
                name: "IX_Otp_LastUpdateUserId",
                table: "OTPs",
                newName: "IX_OTPs_LastUpdateUserId");

            migrationBuilder.RenameIndex(
                name: "IX_Otp_CreationUserId",
                table: "OTPs",
                newName: "IX_OTPs_CreationUserId");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "OTPs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "OTPs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_OTPs",
                table: "OTPs",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OTPs_AspNetUserProfiles_CreationUserId",
                table: "OTPs",
                column: "CreationUserId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OTPs_AspNetUserProfiles_LastUpdateUserId",
                table: "OTPs",
                column: "LastUpdateUserId",
                principalTable: "AspNetUserProfiles",
                principalColumn: "Id");
        }
    }
}
