using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class remove_sub_category_from_hall : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "FkSubCategoryId", schema: "Accounts", table: "Hall");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FkSubCategoryId",
                schema: "Accounts",
                table: "Hall",
                type: "int",
                nullable: false,
                defaultValue: 0
            );
        }
    }
}
