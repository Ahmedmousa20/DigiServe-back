using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class fixServicePriceSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 1);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 13);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 18);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 19);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 20);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 21);

            migrationBuilder.UpdateData(
                schema: "Payment",
                table: "ServicePrice",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Cancellation", "ModificatonDate", "ModificatonLocation" },
                values: new object[] { 0.0, 0.0, 0.0 }
            );

            migrationBuilder.UpdateData(
                schema: "Payment",
                table: "ServicePrice",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Cancellation", "ModificatonDate", "ModificatonLocation" },
                values: new object[] { 0.0, 0.0, 0.0 }
            );

            migrationBuilder.UpdateData(
                schema: "Payment",
                table: "ServicePrice",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Cancellation", "ModificatonDate", "ModificatonLocation" },
                values: new object[] { 0.0, 0.0, 0.0 }
            );

            migrationBuilder.UpdateData(
                schema: "Payment",
                table: "ServicePrice",
                keyColumn: "Id",
                keyValue: 5,
                column: "Local",
                value: false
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
                        22,
                        0.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        4,
                        null,
                        null,
                        null,
                        0.0,
                        0.0,
                        500.0,
                        0,
                        0,
                    },
                    {
                        23,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        8,
                        null,
                        null,
                        null,
                        1000.0,
                        1000.0,
                        10000.0,
                        0,
                        7,
                    },
                    {
                        24,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        19,
                        null,
                        null,
                        true,
                        1000.0,
                        1000.0,
                        15000.0,
                        0,
                        0,
                    },
                    {
                        28,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        19,
                        null,
                        null,
                        false,
                        1000.0,
                        1000.0,
                        15000.0,
                        0,
                        0,
                    },
                    {
                        29,
                        1000.0,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        15,
                        null,
                        null,
                        true,
                        1000.0,
                        1000.0,
                        15000.0,
                        0,
                        0,
                    },
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 22);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 23);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 24);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 28);

            migrationBuilder.DeleteData(schema: "Payment", table: "ServicePrice", keyColumn: "Id", keyValue: 29);

            migrationBuilder.UpdateData(
                schema: "Payment",
                table: "ServicePrice",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Cancellation", "ModificatonDate", "ModificatonLocation" },
                values: new object[] { 1000.0, 1000.0, 1000.0 }
            );

            migrationBuilder.UpdateData(
                schema: "Payment",
                table: "ServicePrice",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Cancellation", "ModificatonDate", "ModificatonLocation" },
                values: new object[] { 1000.0, 1000.0, 1000.0 }
            );

            migrationBuilder.UpdateData(
                schema: "Payment",
                table: "ServicePrice",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Cancellation", "ModificatonDate", "ModificatonLocation" },
                values: new object[] { 1000.0, 1000.0, 1000.0 }
            );

            migrationBuilder.UpdateData(
                schema: "Payment",
                table: "ServicePrice",
                keyColumn: "Id",
                keyValue: 5,
                column: "Local",
                value: null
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
                        true,
                        1000.0,
                        1000.0,
                        500.0,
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
    }
}
