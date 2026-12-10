using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class AddTotalPaymentValueToConsumptiveAndItsModification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TotalPaymentValue",
                schema: "Exhibition",
                table: "ConsumptiveModification",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TotalPaymentValue",
                schema: "Exhibition",
                table: "Consumptive",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalPaymentValue",
                schema: "Exhibition",
                table: "ConsumptiveModification");

            migrationBuilder.DropColumn(
                name: "TotalPaymentValue",
                schema: "Exhibition",
                table: "Consumptive");
        }
    }
}
