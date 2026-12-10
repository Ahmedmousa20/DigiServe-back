using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace infra.Migrations.Tables;

/// <inheritdoc />
public partial class Add_Missing_Tables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        //migrationBuilder.DropForeignKey(name: "FK_ContactUs_Status_StatusId", schema: "Master", table: "ContactUs");

        //migrationBuilder.DropForeignKey(name: "FK_LinkedAccounts_EntityType_EntityTypeId", table: "LinkedAccounts");

        // migrationBuilder.DropTable(name: "ServiceEntityType", schema: "Master");

        // migrationBuilder.DropTable(name: "EntityType", schema: "Setting");

        //migrationBuilder.DropTable(name: "Service", schema: "Master");

        //  migrationBuilder.DropIndex(name: "IX_LinkedAccounts_EntityTypeId", table: "LinkedAccounts");

        //  migrationBuilder.DropIndex(name: "IX_ContactUs_StatusId", schema: "Master", table: "ContactUs");

        // migrationBuilder.DropColumn(name: "EntityTypeId", table: "LinkedAccounts");

        // migrationBuilder.DropColumn(name: "CommercialRegistrationNumber", schema: "Master", table: "ContactUs");

        //  migrationBuilder.DropColumn(name: "Email", schema: "Master", table: "ContactUs");

        // migrationBuilder.DropColumn(name: "EstablishmentName", schema: "Master", table: "ContactUs");

        //   migrationBuilder.DropColumn(name: "MessageContent", schema: "Master", table: "ContactUs");

        //migrationBuilder.DropColumn(name: "MessageTitle", schema: "Master", table: "ContactUs");

        // migrationBuilder.DropColumn(name: "Name", schema: "Master", table: "ContactUs");

        // migrationBuilder.DropColumn(name: "NationalId", schema: "Master", table: "ContactUs");

        // migrationBuilder.DropColumn(name: "StatusId", schema: "Master", table: "ContactUs");

        //migrationBuilder.DropColumn(name: "SubmittedAt", schema: "Master", table: "ContactUs");

        //migrationBuilder.RenameColumn(
        //    name: "PhoneNumber",
        //    schema: "Master",
        //    table: "ContactUs",
        //    newName: "ContactReason"
        //);

        //migrationBuilder.RenameColumn(
        //    name: "MessageTypeId",
        //    schema: "Master",
        //    table: "ContactUs",
        //    newName: "FkLookupId"
        //);

        //migrationBuilder.RenameIndex(
        //    name: "IX_ContactUs_MessageTypeId",
        //    schema: "Master",
        //    table: "ContactUs",
        //    newName: "IX_ContactUs_FkLookupId"
        //);

        //migrationBuilder.AddForeignKey(
        //    name: "FK_ContactUs_Lookup_FkLookupId",
        //    schema: "Master",
        //    table: "ContactUs",
        //    column: "FkLookupId",
        //    principalSchema: "Lookup",
        //    principalTable: "Lookup",
        //    principalColumn: "Id",
        //    onDelete: ReferentialAction.Cascade
        //);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // migrationBuilder.DropForeignKey(name: "FK_ContactUs_Lookup_FkLookupId", schema: "Master", table: "ContactUs");

        //migrationBuilder.RenameColumn(
        //    name: "FkLookupId",
        //    schema: "Master",
        //    table: "ContactUs",
        //    newName: "MessageTypeId"
        //);

        //migrationBuilder.RenameColumn(
        //    name: "ContactReason",
        //    schema: "Master",
        //    table: "ContactUs",
        //    newName: "PhoneNumber"
        //);

        //migrationBuilder.RenameIndex(
        //    name: "IX_ContactUs_FkLookupId",
        //    schema: "Master",
        //    table: "ContactUs",
        //    newName: "IX_ContactUs_MessageTypeId"
        //);

        //migrationBuilder.AddColumn<int>(
        //    name: "EntityTypeId",
        //    table: "LinkedAccounts",
        //    type: "int",
        //    nullable: false,
        //    defaultValue: 0
        //);

        //migrationBuilder.AddColumn<string>(
        //    name: "CommercialRegistrationNumber",
        //    schema: "Master",
        //    table: "ContactUs",
        //    type: "nvarchar(20)",
        //    maxLength: 20,
        //    nullable: false,
        //    defaultValue: ""
        //);

        //migrationBuilder.AddColumn<string>(
        //    name: "Email",
        //    schema: "Master",
        //    table: "ContactUs",
        //    type: "nvarchar(50)",
        //    maxLength: 50,
        //    nullable: false,
        //    defaultValue: ""
        //);

        //migrationBuilder.AddColumn<string>(
        //    name: "EstablishmentName",
        //    schema: "Master",
        //    table: "ContactUs",
        //    type: "nvarchar(250)",
        //    maxLength: 250,
        //    nullable: false,
        //    defaultValue: ""
        //);

        //migrationBuilder.AddColumn<string>(
        //    name: "MessageContent",
        //    schema: "Master",
        //    table: "ContactUs",
        //    type: "nvarchar(max)",
        //    nullable: false,
        //    defaultValue: ""
        //);

        //migrationBuilder.AddColumn<string>(
        //    name: "MessageTitle",
        //    schema: "Master",
        //    table: "ContactUs",
        //    type: "nvarchar(500)",
        //    maxLength: 500,
        //    nullable: false,
        //    defaultValue: ""
        //);

        //migrationBuilder.AddColumn<string>(
        //    name: "Name",
        //    schema: "Master",
        //    table: "ContactUs",
        //    type: "nvarchar(250)",
        //    maxLength: 250,
        //    nullable: false,
        //    defaultValue: ""
        //);

        //migrationBuilder.AddColumn<string>(
        //    name: "NationalId",
        //    schema: "Master",
        //    table: "ContactUs",
        //    type: "nvarchar(20)",
        //    maxLength: 20,
        //    nullable: false,
        //    defaultValue: ""
        //);

        //migrationBuilder.AddColumn<int>(
        //    name: "StatusId",
        //    schema: "Master",
        //    table: "ContactUs",
        //    type: "int",
        //    nullable: true
        //);

        //migrationBuilder.AddColumn<DateTime>(
        //    name: "SubmittedAt",
        //    schema: "Master",
        //    table: "ContactUs",
        //    type: "datetime2",
        //    nullable: false,
        //    defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)
        //);

        //migrationBuilder.CreateTable(
        //    name: "EntityType",
        //    schema: "Setting",
        //    columns: table => new
        //    {
        //        Id = table.Column<int>(type: "int", nullable: false),
        //        CreationUserId = table.Column<int>(type: "int", nullable: true),
        //        LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
        //        CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
        //        IsActive = table.Column<bool>(type: "bit", nullable: false),
        //        LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
        //        Link = table.Column<string>(type: "nvarchar(max)", nullable: false),
        //        Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
        //        NameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
        //    },
        //    constraints: table =>
        //    {
        //        table.PrimaryKey("PK_EntityType", x => x.Id);
        //        table.ForeignKey(
        //            name: "FK_EntityType_AspNetUserProfiles_CreationUserId",
        //            column: x => x.CreationUserId,
        //            principalTable: "AspNetUserProfiles",
        //            principalColumn: "Id"
        //        );
        //        table.ForeignKey(
        //            name: "FK_EntityType_AspNetUserProfiles_LastUpdateUserId",
        //            column: x => x.LastUpdateUserId,
        //            principalTable: "AspNetUserProfiles",
        //            principalColumn: "Id"
        //        );
        //    }
        //);

        //migrationBuilder.CreateTable(
        //    name: "Service",
        //    schema: "Master",
        //    columns: table => new
        //    {
        //        Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
        //        CreationUserId = table.Column<int>(type: "int", nullable: true),
        //        LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
        //        ParentServiceId = table.Column<int>(type: "int", nullable: true),
        //        CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
        //        Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
        //        DescriptionAr = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
        //        Icon = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
        //        IsActive = table.Column<bool>(type: "bit", nullable: false),
        //        LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
        //        Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
        //        NameAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
        //    },
        //    constraints: table =>
        //    {
        //        table.PrimaryKey("PK_Service", x => x.Id);
        //        table.ForeignKey(
        //            name: "FK_Service_AspNetUserProfiles_CreationUserId",
        //            column: x => x.CreationUserId,
        //            principalTable: "AspNetUserProfiles",
        //            principalColumn: "Id"
        //        );
        //        table.ForeignKey(
        //            name: "FK_Service_AspNetUserProfiles_LastUpdateUserId",
        //            column: x => x.LastUpdateUserId,
        //            principalTable: "AspNetUserProfiles",
        //            principalColumn: "Id"
        //        );
        //        table.ForeignKey(
        //            name: "FK_Service_Service_ParentServiceId",
        //            column: x => x.ParentServiceId,
        //            principalSchema: "Master",
        //            principalTable: "Service",
        //            principalColumn: "Id"
        //        );
        //    }
        //);

        //migrationBuilder.CreateTable(
        //    name: "ServiceEntityType",
        //    schema: "Master",
        //    columns: table => new
        //    {
        //        Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
        //        CreationUserId = table.Column<int>(type: "int", nullable: true),
        //        FkEntityTypeId = table.Column<int>(type: "int", nullable: false),
        //        FkServiceId = table.Column<int>(type: "int", nullable: false),
        //        LastUpdateUserId = table.Column<int>(type: "int", nullable: true),
        //        CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
        //        LastUpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
        //    },
        //    constraints: table =>
        //    {
        //        table.PrimaryKey("PK_ServiceEntityType", x => x.Id);
        //        table.ForeignKey(
        //            name: "FK_ServiceEntityType_AspNetUserProfiles_CreationUserId",
        //            column: x => x.CreationUserId,
        //            principalTable: "AspNetUserProfiles",
        //            principalColumn: "Id"
        //        );
        //        table.ForeignKey(
        //            name: "FK_ServiceEntityType_AspNetUserProfiles_LastUpdateUserId",
        //            column: x => x.LastUpdateUserId,
        //            principalTable: "AspNetUserProfiles",
        //            principalColumn: "Id"
        //        );
        //        table.ForeignKey(
        //            name: "FK_ServiceEntityType_EntityType_FkEntityTypeId",
        //            column: x => x.FkEntityTypeId,
        //            principalSchema: "Setting",
        //            principalTable: "EntityType",
        //            principalColumn: "Id",
        //            onDelete: ReferentialAction.Cascade
        //        );
        //        table.ForeignKey(
        //            name: "FK_ServiceEntityType_Service_FkServiceId",
        //            column: x => x.FkServiceId,
        //            principalSchema: "Master",
        //            principalTable: "Service",
        //            principalColumn: "Id",
        //            onDelete: ReferentialAction.Cascade
        //        );
        //    }
        //);

        //migrationBuilder.InsertData(
        //    schema: "Setting",
        //    table: "EntityType",
        //    columns: new[]
        //    {
        //        "Id",
        //        "CreationDate",
        //        "CreationUserId",
        //        "IsActive",
        //        "LastUpdateDate",
        //        "LastUpdateUserId",
        //        "Link",
        //        "Name",
        //        "NameAr",
        //    },
        //    values: new object[,]
        //    {
        //        {
        //            1,
        //            new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
        //            null,
        //            true,
        //            null,
        //            null,
        //            "/",
        //            "Exhibition and Converntion Companies",
        //            "شركات تنظيم المعارض والمؤتمرات",
        //        },
        //        {
        //            2,
        //            new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
        //            null,
        //            true,
        //            null,
        //            null,
        //            "/",
        //            "Private Sector Companies",
        //            "شركات ومؤسسات القطاع الخاص",
        //        },
        //        {
        //            3,
        //            new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
        //            null,
        //            true,
        //            null,
        //            null,
        //            "/",
        //            "Auction Companies",
        //            "شركات ومؤسسات المزادات",
        //        },
        //        {
        //            4,
        //            new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
        //            null,
        //            true,
        //            null,
        //            null,
        //            "/",
        //            "Govermental Account",
        //            "حساب الجهات الحكومية",
        //        },
        //        {
        //            5,
        //            new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
        //            null,
        //            true,
        //            null,
        //            null,
        //            "/",
        //            "NonProfit Organization Account",
        //            "حساب المنظمات غير الربحية",
        //        },
        //        {
        //            6,
        //            new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
        //            null,
        //            true,
        //            null,
        //            null,
        //            "/",
        //            "International Organization Account",
        //            "حساب المنظمات الدولية",
        //        },
        //        {
        //            7,
        //            new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
        //            null,
        //            true,
        //            null,
        //            null,
        //            "/",
        //            "Speakers",
        //            "المتحدثين",
        //        },
        //    }
        //);

        //migrationBuilder.CreateIndex(
        //    name: "IX_LinkedAccounts_EntityTypeId",
        //    table: "LinkedAccounts",
        //    column: "EntityTypeId"
        //);

        //migrationBuilder.CreateIndex(
        //    name: "IX_ContactUs_StatusId",
        //    schema: "Master",
        //    table: "ContactUs",
        //    column: "StatusId"
        //);

        //migrationBuilder.CreateIndex(
        //    name: "IX_EntityType_CreationUserId",
        //    schema: "Setting",
        //    table: "EntityType",
        //    column: "CreationUserId"
        //);

        //migrationBuilder.CreateIndex(
        //    name: "IX_EntityType_LastUpdateUserId",
        //    schema: "Setting",
        //    table: "EntityType",
        //    column: "LastUpdateUserId"
        //);

        //migrationBuilder.CreateIndex(
        //    name: "IX_Service_CreationUserId",
        //    schema: "Master",
        //    table: "Service",
        //    column: "CreationUserId"
        //);

        //migrationBuilder.CreateIndex(
        //    name: "IX_Service_LastUpdateUserId",
        //    schema: "Master",
        //    table: "Service",
        //    column: "LastUpdateUserId"
        //);

        //migrationBuilder.CreateIndex(
        //    name: "IX_Service_ParentServiceId",
        //    schema: "Master",
        //    table: "Service",
        //    column: "ParentServiceId"
        //);

        //migrationBuilder.CreateIndex(
        //    name: "IX_ServiceEntityType_CreationUserId",
        //    schema: "Master",
        //    table: "ServiceEntityType",
        //    column: "CreationUserId"
        //);

        //migrationBuilder.CreateIndex(
        //    name: "IX_ServiceEntityType_FkEntityTypeId",
        //    schema: "Master",
        //    table: "ServiceEntityType",
        //    column: "FkEntityTypeId"
        //);

        //migrationBuilder.CreateIndex(
        //    name: "IX_ServiceEntityType_FkServiceId",
        //    schema: "Master",
        //    table: "ServiceEntityType",
        //    column: "FkServiceId"
        //);

        //migrationBuilder.CreateIndex(
        //    name: "IX_ServiceEntityType_LastUpdateUserId",
        //    schema: "Master",
        //    table: "ServiceEntityType",
        //    column: "LastUpdateUserId"
        //);

        //migrationBuilder.AddForeignKey(
        //    name: "FK_ContactUs_MessageType_MessageTypeId",
        //    schema: "Master",
        //    table: "ContactUs",
        //    column: "MessageTypeId",
        //    principalSchema: "Lookup",
        //    principalTable: "MessageType",
        //    principalColumn: "Id",
        //    onDelete: ReferentialAction.Cascade
        //);

        //migrationBuilder.AddForeignKey(
        //    name: "FK_ContactUs_Status_StatusId",
        //    schema: "Master",
        //    table: "ContactUs",
        //    column: "StatusId",
        //    principalSchema: "Lookup",
        //    principalTable: "Status",
        //    principalColumn: "Id"
        //);

        //migrationBuilder.AddForeignKey(
        //    name: "FK_LinkedAccounts_EntityType_EntityTypeId",
        //    table: "LinkedAccounts",
        //    column: "EntityTypeId",
        //    principalSchema: "Setting",
        //    principalTable: "EntityType",
        //    principalColumn: "Id",
        //    onDelete: ReferentialAction.Cascade
        //);
    }
}
