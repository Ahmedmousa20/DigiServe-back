using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class ModifyingUserProfile : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "BirthDate",
            table: "AspNetUserProfiles",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
        );

        migrationBuilder.AddColumn<int>(
            name: "EducationLevelId",
            table: "AspNetUserProfiles",
            type: "int",
            nullable: false,
            defaultValue: 0
        );

        migrationBuilder.UpdateData(
            table: "AspNetUserProfiles",
            keyColumn: "Id",
            keyValue: 1,
            columns: new[] { "BirthDate", "EducationLevelId" },
            values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 }
        );

        migrationBuilder.UpdateData(
            table: "AspNetUserProfiles",
            keyColumn: "Id",
            keyValue: 2,
            columns: new[] { "BirthDate", "EducationLevelId" },
            values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 }
        );

        migrationBuilder.UpdateData(
            table: "AspNetUserProfiles",
            keyColumn: "Id",
            keyValue: 3,
            columns: new[] { "BirthDate", "EducationLevelId" },
            values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 }
        );

        migrationBuilder.UpdateData(
            table: "AspNetUserProfiles",
            keyColumn: "Id",
            keyValue: 4,
            columns: new[] { "BirthDate", "EducationLevelId" },
            values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 }
        );

        migrationBuilder.UpdateData(
            table: "AspNetUserProfiles",
            keyColumn: "Id",
            keyValue: 5,
            columns: new[] { "BirthDate", "EducationLevelId" },
            values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "BirthDate", table: "AspNetUserProfiles");

        migrationBuilder.DropColumn(name: "EducationLevelId", table: "AspNetUserProfiles");
    }
}
