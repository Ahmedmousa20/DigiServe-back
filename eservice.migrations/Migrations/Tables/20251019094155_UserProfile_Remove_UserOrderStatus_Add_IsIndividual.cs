using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class UserProfile_Remove_UserOrderStatus_Add_IsIndividual : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "OrderStatus", table: "AspNetUserProfiles");

        migrationBuilder.AddColumn<bool>(
            name: "IsIndividual",
            table: "AspNetUserProfiles",
            type: "bit",
            nullable: false,
            defaultValue: false
        );

        migrationBuilder.UpdateData(
            table: "AspNetUserProfiles",
            keyColumn: "Id",
            keyValue: 1,
            column: "IsIndividual",
            value: false
        );

        migrationBuilder.UpdateData(
            table: "AspNetUserProfiles",
            keyColumn: "Id",
            keyValue: 2,
            column: "IsIndividual",
            value: false
        );

        migrationBuilder.UpdateData(
            table: "AspNetUserProfiles",
            keyColumn: "Id",
            keyValue: 3,
            column: "IsIndividual",
            value: false
        );

        migrationBuilder.UpdateData(
            table: "AspNetUserProfiles",
            keyColumn: "Id",
            keyValue: 4,
            column: "IsIndividual",
            value: false
        );

        migrationBuilder.UpdateData(
            table: "AspNetUserProfiles",
            keyColumn: "Id",
            keyValue: 5,
            column: "IsIndividual",
            value: false
        );

        migrationBuilder.CreateIndex(
            name: "IX_LinkedAccount_EntityTypeId",
            schema: "Orders",
            table: "LinkedAccount",
            column: "EntityTypeId"
        );

        migrationBuilder.AddForeignKey(
            name: "FK_LinkedAccount_EntityTypes_EntityTypeId",
            schema: "Orders",
            table: "LinkedAccount",
            column: "EntityTypeId",
            principalSchema: "Setting",
            principalTable: "EntityTypes",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_LinkedAccount_EntityTypes_EntityTypeId",
            schema: "Orders",
            table: "LinkedAccount"
        );

        migrationBuilder.DropIndex(name: "IX_LinkedAccount_EntityTypeId", schema: "Orders", table: "LinkedAccount");

        migrationBuilder.DropColumn(name: "IsIndividual", table: "AspNetUserProfiles");

        migrationBuilder.AddColumn<int>(
            name: "OrderStatus",
            table: "AspNetUserProfiles",
            type: "int",
            nullable: false,
            defaultValue: 0
        );

        migrationBuilder.UpdateData(
            table: "AspNetUserProfiles",
            keyColumn: "Id",
            keyValue: 1,
            column: "OrderStatus",
            value: 0
        );

        migrationBuilder.UpdateData(
            table: "AspNetUserProfiles",
            keyColumn: "Id",
            keyValue: 2,
            column: "OrderStatus",
            value: 0
        );

        migrationBuilder.UpdateData(
            table: "AspNetUserProfiles",
            keyColumn: "Id",
            keyValue: 3,
            column: "OrderStatus",
            value: 0
        );

        migrationBuilder.UpdateData(
            table: "AspNetUserProfiles",
            keyColumn: "Id",
            keyValue: 4,
            column: "OrderStatus",
            value: 0
        );

        migrationBuilder.UpdateData(
            table: "AspNetUserProfiles",
            keyColumn: "Id",
            keyValue: 5,
            column: "OrderStatus",
            value: 0
        );
    }
}
