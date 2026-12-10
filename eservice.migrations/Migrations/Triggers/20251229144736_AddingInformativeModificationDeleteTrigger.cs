using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Triggers
{
    /// <inheritdoc />
    public partial class AddingInformativeModificationDeleteTrigger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                @"CREATE OR ALTER   TRIGGER [Exhibition].[TR_InformativeModification_Audit_D]
ON [Exhibition].[InformativeModification]
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [Log].[InformativeChangeLog]
    (
        TransactionId,
        RequestNumber,
        TableName,
        FieldName,
        FieldValueWas,
        FieldValueIs,
        DateModified,
        ChangeUserID,
        ChangeUserName,
        RequestType,
        IsAttachment
    )
    SELECT
        NEWID(),
        CAST(d.RequestNumber AS NVARCHAR(128)),
        N'Exhibition.InformativeModification',
        N'__ROW__',
        (SELECT d.* FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
        NULL,
        SYSUTCDATETIME(),
        CAST(d.LastUpdateUserId AS NVARCHAR(256)),
        (SELECT TOP 1 FullNameAr FROM [dbo].[AspNetUserProfiles] WHERE Id = d.LastUpdateUserId),
        N'InformativeModification',
        CASE
            WHEN d.EventLayoutDocId IS NOT NULL
              OR d.MunicipalLicenseDocId IS NOT NULL
              OR d.BokkEventLocationDocId IS NOT NULL
              OR d.GeneralEventPlanDocId IS NOT NULL
              OR d.ProductOwnershipDocId IS NOT NULL
              OR d.WorkplanDocId IS NOT NULL
            THEN 1 ELSE 0
        END
    FROM deleted d;
END;
GO"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS [Exhibition].[TR_InformativeModification_Audit_D];");
        }
    }
}
