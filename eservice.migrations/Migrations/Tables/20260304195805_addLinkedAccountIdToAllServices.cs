using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class addLinkedAccountIdToAllServices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "SeminarModification",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "Seminar_New",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "InformativeModification",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "Informative",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "ForumModification",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "Forum_New",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "ConsumptiveModification",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "Consumptive",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "ConferenceModification",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "Conference_New",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "CommercialModification",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "Commercial",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptiveModification",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercialModification",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SeminarModification_FKLinkedAccountId",
                schema: "Summit",
                table: "SeminarModification",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Seminar_New_FKLinkedAccountId",
                schema: "Summit",
                table: "Seminar_New",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_InformativeModification_FKLinkedAccountId",
                schema: "Exhibition",
                table: "InformativeModification",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Informative_FKLinkedAccountId",
                schema: "Exhibition",
                table: "Informative",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_ForumModification_FKLinkedAccountId",
                schema: "Summit",
                table: "ForumModification",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Forum_New_FKLinkedAccountId",
                schema: "Summit",
                table: "Forum_New",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumptiveModification_FKLinkedAccountId",
                schema: "Exhibition",
                table: "ConsumptiveModification",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Consumptive_FKLinkedAccountId",
                schema: "Exhibition",
                table: "Consumptive",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceModification_FKLinkedAccountId",
                schema: "Summit",
                table: "ConferenceModification",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Conference_New_FKLinkedAccountId",
                schema: "Summit",
                table: "Conference_New",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_CommercialModification_FKLinkedAccountId",
                schema: "Exhibition",
                table: "CommercialModification",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Commercial_FKLinkedAccountId",
                schema: "Exhibition",
                table: "Commercial",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_AccompanyingConsumptiveModification_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptiveModification",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_AccompanyingConsumptive_New_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptive_New",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_AccompanyingCommercialModification_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercialModification",
                column: "FKLinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_AccompanyingCommercial_New_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercial_New",
                column: "FKLinkedAccountId");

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

            migrationBuilder.DropIndex(
                name: "IX_SeminarModification_FKLinkedAccountId",
                schema: "Summit",
                table: "SeminarModification");

            migrationBuilder.DropIndex(
                name: "IX_Seminar_New_FKLinkedAccountId",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropIndex(
                name: "IX_InformativeModification_FKLinkedAccountId",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.DropIndex(
                name: "IX_Informative_FKLinkedAccountId",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.DropIndex(
                name: "IX_ForumModification_FKLinkedAccountId",
                schema: "Summit",
                table: "ForumModification");

            migrationBuilder.DropIndex(
                name: "IX_Forum_New_FKLinkedAccountId",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropIndex(
                name: "IX_ConsumptiveModification_FKLinkedAccountId",
                schema: "Exhibition",
                table: "ConsumptiveModification");

            migrationBuilder.DropIndex(
                name: "IX_Consumptive_FKLinkedAccountId",
                schema: "Exhibition",
                table: "Consumptive");

            migrationBuilder.DropIndex(
                name: "IX_ConferenceModification_FKLinkedAccountId",
                schema: "Summit",
                table: "ConferenceModification");

            migrationBuilder.DropIndex(
                name: "IX_Conference_New_FKLinkedAccountId",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropIndex(
                name: "IX_CommercialModification_FKLinkedAccountId",
                schema: "Exhibition",
                table: "CommercialModification");

            migrationBuilder.DropIndex(
                name: "IX_Commercial_FKLinkedAccountId",
                schema: "Exhibition",
                table: "Commercial");

            migrationBuilder.DropIndex(
                name: "IX_AccompanyingConsumptiveModification_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptiveModification");

            migrationBuilder.DropIndex(
                name: "IX_AccompanyingConsumptive_New_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropIndex(
                name: "IX_AccompanyingCommercialModification_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercialModification");

            migrationBuilder.DropIndex(
                name: "IX_AccompanyingCommercial_New_FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercial_New");

            migrationBuilder.DropColumn(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "SeminarModification");

            migrationBuilder.DropColumn(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "Seminar_New");

            migrationBuilder.DropColumn(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "InformativeModification");

            migrationBuilder.DropColumn(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "Informative");

            migrationBuilder.DropColumn(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "ForumModification");

            migrationBuilder.DropColumn(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "Forum_New");

            migrationBuilder.DropColumn(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "ConsumptiveModification");

            migrationBuilder.DropColumn(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "Consumptive");

            migrationBuilder.DropColumn(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "ConferenceModification");

            migrationBuilder.DropColumn(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "Conference_New");

            migrationBuilder.DropColumn(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "CommercialModification");

            migrationBuilder.DropColumn(
                name: "FKLinkedAccountId",
                schema: "Exhibition",
                table: "Commercial");

            migrationBuilder.DropColumn(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptiveModification");

            migrationBuilder.DropColumn(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingConsumptive_New");

            migrationBuilder.DropColumn(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercialModification");

            migrationBuilder.DropColumn(
                name: "FKLinkedAccountId",
                schema: "Summit",
                table: "AccompanyingCommercial_New");
        }
    }
}
