using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class makingFkTargetEntityNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingCommercialTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "AccompanyingCommercialTargetEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingConsumptiveTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "AccompanyingConsumptiveTargetEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_ConferenceTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "ConferenceTargetEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_ForumTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "ForumTargetEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_SeminarTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "SeminarTargetEntities");

            migrationBuilder.AlterColumn<int>(
                name: "FkTargetEntity",
                schema: "Summit",
                table: "SeminarTargetEntities",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FkTargetEntity",
                schema: "Summit",
                table: "ForumTargetEntities",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FkTargetEntity",
                schema: "Summit",
                table: "ConferenceTargetEntities",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FkTargetEntity",
                schema: "Summit",
                table: "AccompanyingConsumptiveTargetEntities",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FkTargetEntity",
                schema: "Summit",
                table: "AccompanyingCommercialTargetEntities",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingCommercialTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "AccompanyingCommercialTargetEntities",
                column: "FkTargetEntity",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingConsumptiveTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "AccompanyingConsumptiveTargetEntities",
                column: "FkTargetEntity",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ConferenceTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "ConferenceTargetEntities",
                column: "FkTargetEntity",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ForumTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "ForumTargetEntities",
                column: "FkTargetEntity",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SeminarTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "SeminarTargetEntities",
                column: "FkTargetEntity",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingCommercialTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "AccompanyingCommercialTargetEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_AccompanyingConsumptiveTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "AccompanyingConsumptiveTargetEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_ConferenceTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "ConferenceTargetEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_ForumTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "ForumTargetEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_SeminarTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "SeminarTargetEntities");

            migrationBuilder.AlterColumn<int>(
                name: "FkTargetEntity",
                schema: "Summit",
                table: "SeminarTargetEntities",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FkTargetEntity",
                schema: "Summit",
                table: "ForumTargetEntities",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FkTargetEntity",
                schema: "Summit",
                table: "ConferenceTargetEntities",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FkTargetEntity",
                schema: "Summit",
                table: "AccompanyingConsumptiveTargetEntities",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FkTargetEntity",
                schema: "Summit",
                table: "AccompanyingCommercialTargetEntities",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingCommercialTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "AccompanyingCommercialTargetEntities",
                column: "FkTargetEntity",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AccompanyingConsumptiveTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "AccompanyingConsumptiveTargetEntities",
                column: "FkTargetEntity",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConferenceTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "ConferenceTargetEntities",
                column: "FkTargetEntity",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ForumTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "ForumTargetEntities",
                column: "FkTargetEntity",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SeminarTargetEntities_Lookup_FkTargetEntity",
                schema: "Summit",
                table: "SeminarTargetEntities",
                column: "FkTargetEntity",
                principalSchema: "Lookup",
                principalTable: "Lookup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
