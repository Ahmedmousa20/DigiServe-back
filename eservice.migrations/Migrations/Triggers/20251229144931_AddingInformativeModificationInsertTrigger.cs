using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Triggers
{
    /// <inheritdoc />
    public partial class AddingInformativeModificationInsertTrigger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                @"CREATE OR ALTER TRIGGER [Exhibition].[TR_InformativeModification_Audit_I]
ON [Exhibition].[InformativeModification]
AFTER INSERT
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
        CAST(i.Id AS NVARCHAR(128)),
        N'Exhibition.InformativeModification',
        N'__ROW__',                 -- indicates record creation
        NULL,                       -- no old value on insert
        (SELECT i.* FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
        SYSUTCDATETIME(),
        CAST(i.CreationUserId AS NVARCHAR(256)),
        (SELECT TOP 1 FullNameAr
         FROM [dbo].[AspNetUserProfiles]
         WHERE Id = i.CreationUserId),
        N'InformativeModification',
        CASE
            WHEN i.EventLayoutDocId IS NOT NULL
              OR i.MunicipalLicenseDocId IS NOT NULL
              OR i.BokkEventLocationDocId IS NOT NULL
              OR i.GeneralEventPlanDocId IS NOT NULL
              OR i.ProductOwnershipDocId IS NOT NULL
              OR i.WorkplanDocId IS NOT NULL
            THEN 1 ELSE 0
        END
    FROM inserted i;
END;
GO"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS [Exhibition].[TR_InformativeModification_Audit_I];");
        }
    }
}
