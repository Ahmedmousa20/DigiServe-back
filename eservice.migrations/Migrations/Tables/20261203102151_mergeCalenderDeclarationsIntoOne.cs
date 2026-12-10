using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <summary>
    /// The two calendar declarations (CalenderFirstDeclaration / CalenderSecondDeclaration) became a
    /// single acceptance checkbox in the declarations tab, so they collapse into CalenderDeclaration.
    /// A stored row counts as accepted only if both old flags were set; the result is written into
    /// CalenderSecondDeclaration before CalenderFirstDeclaration is dropped and the other is renamed.
    /// </summary>
    public partial class mergeCalenderDeclarationsIntoOne : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE [Services].[ServicesCalender] SET [CalenderSecondDeclaration] = CAST([CalenderFirstDeclaration] & [CalenderSecondDeclaration] AS bit);"
            );
            migrationBuilder.Sql(
                "UPDATE [Services].[ServicesCalenderLog] SET [CalenderSecondDeclaration] = CAST([CalenderFirstDeclaration] & [CalenderSecondDeclaration] AS bit);"
            );

            migrationBuilder.DropColumn(
                name: "CalenderFirstDeclaration",
                schema: "Services",
                table: "ServicesCalenderLog");

            migrationBuilder.DropColumn(
                name: "CalenderFirstDeclaration",
                schema: "Services",
                table: "ServicesCalender");

            migrationBuilder.RenameColumn(
                name: "CalenderSecondDeclaration",
                schema: "Services",
                table: "ServicesCalenderLog",
                newName: "CalenderDeclaration");

            migrationBuilder.RenameColumn(
                name: "CalenderSecondDeclaration",
                schema: "Services",
                table: "ServicesCalender",
                newName: "CalenderDeclaration");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CalenderDeclaration",
                schema: "Services",
                table: "ServicesCalenderLog",
                newName: "CalenderSecondDeclaration");

            migrationBuilder.RenameColumn(
                name: "CalenderDeclaration",
                schema: "Services",
                table: "ServicesCalender",
                newName: "CalenderSecondDeclaration");

            migrationBuilder.AddColumn<bool>(
                name: "CalenderFirstDeclaration",
                schema: "Services",
                table: "ServicesCalenderLog",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CalenderFirstDeclaration",
                schema: "Services",
                table: "ServicesCalender",
                type: "bit",
                nullable: false,
                defaultValue: false);

            // The single acceptance stood for both declarations.
            migrationBuilder.Sql(
                "UPDATE [Services].[ServicesCalender] SET [CalenderFirstDeclaration] = [CalenderSecondDeclaration];"
            );
            migrationBuilder.Sql(
                "UPDATE [Services].[ServicesCalenderLog] SET [CalenderFirstDeclaration] = [CalenderSecondDeclaration];"
            );
        }
    }
}
