using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Seed;

/// <inheritdoc />
public partial class Add_Missing_TablesVV_SEED : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            schema: "Setting",
            table: "EntityTypes",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Link",
                "Name",
                "NameAr",
                "ParentEntityTypeId",
            },
            values: new object[,]
            {
                {
                    1,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "/",
                    "Exhibition and Converntion Companies",
                    "شركات تنظيم المعارض والمؤتمرات",
                    null,
                },
                {
                    2,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "/",
                    "Private Sector Companies",
                    "شركات ومؤسسات القطاع الخاص",
                    null,
                },
                {
                    3,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "/",
                    "Auction Companies",
                    "شركات ومؤسسات المزادات",
                    null,
                },
                {
                    4,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "/",
                    "Host headquarters",
                    "المقرات المستضيفة",
                    null,
                },
            }
        );

        migrationBuilder.InsertData(
            schema: "Master",
            table: "Service",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "Description",
                "DescriptionAr",
                "Icon",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Name",
                "NameAr",
                "ParentServiceId",
            },
            values: new object[,]
            {
                {
                    8,
                    new DateTime(2025, 10, 12, 17, 13, 20, 0, DateTimeKind.Unspecified),
                    1,
                    "The main service that contains subservices",
                    "الخدمة الرئيسية التي تحتوي على الخدمات الفرعية",
                    "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==",
                    true,
                    new DateTime(2025, 10, 12, 17, 13, 20, 0, DateTimeKind.Unspecified),
                    1,
                    "1111",
                    "ترخيص الاجتماعات",
                    null,
                },
                {
                    12,
                    new DateTime(2025, 10, 12, 17, 16, 49, 0, DateTimeKind.Unspecified),
                    1,
                    "User registration service",
                    "خدمة تسجيل المستخدمين في النظام",
                    "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==",
                    true,
                    new DateTime(2025, 10, 12, 17, 16, 49, 0, DateTimeKind.Unspecified),
                    1,
                    "12222",
                    "ترخيص المعارض",
                    null,
                },
                {
                    13,
                    new DateTime(2025, 10, 12, 17, 17, 10, 0, DateTimeKind.Unspecified),
                    1,
                    "The main service that contains subservices",
                    "الخدمة الرئيسية التي تحتوي على الخدمات الفرعية",
                    "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==",
                    true,
                    new DateTime(2025, 10, 12, 17, 17, 10, 0, DateTimeKind.Unspecified),
                    1,
                    "33333Service",
                    "ترخيص المؤتمرات",
                    null,
                },
            }
        );

        migrationBuilder.InsertData(
            schema: "Setting",
            table: "CompanyActivity",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "EntityTypeId",
                "ExternalActivityId",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Name",
                "NameAr",
            },
            values: new object[,]
            {
                {
                    1,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    1,
                    "823001",
                    null,
                    null,
                    "Organizing and managing exhibitions and conferences",
                    "تنظيم وادارة المعارض والمؤتمرات",
                },
                {
                    2,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    1,
                    "823009",
                    null,
                    null,
                    "Other activities for organizing conferences and trade fairs",
                    "أنشطة أخري لتنظيم المؤتمرات والمعارض التجارية",
                },
                {
                    3,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    1,
                    "823006",
                    null,
                    null,
                    "Other activities for organizing conferences and trade fairs",
                    "أنشطة أخري لتنظيم المؤتمرات والمعارض التجارية",
                },
                {
                    4,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    1,
                    "551050",
                    null,
                    null,
                    "Operating exhibition and conference centers and facilities",
                    "قصور وصالات الأفراح والمناسبات مع الإقامة",
                },
                {
                    5,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    1,
                    "551081",
                    null,
                    null,
                    "Tourist accommodation facilities management",
                    "إدارة مرافق الايواء السياحي",
                },
                {
                    6,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    1,
                    "551011",
                    null,
                    null,
                    "Hotels",
                    "الفنادق",
                },
                {
                    7,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    1,
                    "551022",
                    null,
                    null,
                    "Hotel apartments",
                    "الشقق الفندقية",
                },
                {
                    8,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    1,
                    "681030",
                    null,
                    null,
                    "Management and operation of hotel apartments",
                    "إدارة وتشغيل الشقق الفندقية",
                },
                {
                    9,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    1,
                    "551013",
                    null,
                    null,
                    "Hereditary hotels",
                    "الفنادق الوراثية",
                },
                {
                    10,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    1,
                    "551023",
                    null,
                    null,
                    "Hotel villas",
                    "الفلل الفندقية",
                },
            }
        );

        migrationBuilder.InsertData(
            schema: "Setting",
            table: "EntityTypes",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Link",
                "Name",
                "NameAr",
                "ParentEntityTypeId",
            },
            values: new object[,]
            {
                {
                    5,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "/",
                    "Exhibition and Conference Center",
                    "مركز معارض ومؤتمرات",
                    4,
                },
                {
                    6,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "/",
                    "Multi-purpose halls",
                    "قاعات متعددة الإستخدام",
                    4,
                },
                {
                    7,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "/",
                    "Hotels",
                    "فنادق",
                    4,
                },
                {
                    8,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "/",
                    "Independent meeting rooms",
                    "غرف اجتماعات مستقلة",
                    4,
                },
                {
                    9,
                    new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    null,
                    true,
                    null,
                    null,
                    "/",
                    "temporary facility",
                    "منشأة مؤقتة",
                    4,
                },
            }
        );

        migrationBuilder.InsertData(
            schema: "Master",
            table: "Service",
            columns: new[]
            {
                "Id",
                "CreationDate",
                "CreationUserId",
                "Description",
                "DescriptionAr",
                "Icon",
                "IsActive",
                "LastUpdateDate",
                "LastUpdateUserId",
                "Name",
                "NameAr",
                "ParentServiceId",
            },
            values: new object[,]
            {
                {
                    14,
                    new DateTime(2025, 10, 12, 17, 17, 12, 0, DateTimeKind.Unspecified),
                    1,
                    "The main service that contains subservices",
                    "الخدمة الرئيسية التي تحتوي على الخدمات الفرعية",
                    "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==",
                    true,
                    new DateTime(2025, 10, 12, 17, 17, 12, 0, DateTimeKind.Unspecified),
                    1,
                    "1111111",
                    "دورة تدريبية",
                    8,
                },
                {
                    15,
                    new DateTime(2025, 10, 12, 17, 17, 12, 0, DateTimeKind.Unspecified),
                    1,
                    "The main service that contains subservices",
                    "الخدمة الرئيسية التي تحتوي على الخدمات الفرعية",
                    "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==",
                    true,
                    new DateTime(2025, 10, 12, 17, 17, 12, 0, DateTimeKind.Unspecified),
                    1,
                    "22222222",
                    "دورة تدريبية",
                    8,
                },
                {
                    16,
                    new DateTime(2025, 10, 12, 17, 17, 13, 0, DateTimeKind.Unspecified),
                    1,
                    "The main service that contains subservices",
                    "الخدمة الرئيسية التي تحتوي على الخدمات الفرعية",
                    "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==",
                    true,
                    new DateTime(2025, 10, 12, 17, 17, 13, 0, DateTimeKind.Unspecified),
                    1,
                    "333333333",
                    "دورة تدريبية",
                    8,
                },
                {
                    17,
                    new DateTime(2025, 10, 12, 17, 17, 13, 0, DateTimeKind.Unspecified),
                    1,
                    "The main service that contains subservices",
                    "الخدمة الرئيسية التي تحتوي على الخدمات الفرعية",
                    "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==",
                    true,
                    new DateTime(2025, 10, 12, 17, 17, 13, 0, DateTimeKind.Unspecified),
                    1,
                    "111111111",
                    "اجتماع",
                    12,
                },
                {
                    19,
                    new DateTime(2025, 10, 12, 17, 17, 38, 0, DateTimeKind.Unspecified),
                    1,
                    "User registration service",
                    "خدمة تسجيل المستخدمين في النظام",
                    "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==",
                    true,
                    new DateTime(2025, 10, 12, 17, 17, 38, 0, DateTimeKind.Unspecified),
                    1,
                    "222222222",
                    "اجتماع",
                    12,
                },
                {
                    20,
                    new DateTime(2025, 10, 12, 17, 17, 43, 0, DateTimeKind.Unspecified),
                    1,
                    "User registration service",
                    "خدمة تسجيل المستخدمين في النظام",
                    "NjQxZTQwY2QtNmJkNy00NTVlLTg5Y2MtMWQyYmYyZmI1MGJhLnBuZw==",
                    true,
                    new DateTime(2025, 10, 12, 17, 17, 43, 0, DateTimeKind.Unspecified),
                    1,
                    "3333333333",
                    "اجتماع",
                    12,
                },
                {
                    21,
                    new DateTime(2025, 10, 12, 17, 17, 48, 0, DateTimeKind.Unspecified),
                    1,
                    "User registration service",
                    "خدمة تسجيل المستخدمين في النظام",
                    "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==",
                    true,
                    new DateTime(2025, 10, 12, 17, 17, 48, 0, DateTimeKind.Unspecified),
                    1,
                    "1111111111",
                    "ورشة عمل",
                    13,
                },
                {
                    22,
                    new DateTime(2025, 10, 12, 17, 18, 51, 0, DateTimeKind.Unspecified),
                    1,
                    "User registration service",
                    "خدمة تسجيل المستخدمين في النظام",
                    "ODc0M2FjZDYtMmE4Ny00OWIwLTg3ZjctMjE3YjA3MGViZmQ1LnBuZw==",
                    true,
                    new DateTime(2025, 10, 12, 17, 18, 51, 0, DateTimeKind.Unspecified),
                    1,
                    "22222222222",
                    "ورشة عمل",
                    13,
                },
            }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(schema: "Setting", table: "CompanyActivity", keyColumn: "Id", keyValue: 1);

        migrationBuilder.DeleteData(schema: "Setting", table: "CompanyActivity", keyColumn: "Id", keyValue: 2);

        migrationBuilder.DeleteData(schema: "Setting", table: "CompanyActivity", keyColumn: "Id", keyValue: 3);

        migrationBuilder.DeleteData(schema: "Setting", table: "CompanyActivity", keyColumn: "Id", keyValue: 4);

        migrationBuilder.DeleteData(schema: "Setting", table: "CompanyActivity", keyColumn: "Id", keyValue: 5);

        migrationBuilder.DeleteData(schema: "Setting", table: "CompanyActivity", keyColumn: "Id", keyValue: 6);

        migrationBuilder.DeleteData(schema: "Setting", table: "CompanyActivity", keyColumn: "Id", keyValue: 7);

        migrationBuilder.DeleteData(schema: "Setting", table: "CompanyActivity", keyColumn: "Id", keyValue: 8);

        migrationBuilder.DeleteData(schema: "Setting", table: "CompanyActivity", keyColumn: "Id", keyValue: 9);

        migrationBuilder.DeleteData(schema: "Setting", table: "CompanyActivity", keyColumn: "Id", keyValue: 10);

        migrationBuilder.DeleteData(schema: "Setting", table: "EntityTypes", keyColumn: "Id", keyValue: 2);

        migrationBuilder.DeleteData(schema: "Setting", table: "EntityTypes", keyColumn: "Id", keyValue: 3);

        migrationBuilder.DeleteData(schema: "Setting", table: "EntityTypes", keyColumn: "Id", keyValue: 5);

        migrationBuilder.DeleteData(schema: "Setting", table: "EntityTypes", keyColumn: "Id", keyValue: 6);

        migrationBuilder.DeleteData(schema: "Setting", table: "EntityTypes", keyColumn: "Id", keyValue: 7);

        migrationBuilder.DeleteData(schema: "Setting", table: "EntityTypes", keyColumn: "Id", keyValue: 8);

        migrationBuilder.DeleteData(schema: "Setting", table: "EntityTypes", keyColumn: "Id", keyValue: 9);

        migrationBuilder.DeleteData(schema: "Master", table: "Service", keyColumn: "Id", keyValue: 14);

        migrationBuilder.DeleteData(schema: "Master", table: "Service", keyColumn: "Id", keyValue: 15);

        migrationBuilder.DeleteData(schema: "Master", table: "Service", keyColumn: "Id", keyValue: 16);

        migrationBuilder.DeleteData(schema: "Master", table: "Service", keyColumn: "Id", keyValue: 17);

        migrationBuilder.DeleteData(schema: "Master", table: "Service", keyColumn: "Id", keyValue: 19);

        migrationBuilder.DeleteData(schema: "Master", table: "Service", keyColumn: "Id", keyValue: 20);

        migrationBuilder.DeleteData(schema: "Master", table: "Service", keyColumn: "Id", keyValue: 21);

        migrationBuilder.DeleteData(schema: "Master", table: "Service", keyColumn: "Id", keyValue: 22);

        migrationBuilder.DeleteData(schema: "Setting", table: "EntityTypes", keyColumn: "Id", keyValue: 1);

        migrationBuilder.DeleteData(schema: "Setting", table: "EntityTypes", keyColumn: "Id", keyValue: 4);

        migrationBuilder.DeleteData(schema: "Master", table: "Service", keyColumn: "Id", keyValue: 8);

        migrationBuilder.DeleteData(schema: "Master", table: "Service", keyColumn: "Id", keyValue: 12);

        migrationBuilder.DeleteData(schema: "Master", table: "Service", keyColumn: "Id", keyValue: 13);
    }
}
