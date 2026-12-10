using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class ModifyingInformativetimeFromandTimeToDataTypesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<TimeOnly>(
                name: "TimeTo",
                schema: "Exhibition",
                table: "Informative",
                type: "time",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2"
            );

            migrationBuilder.AlterColumn<TimeOnly>(
                name: "TimeFrom",
                schema: "Exhibition",
                table: "Informative",
                type: "time",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "TimeTo",
                schema: "Exhibition",
                table: "Informative",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(TimeOnly),
                oldType: "time"
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "TimeFrom",
                schema: "Exhibition",
                table: "Informative",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(TimeOnly),
                oldType: "time"
            );
        }
    }
}
