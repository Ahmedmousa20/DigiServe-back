using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addAuthorizationLetterAttachmentDocIdToGovernmental : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserProfiles_EnumValue_FkPreferredCommunicationLanguageId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropIndex(
                name: "IX_Speaker_FkLinkedAccountId",
                schema: "Accounts",
                table: "Speaker");

            migrationBuilder.DropIndex(
                name: "IX_Governmental_FkLinkedAccountId",
                schema: "Accounts",
                table: "Governmental");

            migrationBuilder.DropIndex(
                name: "IX_CapabilitiesHeadquarter_FkLinkedAccountId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter");

            migrationBuilder.AddColumn<string>(
                name: "AuthorizationLetterAttachmentDocId",
                schema: "Accounts",
                table: "Governmental",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FkPreferredCommunicationLanguageId",
                table: "AspNetUserProfiles",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "HostPlaceEn",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HostPlaceAr",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 1,
                column: "FkPreferredCommunicationLanguageId",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 2,
                column: "FkPreferredCommunicationLanguageId",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 3,
                column: "FkPreferredCommunicationLanguageId",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 4,
                column: "FkPreferredCommunicationLanguageId",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 5,
                column: "FkPreferredCommunicationLanguageId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Speaker_FkLinkedAccountId",
                schema: "Accounts",
                table: "Speaker",
                column: "FkLinkedAccountId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Governmental_FkLinkedAccountId",
                schema: "Accounts",
                table: "Governmental",
                column: "FkLinkedAccountId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CapabilitiesHeadquarter_FkLinkedAccountId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                column: "FkLinkedAccountId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserProfiles_EnumValue_FkPreferredCommunicationLanguageId",
                table: "AspNetUserProfiles",
                column: "FkPreferredCommunicationLanguageId",
                principalSchema: "Setting",
                principalTable: "EnumValue",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserProfiles_EnumValue_FkPreferredCommunicationLanguageId",
                table: "AspNetUserProfiles");

            migrationBuilder.DropIndex(
                name: "IX_Speaker_FkLinkedAccountId",
                schema: "Accounts",
                table: "Speaker");

            migrationBuilder.DropIndex(
                name: "IX_Governmental_FkLinkedAccountId",
                schema: "Accounts",
                table: "Governmental");

            migrationBuilder.DropIndex(
                name: "IX_CapabilitiesHeadquarter_FkLinkedAccountId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter");

            migrationBuilder.DropColumn(
                name: "AuthorizationLetterAttachmentDocId",
                schema: "Accounts",
                table: "Governmental");

            migrationBuilder.AlterColumn<int>(
                name: "FkPreferredCommunicationLanguageId",
                table: "AspNetUserProfiles",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HostPlaceEn",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HostPlaceAr",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 1,
                column: "FkPreferredCommunicationLanguageId",
                value: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 2,
                column: "FkPreferredCommunicationLanguageId",
                value: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 3,
                column: "FkPreferredCommunicationLanguageId",
                value: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 4,
                column: "FkPreferredCommunicationLanguageId",
                value: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 5,
                column: "FkPreferredCommunicationLanguageId",
                value: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Speaker_FkLinkedAccountId",
                schema: "Accounts",
                table: "Speaker",
                column: "FkLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Governmental_FkLinkedAccountId",
                schema: "Accounts",
                table: "Governmental",
                column: "FkLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_CapabilitiesHeadquarter_FkLinkedAccountId",
                schema: "Accounts",
                table: "CapabilitiesHeadquarter",
                column: "FkLinkedAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserProfiles_EnumValue_FkPreferredCommunicationLanguageId",
                table: "AspNetUserProfiles",
                column: "FkPreferredCommunicationLanguageId",
                principalSchema: "Setting",
                principalTable: "EnumValue",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
