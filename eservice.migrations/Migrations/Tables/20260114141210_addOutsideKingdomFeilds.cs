using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addOutsideKingdomFeilds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AuthorizedPersonName",
                schema: "Exhibition",
                table: "Commercial",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CommercialActivity",
                schema: "Exhibition",
                table: "Commercial",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwningEntityName",
                schema: "Exhibition",
                table: "Commercial",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                schema: "Exhibition",
                table: "Commercial",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AuthorizedPersonName",
                schema: "Exhibition",
                table: "Commercial");

            migrationBuilder.DropColumn(
                name: "CommercialActivity",
                schema: "Exhibition",
                table: "Commercial");

            migrationBuilder.DropColumn(
                name: "OwningEntityName",
                schema: "Exhibition",
                table: "Commercial");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                schema: "Exhibition",
                table: "Commercial");
        }
    }
}
