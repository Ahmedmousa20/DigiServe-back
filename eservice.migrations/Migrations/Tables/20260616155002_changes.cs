using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class changes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_TrainingCenter_FkLinkedAccountId",
            schema: "Accounts",
            table: "TrainingCenter"
        );

        migrationBuilder.UpdateData(
            schema: "Setting",
            table: "EntityTypes",
            keyColumn: "Id",
            keyValue: 12,
            column: "Link",
            value: "professional-scientific"
        );

        migrationBuilder.UpdateData(
            schema: "Setting",
            table: "EntityTypes",
            keyColumn: "Id",
            keyValue: 13,
            column: "Link",
            value: "chairitable-organization"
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
            values: new object[]
            {
                14,
                new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                null,
                true,
                null,
                null,
                "training-center",
                "Traning Center",
                "معاهد و مراكز تدريب",
                4,
            }
        );

        migrationBuilder.CreateIndex(
            name: "IX_TrainingCenter_FkLinkedAccountId",
            schema: "Accounts",
            table: "TrainingCenter",
            column: "FkLinkedAccountId",
            unique: true
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_TrainingCenter_FkLinkedAccountId",
            schema: "Accounts",
            table: "TrainingCenter"
        );

        migrationBuilder.DeleteData(schema: "Setting", table: "EntityTypes", keyColumn: "Id", keyValue: 14);

        migrationBuilder.UpdateData(
            schema: "Setting",
            table: "EntityTypes",
            keyColumn: "Id",
            keyValue: 12,
            column: "Link",
            value: "/"
        );

        migrationBuilder.UpdateData(
            schema: "Setting",
            table: "EntityTypes",
            keyColumn: "Id",
            keyValue: 13,
            column: "Link",
            value: "/"
        );

        migrationBuilder.CreateIndex(
            name: "IX_TrainingCenter_FkLinkedAccountId",
            schema: "Accounts",
            table: "TrainingCenter",
            column: "FkLinkedAccountId"
        );
    }
}
