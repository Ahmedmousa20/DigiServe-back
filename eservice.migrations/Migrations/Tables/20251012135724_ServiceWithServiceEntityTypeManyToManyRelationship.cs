using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Tables
{
    /// <inheritdoc />
    public partial class ServiceWithServiceEntityTypeManyToManyRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(schema: "Lookup", table: "Lookup", keyColumn: "Id", keyValue: 1);

            migrationBuilder.DeleteData(schema: "Lookup", table: "Lookup", keyColumn: "Id", keyValue: 2);

            migrationBuilder.DeleteData(schema: "Lookup", table: "Lookup", keyColumn: "Id", keyValue: 3);

            migrationBuilder.DeleteData(schema: "Lookup", table: "Lookup", keyColumn: "Id", keyValue: 4);

            migrationBuilder.CreateTable(
                name: "Service",
                schema: "Master",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    DescriptionAr = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ParentServiceId = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Service", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Service_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_Service_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_Service_Service_ParentServiceId",
                        column: x => x.ParentServiceId,
                        principalSchema: "Master",
                        principalTable: "Service",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "ServiceEntityType",
                schema: "Master",
                columns: table => new
                {
                    FkServiceId = table.Column<int>(type: "int", nullable: false),
                    FkEntityTypeId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreationUserId = table.Column<int>(type: "int", nullable: true),
                    LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceEntityType", x => new { x.FkServiceId, x.FkEntityTypeId });
                    table.ForeignKey(
                        name: "FK_ServiceEntityType_AspNetUserProfiles_CreationUserId",
                        column: x => x.CreationUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_ServiceEntityType_AspNetUserProfiles_LastUpdateUserId",
                        column: x => x.LastUpdateUserId,
                        principalTable: "AspNetUserProfiles",
                        principalColumn: "Id"
                    );
                    table.ForeignKey(
                        name: "FK_ServiceEntityType_EntityType_FkEntityTypeId",
                        column: x => x.FkEntityTypeId,
                        principalSchema: "Setting",
                        principalTable: "EntityType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_ServiceEntityType_Service_FkServiceId",
                        column: x => x.FkServiceId,
                        principalSchema: "Master",
                        principalTable: "Service",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_Service_CreationUserId",
                schema: "Master",
                table: "Service",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Service_LastUpdateUserId",
                schema: "Master",
                table: "Service",
                column: "LastUpdateUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Service_ParentServiceId",
                schema: "Master",
                table: "Service",
                column: "ParentServiceId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_ServiceEntityType_CreationUserId",
                schema: "Master",
                table: "ServiceEntityType",
                column: "CreationUserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_ServiceEntityType_FkEntityTypeId",
                schema: "Master",
                table: "ServiceEntityType",
                column: "FkEntityTypeId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_ServiceEntityType_LastUpdateUserId",
                schema: "Master",
                table: "ServiceEntityType",
                column: "LastUpdateUserId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "ServiceEntityType", schema: "Master");

            migrationBuilder.DropTable(name: "Service", schema: "Master");

            migrationBuilder.InsertData(
                schema: "Lookup",
                table: "Lookup",
                columns: new[]
                {
                    "Id",
                    "CreationDate",
                    "CreationUserId",
                    "FkLookupTypeId",
                    "IsActive",
                    "LastUpdateDate",
                    "LastUpdateUserId",
                    "LookupAr",
                    "LookupEn",
                },
                values: new object[,]
                {
                    {
                        1,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        5,
                        true,
                        null,
                        null,
                        "إستفسارات",
                        "Inquiries",
                    },
                    {
                        2,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        5,
                        true,
                        null,
                        null,
                        "شكاوي",
                        "Complaints",
                    },
                    {
                        3,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        5,
                        true,
                        null,
                        null,
                        "فعاليات",
                        "Events",
                    },
                    {
                        4,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        null,
                        5,
                        true,
                        null,
                        null,
                        "عروض",
                        "Offers",
                    },
                }
            );
        }
    }
}
