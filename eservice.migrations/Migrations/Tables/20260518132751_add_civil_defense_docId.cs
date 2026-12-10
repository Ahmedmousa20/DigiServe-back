using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class add_civil_defense_docId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CivilDefenseDocId",
                schema: "Exhibition",
                table: "Informative",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "CivilDefenseDocId",
                schema: "Exhibition",
                table: "Consumptive",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AddColumn<string>(
                name: "CivilDefenseDocId",
                schema: "Exhibition",
                table: "Commercial",
                type: "nvarchar(max)",
                nullable: true
            );

            migrationBuilder.AlterColumn<string>(
                name: "StatusNameEn",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50
            );

            migrationBuilder.AlterColumn<string>(
                name: "StatusNameAr",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "CivilDefenseDocId", schema: "Exhibition", table: "Informative");

            migrationBuilder.DropColumn(name: "CivilDefenseDocId", schema: "Exhibition", table: "Consumptive");

            migrationBuilder.DropColumn(name: "CivilDefenseDocId", schema: "Exhibition", table: "Commercial");

            migrationBuilder.AlterColumn<string>(
                name: "StatusNameEn",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100
            );

            migrationBuilder.AlterColumn<string>(
                name: "StatusNameAr",
                schema: "Services",
                table: "ApplicationInboxRequest",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100
            );
        }
    }
}
