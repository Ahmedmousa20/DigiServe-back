using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class makeFkLinkedAccoundIdNotNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingCommercial_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercial_New");

            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingCommercialModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercialModification");

            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingConsumptive_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingConsumptiveModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptiveModification");

            migrationBuilder.DropForeignKey(
                name: "FK_Commercial_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "Commercial");

            migrationBuilder.DropForeignKey(
                name: "FK_CommercialModification_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "CommercialModification");

            migrationBuilder.DropForeignKey(
                name: "FK_Conference_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropForeignKey(
                name: "FK_ConferenceModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "ConferenceModification");

            migrationBuilder.DropForeignKey(
                name: "FK_Consumptive_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "Consumptive");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsumptiveModification_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "ConsumptiveModification");

            migrationBuilder.DropForeignKey(
                name: "FK_Forum_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropForeignKey(
                name: "FK_ForumModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "ForumModification");

            migrationBuilder.DropForeignKey(
                name: "FK_Informative_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.DropForeignKey(
                name: "FK_InformativeModification_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.DropForeignKey(
                name: "FK_Seminar_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropForeignKey(
                name: "FK_SeminarModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "SeminarModification");

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "SeminarModification",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "Seminar_New",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "InformativeModification",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "Informative",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "ForumModification",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "Forum_New",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "ConsumptiveModification",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "Consumptive",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "ConferenceModification",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "Conference_New",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "CommercialModification",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "Commercial",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptiveModification",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercialModification",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingCommercial_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingCommercialModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercialModification",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingConsumptive_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingConsumptiveModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptiveModification",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Commercial_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "Commercial",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialModification_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "CommercialModification",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Conference_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "Conference_New",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ConferenceModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "ConferenceModification",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Consumptive_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "Consumptive",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumptiveModification_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "ConsumptiveModification",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Forum_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "Forum_New",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ForumModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "ForumModification",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Informative_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "Informative",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InformativeModification_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "InformativeModification",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Seminar_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "Seminar_New",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SeminarModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "SeminarModification",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingCommercial_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercial_New");

            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingCommercialModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercialModification");

            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingConsumptive_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingConsumptiveModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptiveModification");

            migrationBuilder.DropForeignKey(
                name: "FK_Commercial_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "Commercial");

            migrationBuilder.DropForeignKey(
                name: "FK_CommercialModification_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "CommercialModification");

            migrationBuilder.DropForeignKey(
                name: "FK_Conference_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropForeignKey(
                name: "FK_ConferenceModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "ConferenceModification");

            migrationBuilder.DropForeignKey(
                name: "FK_Consumptive_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "Consumptive");

            migrationBuilder.DropForeignKey(
                name: "FK_ConsumptiveModification_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "ConsumptiveModification");

            migrationBuilder.DropForeignKey(
                name: "FK_Forum_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropForeignKey(
                name: "FK_ForumModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "ForumModification");

            migrationBuilder.DropForeignKey(
                name: "FK_Informative_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.DropForeignKey(
                name: "FK_InformativeModification_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.DropForeignKey(
                name: "FK_Seminar_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropForeignKey(
                name: "FK_SeminarModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "SeminarModification");

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "SeminarModification",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "Seminar_New",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "InformativeModification",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "Informative",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "ForumModification",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "Forum_New",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "ConsumptiveModification",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "Consumptive",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "ConferenceModification",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "Conference_New",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "CommercialModification",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "Commercial",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptiveModification",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercialModification",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingCommercial_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingCommercialModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercialModification",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingConsumptive_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingConsumptiveModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptiveModification",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Commercial_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "Commercial",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CommercialModification_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "CommercialModification",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Conference_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "Conference_New",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ConferenceModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "ConferenceModification",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Consumptive_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "Consumptive",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ConsumptiveModification_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "ConsumptiveModification",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Forum_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "Forum_New",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ForumModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "ForumModification",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Informative_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "Informative",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InformativeModification_LinkedAccount_FKLinkedAccountId",
                schema: "Exhibition",
                table: "InformativeModification",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Seminar_New_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "Seminar_New",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SeminarModification_LinkedAccount_FKLinkedAccountId",
                schema: "Summit",
                table: "SeminarModification",
                column: "FKLinkedAccountId",
                principalSchema: "Accounts",
                principalTable: "LinkedAccount",
                principalColumn: "Id");
        }
    }
}
