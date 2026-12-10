using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Context.Tables;

/// <inheritdoc />
public partial class Cancellation_Request_Add_AttachmentUrl : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "AttachmentUrl",
            schema: "Services",
            table: "CancellationRequest",
            type: "nvarchar(250)",
            maxLength: 250,
            nullable: false,
            defaultValue: ""
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "AttachmentUrl", schema: "Services", table: "CancellationRequest");
    }
}
