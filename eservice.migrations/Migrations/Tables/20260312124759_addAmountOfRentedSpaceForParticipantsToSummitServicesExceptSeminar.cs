using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addAmountOfRentedSpaceForParticipantsToSummitServicesExceptSeminar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AmountOfRentedSpaceForParticipants",
                schema: "Summit",
                table: "Forum_New",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AmountOfRentedSpaceForParticipants",
                schema: "Summit",
                table: "Conference_New",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AmountOfRentedSpaceForParticipants",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AmountOfRentedSpaceForParticipants",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "decimal(18,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AmountOfRentedSpaceForParticipants",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropColumn(
                name: "AmountOfRentedSpaceForParticipants",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "AmountOfRentedSpaceForParticipants",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropColumn(
                name: "AmountOfRentedSpaceForParticipants",
                schema: "Summit",
                table: "AccompanyingCommercial_New");
        }
    }
}
