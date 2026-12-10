using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class truncate_to_system_Setting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "SystemSetting", schema: "Setting");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SystemSetting",
                schema: "Setting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSetting", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemSetting_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_SystemSetting_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                }
            );

            migrationBuilder.InsertData(
                schema: "Setting",
                table: "SystemSetting",
                columns: new[]
                {
                    "Id",
                    "CreationDate",
                    "CreationUserId",
                    "LastUpdateDate",
                    "LastUpdateUserId",
                    "NameAr",
                    "NameEn",
                    "TypeId",
                    "Value",
                },
                values: new object[,]
                {
                    {
                        1,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        null,
                        "الفترة الزمنية المسموح بها قبل تعديل فعالية ورشه العمل",
                        "The time period allowed before modifying the effectiveness of the workshop",
                        1,
                        7,
                    },
                    {
                        2,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        null,
                        "الفترة الزمنية المسموح بها قبل تعديل فعالية توعوية ",
                        "The time period allowed before modifying the effectiveness of the informative",
                        3,
                        7,
                    },
                    {
                        3,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        null,
                        "الفترة الزمنية المسموح بها قبل إعادة إرسال كود التحقق",
                        "The time period allowed before resend OTP.",
                        3,
                        60,
                    },
                    {
                        4,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        null,
                        "اجمالي عدد الحضور ",
                        "All Attendence Number",
                        4,
                        60,
                    },
                    {
                        5,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        null,
                        "عدد الايام المسموح بها قبل التقديم",
                        "Number Days Avalibale Before Apply ",
                        4,
                        7,
                    },
                    {
                        6,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        null,
                        "عدد أيام استمرار الفعاليه",
                        "Number Days Event Continue",
                        4,
                        7,
                    },
                    {
                        7,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        null,
                        "عدد أيام استمرار الفعاليه",
                        "Number Days Event Continue",
                        5,
                        7,
                    },
                    {
                        8,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        null,
                        "عدد الايام المسموح بها قبل التقديم",
                        "Number Days Avalibale Before Apply ",
                        5,
                        7,
                    },
                    {
                        9,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        null,
                        "عدد أيام استمرار الفعاليه",
                        "Number Days Event Continue",
                        6,
                        7,
                    },
                    {
                        10,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        null,
                        null,
                        "عدد الايام المسموح بها قبل التقديم",
                        "Number Days Avalibale Before Apply ",
                        6,
                        7,
                    },
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_SystemSetting_CreationUserId",
                schema: "Setting",
                table: "SystemSetting",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SystemSetting_LastUpdateUserId",
                schema: "Setting",
                table: "SystemSetting",
                column: "LastUpdateUserId"
            );
        }
    }
}
