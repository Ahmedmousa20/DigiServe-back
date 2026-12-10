using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class UserProfile_AboutUs_Add_Missing_Migrations_OrderStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrderStatus",
                table: "AspNetUserProfiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "DescreptionAr",
                schema: "Master",
                table: "AboutUs",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Descreption",
                schema: "Master",
                table: "AboutUs",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "AddressAr",
                schema: "Master",
                table: "AboutUs",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 1,
                column: "OrderStatus",
                value: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 2,
                column: "OrderStatus",
                value: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 3,
                column: "OrderStatus",
                value: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 4,
                column: "OrderStatus",
                value: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUserProfiles",
                keyColumn: "Id",
                keyValue: 5,
                column: "OrderStatus",
                value: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OrderStatus",
                table: "AspNetUserProfiles");

            migrationBuilder.AlterColumn<string>(
                name: "DescreptionAr",
                schema: "Master",
                table: "AboutUs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000);

            migrationBuilder.AlterColumn<string>(
                name: "Descreption",
                schema: "Master",
                table: "AboutUs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(4000)",
                oldMaxLength: 4000);

            migrationBuilder.AlterColumn<string>(
                name: "AddressAr",
                schema: "Master",
                table: "AboutUs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250);
        }
    }
}
