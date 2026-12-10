using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class Add_Missing_TablesVV : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "EntityTypes",
            schema: "Setting",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                NameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Link = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                ParentEntityTypeId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EntityTypes", x => x.Id);
                table.ForeignKey(
                    name: "FK_EntityTypes_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_EntityTypes_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_EntityTypes_EntityTypes_ParentEntityTypeId",
                    column: x => x.ParentEntityTypeId,
                    principalSchema: "Setting",
                    principalTable: "EntityTypes",
                    principalColumn: "Id"
                );
            }
        );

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
                Icon = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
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
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "CompanyActivity",
            schema: "Setting",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                ExternalActivityId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                NameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EntityTypeId = table.Column<int>(type: "int", nullable: true),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CompanyActivity", x => x.Id);
                table.ForeignKey(
                    name: "FK_CompanyActivity_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CompanyActivity_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_CompanyActivity_EntityTypes_EntityTypeId",
                    column: x => x.EntityTypeId,
                    principalSchema: "Setting",
                    principalTable: "EntityTypes",
                    principalColumn: "Id"
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "SupportService",
            schema: "Master",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                Icon = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                FkEntityTypeId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SupportService", x => x.Id);
                table.ForeignKey(
                    name: "FK_SupportService_AspNetUserProfiles_CreationUserId",
                    column: x => x.CreationUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SupportService_AspNetUserProfiles_LastUpdateUserId",
                    column: x => x.LastUpdateUserId,
                    principalTable: "AspNetUserProfiles",
                    principalColumn: "Id"
                );
                table.ForeignKey(
                    name: "FK_SupportService_EntityTypes_FkEntityTypeId",
                    column: x => x.FkEntityTypeId,
                    principalSchema: "Setting",
                    principalTable: "EntityTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade
                );
            }
        );

        migrationBuilder.CreateTable(
            name: "ServiceEntityType",
            schema: "Master",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                FkServiceId = table.Column<int>(type: "int", nullable: false),
                FkEntityTypeId = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreationUserId = table.Column<int>(type: "int", nullable: true),
                LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServiceEntityType", x => x.Id);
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
                    name: "FK_ServiceEntityType_EntityTypes_FkEntityTypeId",
                    column: x => x.FkEntityTypeId,
                    principalSchema: "Setting",
                    principalTable: "EntityTypes",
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
            name: "IX_CompanyActivity_CreationUserId",
            schema: "Setting",
            table: "CompanyActivity",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CompanyActivity_EntityTypeId",
            schema: "Setting",
            table: "CompanyActivity",
            column: "EntityTypeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_CompanyActivity_LastUpdateUserId",
            schema: "Setting",
            table: "CompanyActivity",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EntityTypes_CreationUserId",
            schema: "Setting",
            table: "EntityTypes",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EntityTypes_LastUpdateUserId",
            schema: "Setting",
            table: "EntityTypes",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_EntityTypes_ParentEntityTypeId",
            schema: "Setting",
            table: "EntityTypes",
            column: "ParentEntityTypeId"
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
            name: "IX_ServiceEntityType_FkServiceId",
            schema: "Master",
            table: "ServiceEntityType",
            column: "FkServiceId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_ServiceEntityType_LastUpdateUserId",
            schema: "Master",
            table: "ServiceEntityType",
            column: "LastUpdateUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SupportService_CreationUserId",
            schema: "Master",
            table: "SupportService",
            column: "CreationUserId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SupportService_FkEntityTypeId",
            schema: "Master",
            table: "SupportService",
            column: "FkEntityTypeId"
        );

        migrationBuilder.CreateIndex(
            name: "IX_SupportService_LastUpdateUserId",
            schema: "Master",
            table: "SupportService",
            column: "LastUpdateUserId"
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "CompanyActivity", schema: "Setting");

        migrationBuilder.DropTable(name: "ServiceEntityType", schema: "Master");

        migrationBuilder.DropTable(name: "SupportService", schema: "Master");

        migrationBuilder.DropTable(name: "Service", schema: "Master");

        migrationBuilder.DropTable(name: "EntityTypes", schema: "Setting");
    }
}
