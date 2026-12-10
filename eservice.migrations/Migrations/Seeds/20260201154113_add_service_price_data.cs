using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seeds
{
    /// <inheritdoc />
    public partial class add_service_price_data : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Modificaton",
                schema: "Payment",
                table: "ServicePrice",
                newName: "ModificatonLocation"
            );

            migrationBuilder.AddColumn<double>(
                name: "ModificatonDate",
                schema: "Payment",
                table: "ServicePrice",
                type: "float",
                nullable: false,
                defaultValue: 0.0
            );

            migrationBuilder.InsertData(
                schema: "Payment",
                table: "ServicePrice",
                columns: new[]
                {
                    "Id",
                    "Cancellation",
                    "CreationDate",
                    "CreationUserId",
                    "FkServiceId",
                    "LastUpdateDate",
                    "LastUpdateUserId",
                    "Local",
                    "ModificatonDate",
                    "ModificatonLocation",
                    "New",
                    "NumberOfWeeks",
                    "WeekDurationInDays",
                },
                values: new object[,]
                {
                    {
                        1,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        1,
                        null,
                        null,
                        null,
                        1000.0,
                        1000.0,
                        500.0,
                        0,
                        0,
                    },
                    {
                        2,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        5,
                        null,
                        null,
                        null,
                        1000.0,
                        1000.0,
                        500.0,
                        0,
                        0,
                    },
                    {
                        3,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        6,
                        null,
                        null,
                        null,
                        1000.0,
                        1000.0,
                        500.0,
                        0,
                        0,
                    },
                    {
                        4,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        7,
                        null,
                        null,
                        null,
                        1000.0,
                        1000.0,
                        500.0,
                        0,
                        0,
                    },
                    {
                        5,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        15,
                        null,
                        null,
                        null,
                        1000.0,
                        1000.0,
                        15000.0,
                        0,
                        0,
                    },
                    {
                        6,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        16,
                        null,
                        null,
                        false,
                        1000.0,
                        1000.0,
                        10000.0,
                        0,
                        0,
                    },
                    {
                        7,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        16,
                        null,
                        null,
                        true,
                        1000.0,
                        1000.0,
                        5000.0,
                        0,
                        0,
                    },
                    {
                        8,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        18,
                        null,
                        null,
                        false,
                        1000.0,
                        1000.0,
                        10000.0,
                        0,
                        0,
                    },
                    {
                        9,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        18,
                        null,
                        null,
                        true,
                        1000.0,
                        1000.0,
                        5000.0,
                        0,
                        0,
                    },
                    {
                        10,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        17,
                        null,
                        null,
                        false,
                        1000.0,
                        1000.0,
                        10000.0,
                        0,
                        0,
                    },
                    {
                        11,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        17,
                        null,
                        null,
                        true,
                        1000.0,
                        1000.0,
                        5000.0,
                        0,
                        0,
                    },
                    {
                        12,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        12,
                        null,
                        null,
                        null,
                        1000.0,
                        1000.0,
                        5000.0,
                        0,
                        0,
                    },
                    {
                        13,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        12,
                        null,
                        null,
                        null,
                        1000.0,
                        1000.0,
                        10000.0,
                        0,
                        0,
                    },
                    {
                        14,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        9,
                        null,
                        null,
                        null,
                        1000.0,
                        1000.0,
                        10000.0,
                        1,
                        7,
                    },
                    {
                        15,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        9,
                        null,
                        null,
                        null,
                        1000.0,
                        1000.0,
                        20000.0,
                        2,
                        7,
                    },
                    {
                        16,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        9,
                        null,
                        null,
                        null,
                        1000.0,
                        1000.0,
                        30000.0,
                        3,
                        7,
                    },
                    {
                        17,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        9,
                        null,
                        null,
                        null,
                        1000.0,
                        1000.0,
                        40000.0,
                        4,
                        7,
                    },
                    {
                        18,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        13,
                        null,
                        null,
                        null,
                        1000.0,
                        1000.0,
                        0.0,
                        1,
                        7,
                    },
                    {
                        19,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        10,
                        null,
                        null,
                        null,
                        500.0,
                        1000.0,
                        0.0,
                        1,
                        7,
                    },
                    {
                        20,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        14,
                        null,
                        null,
                        null,
                        500.0,
                        1000.0,
                        0.0,
                        1,
                        7,
                    },
                    {
                        21,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        2,
                        null,
                        null,
                        null,
                        500.0,
                        1000.0,
                        0.0,
                        1,
                        7,
                    },
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 1);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 2);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 3);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 4);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 5);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 6);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 7);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 8);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 9);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 10);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 11);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 12);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 13);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 14);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 15);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 16);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 17);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 18);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 19);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 20);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 21);

            migrationBuilder.DropColumn(name: "ModificatonDate", schema: "Payment", table: "ServicePrice");

            migrationBuilder.RenameColumn(
                name: "ModificatonLocation",
                schema: "Payment",
                table: "ServicePrice",
                newName: "Modificaton"
            );
        }
    }
}
