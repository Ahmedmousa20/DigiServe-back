using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class RelationsBetweenLinkedaccountsEntitytype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Number",
                table: "LinkedAccounts",
                type: "int",
                maxLength: 600,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(600)",
                oldMaxLength: 600);

            migrationBuilder.CreateIndex(
                name: "IX_LinkedAccounts_EntityTypeId",
                table: "LinkedAccounts",
                column: "EntityTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_LinkedAccounts_EntityType_EntityTypeId",
                table: "LinkedAccounts",
                column: "EntityTypeId",
                principalSchema: "Setting",
                principalTable: "EntityType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LinkedAccounts_EntityType_EntityTypeId",
                table: "LinkedAccounts");

            migrationBuilder.DropIndex(
                name: "IX_LinkedAccounts_EntityTypeId",
                table: "LinkedAccounts");

            migrationBuilder.AlterColumn<string>(
                name: "Number",
                table: "LinkedAccounts",
                type: "nvarchar(600)",
                maxLength: 600,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldMaxLength: 600);
        }
    }
}
