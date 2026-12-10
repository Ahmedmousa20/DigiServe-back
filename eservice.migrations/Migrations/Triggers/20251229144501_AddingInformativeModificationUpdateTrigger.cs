using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.Triggers
{
    /// <inheritdoc />
    public partial class AddingInformativeModificationUpdateTrigger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                @"CREATE OR ALTER   TRIGGER [Exhibition].[TR_InformativeModification_Audit_U]
ON [Exhibition].[InformativeModification]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    WITH src AS
    (
        SELECT
            i.Id,
            i.RequestNumber,
            OldJson = (SELECT d.* FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
            NewJson = (SELECT i.* FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
        FROM inserted i
        JOIN deleted  d ON d.Id = i.Id
    ),
    diff AS
    (
        SELECT
            s.Id,
            s.RequestNumber,
            jNew.[key]   AS FieldName,
            jOld.[value] AS FieldValueWas,
            jNew.[value] AS FieldValueIs
        FROM src s
        CROSS APPLY OPENJSON(s.NewJson) jNew
        CROSS APPLY OPENJSON(s.OldJson) jOld
        WHERE jOld.[key] = jNew.[key]
          AND ISNULL(CONVERT(NVARCHAR(MAX), jOld.[value]), N'')
           <> ISNULL(CONVERT(NVARCHAR(MAX), jNew.[value]), N'')
    )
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
        N'Exhibition.InformativeModification',   -- TableName
        d.FieldName,

        -- ===== FieldValueWas (translate FK values) =====
        CASE d.FieldName
            WHEN 'FKRegionId' THEN (
                SELECT TOP 1 LookupEn
                FROM [Lookup].[LookUp]
                WHERE Id = TRY_CAST(d.FieldValueWas AS INT)
            )
            WHEN 'FKCityId' THEN (
                SELECT TOP 1 SubLookupEn
                FROM [Lookup].[SubLookup]
                WHERE Id = TRY_CAST(d.FieldValueWas AS INT)
            )
            WHEN 'FKLocationCategoryId' THEN (
                SELECT TOP 1 Name
                FROM [Setting].[EnumValue]
                WHERE Id = TRY_CAST(d.FieldValueWas AS INT)
            )
            WHEN 'FKLocationId' THEN (
                SELECT TOP 1 COALESCE(NameAr, NameEn)
                FROM [Accounts].[CapabilitiesHeadquarter]
                WHERE Id = TRY_CAST(d.FieldValueWas AS INT)
            )
            WHEN 'FKServiceId' THEN (
                SELECT TOP 1 COALESCE(NameAr, NameEn, Name)
                FROM [Master].[Service]
                WHERE Id = TRY_CAST(d.FieldValueWas AS INT)
            )
            WHEN 'CreationUserId' THEN (
                SELECT TOP 1 FullNameAr
                FROM [dbo].[AspNetUserProfiles]
                WHERE Id = TRY_CAST(d.FieldValueWas AS INT)
            )
            WHEN 'LastUpdateUserId' THEN (
                SELECT TOP 1 FullNameAr
                FROM [dbo].[AspNetUserProfiles]
                WHERE Id = TRY_CAST(d.FieldValueWas AS INT)
            )
            ELSE CONVERT(NVARCHAR(MAX), d.FieldValueWas)
        END AS FieldValueWas,

        -- ===== FieldValueIs (translate FK values) =====
        CASE d.FieldName
            WHEN 'FKRegionId' THEN (
                SELECT TOP 1 LookupEn
                FROM [Lookup].[LookUp]
                WHERE Id = TRY_CAST(d.FieldValueIs AS INT)
            )
            WHEN 'FKCityId' THEN (
                SELECT TOP 1 SubLookupEn
                FROM [Lookup].[SubLookup]
                WHERE Id = TRY_CAST(d.FieldValueIs AS INT)
            )
            WHEN 'FKLocationCategoryId' THEN (
                SELECT TOP 1 Name
                FROM [Setting].[EnumValue]
                WHERE Id = TRY_CAST(d.FieldValueIs AS INT)
            )
            WHEN 'FKLocationId' THEN (
                SELECT TOP 1 COALESCE(NameAr, NameEn)
                FROM [Accounts].[CapabilitiesHeadquarter]
                WHERE Id = TRY_CAST(d.FieldValueIs AS INT)
            )
            WHEN 'FKServiceId' THEN (
                SELECT TOP 1 COALESCE(NameAr, NameEn, Name)
                FROM [Master].[Service]
                WHERE Id = TRY_CAST(d.FieldValueIs AS INT)
            )
            WHEN 'CreationUserId' THEN (
                SELECT TOP 1 FullNameAr
                FROM [dbo].[AspNetUserProfiles]
                WHERE Id = TRY_CAST(d.FieldValueIs AS INT)
            )
            WHEN 'LastUpdateUserId' THEN (
                SELECT TOP 1 FullNameAr
                FROM [dbo].[AspNetUserProfiles]
                WHERE Id = TRY_CAST(d.FieldValueIs AS INT)
            )
            ELSE CONVERT(NVARCHAR(MAX), d.FieldValueIs)
        END AS FieldValueIs,

        SYSUTCDATETIME(),
        CAST(i.LastUpdateUserId AS NVARCHAR(256)),
        (SELECT TOP 1 FullNameAr FROM [dbo].[AspNetUserProfiles] WHERE Id = i.LastUpdateUserId),
        N'InformativeModification',
        CASE WHEN d.FieldName LIKE N'%DocId' THEN 1 ELSE 0 END
    FROM diff d
    JOIN inserted i ON i.Id = d.Id;
END;
GO"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS [Exhibition].[TR_InformativeModification_Audit_U];");
        }
    }
}
