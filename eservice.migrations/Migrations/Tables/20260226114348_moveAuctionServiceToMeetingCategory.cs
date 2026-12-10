using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class moveAuctionServiceToMeetingCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 10,
                column: "ParentServiceId",
                value: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Master",
                table: "Service",
                keyColumn: "Id",
                keyValue: 10,
                column: "ParentServiceId",
                value: 2);
        }
    }
}
