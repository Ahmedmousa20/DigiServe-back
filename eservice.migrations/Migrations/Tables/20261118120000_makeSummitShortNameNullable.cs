using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class makeSummitShortNameNullable : Migration
    {
        private static readonly string[] SummitTables =
        {
            "AccompanyingCommercial_New",
            "AccompanyingConsumptive_New",
            "Conference_New",
            "Forum_New",
            "Seminar_New",
        };

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach (var table in SummitTables)
            {
                migrationBuilder.AlterColumn<string>(
                    name: "ShortName",
                    schema: "Summit",
                    table: table,
                    type: "nvarchar(max)",
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "nvarchar(max)");
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            foreach (var table in SummitTables)
            {
                migrationBuilder.AlterColumn<string>(
                    name: "ShortName",
                    schema: "Summit",
                    table: table,
                    type: "nvarchar(max)",
                    nullable: false,
                    defaultValue: "",
                    oldClrType: typeof(string),
                    oldType: "nvarchar(max)",
                    oldNullable: true);
            }
        }
    }
}
