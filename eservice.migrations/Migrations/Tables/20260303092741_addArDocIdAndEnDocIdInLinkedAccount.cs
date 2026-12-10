using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addArDocIdAndEnDocIdInLinkedAccount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ArDocId",
                schema: "Accounts",
                table: "LinkedAccount",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EnDocId",
                schema: "Accounts",
                table: "LinkedAccount",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArDocId",
                schema: "Accounts",
                table: "LinkedAccount");

            migrationBuilder.DropColumn(
                name: "EnDocId",
                schema: "Accounts",
                table: "LinkedAccount");
        }
    }
}
