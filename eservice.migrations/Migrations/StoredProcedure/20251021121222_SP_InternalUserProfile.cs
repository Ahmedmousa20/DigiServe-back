using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.StoredProcedure;

/// <inheritdoc />
public partial class SP_InternalUserProfile : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        string sql =
            @" create or ALTER PROCEDURE [dbo].[dbo_InternalUserProfile_GetAllInternalUserProfile]
    @PageSize        INT,
    @PageNumber      INT,
    @OrderBy         NVARCHAR(250) = N'CreationDate',  
    @SortDir         NVARCHAR(10)  = N'ASC',          
    @FullNameEn      NVARCHAR(256) = NULL,
    @FullNameAr      NVARCHAR(256) = NULL,
    @NationalId      NVARCHAR(50)  = NULL,
    @Email           NVARCHAR(250) = NULL,
    @PhoneNumber     NVARCHAR(50)  = NULL,
    @FkJobId         INT           = NULL,
    @FkDepartmentId  INT           = NULL,
    @IsActive        BIT           = NULL,
    @FkUserId        NVARCHAR(450) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CountRows DECIMAL(18,0);

    ----------------------------------------------------
    -- Main Query: Filtering + Dynamic Ordering + Paging
    ----------------------------------------------------
    SELECT
        iup.[Id],
        iup.[FkUserId],
        iup.[FullNameEn],
        iup.[FullNameAr],
        iup.[NationalId],
        iup.[Email],
        iup.[PhoneNumber],
        iup.[FkJobId],
        iup.[FkDepartmentId],
        iup.[IsActive],
		job.[LookupAr]       AS jobAr,
        job.[LookupEn]       AS jobEn,
        dept.[LookupAr]      AS departmentAr,
        dept.[LookupEn]      AS departmentEn,
		COALESCE((
			SELECT r.[Id], r.RoleName AS roleName , r.RoleNameAr AS roleNameAr
			FROM [dbo].[AspNetUserRoles] ur
			JOIN [dbo].[AspNetRoles]     r ON r.[Id] = ur.[RoleId]
			WHERE ur.[UserId] = iup.[FkUserId]
			FOR JSON PATH
		), '[]') AS rolesToUser
    FROM [dbo].[AspNetInternalUserProfile] AS iup
	LEFT JOIN [Lookup].[Lookup] job
        ON iup.[FkJobId] = job.[Id]
    LEFT JOIN [Lookup].[Lookup] dept
        ON iup.[FkDepartmentId] = dept.[Id]
    WHERE
        (@FullNameEn     IS NULL OR iup.[FullNameEn]    LIKE N'%' + @FullNameEn    + N'%') AND
        (@FullNameAr     IS NULL OR iup.[FullNameAr]    LIKE N'%' + @FullNameAr    + N'%') AND
        (@NationalId     IS NULL OR iup.[NationalId]    LIKE N'%' + @NationalId    + N'%') AND
        (@Email          IS NULL OR iup.[Email]         LIKE N'%' + @Email         + N'%') AND
        (@PhoneNumber    IS NULL OR iup.[PhoneNumber]   LIKE N'%' + @PhoneNumber   + N'%') AND
        (@FkJobId        IS NULL OR iup.[FkJobId]       = @FkJobId) AND
        (@FkDepartmentId IS NULL OR iup.[FkDepartmentId]= @FkDepartmentId) AND
        (@IsActive       IS NULL OR iup.[IsActive]      = @IsActive) AND
        (@FkUserId       IS NULL OR iup.[FkUserId]      = @FkUserId)
    ORDER BY
        CASE WHEN @SortDir = N'ASC'  AND @OrderBy = N'FullNameEn'     THEN iup.[FullNameEn]     END ASC,
        CASE WHEN @SortDir = N'DESC' AND @OrderBy = N'FullNameEn'     THEN iup.[FullNameEn]     END DESC,
        CASE WHEN @SortDir = N'ASC'  AND @OrderBy = N'FullNameAr'     THEN iup.[FullNameAr]     END ASC,
        CASE WHEN @SortDir = N'DESC' AND @OrderBy = N'FullNameAr'     THEN iup.[FullNameAr]     END DESC,
        CASE WHEN @SortDir = N'ASC'  AND @OrderBy = N'NationalId'     THEN iup.[NationalId]     END ASC,
        CASE WHEN @SortDir = N'DESC' AND @OrderBy = N'NationalId'     THEN iup.[NationalId]     END DESC,
        CASE WHEN @SortDir = N'ASC'  AND @OrderBy = N'Email'          THEN iup.[Email]          END ASC,
        CASE WHEN @SortDir = N'DESC' AND @OrderBy = N'Email'          THEN iup.[Email]          END DESC,
        CASE WHEN @SortDir = N'ASC'  AND @OrderBy = N'PhoneNumber'    THEN iup.[PhoneNumber]    END ASC,
        CASE WHEN @SortDir = N'DESC' AND @OrderBy = N'PhoneNumber'    THEN iup.[PhoneNumber]    END DESC,
        CASE WHEN @SortDir = N'ASC'  AND @OrderBy = N'FkJobId'        THEN iup.[FkJobId]        END ASC,
        CASE WHEN @SortDir = N'DESC' AND @OrderBy = N'FkJobId'        THEN iup.[FkJobId]        END DESC,
        CASE WHEN @SortDir = N'ASC'  AND @OrderBy = N'FkDepartmentId' THEN iup.[FkDepartmentId] END ASC,
        CASE WHEN @SortDir = N'DESC' AND @OrderBy = N'FkDepartmentId' THEN iup.[FkDepartmentId] END DESC,
        CASE WHEN @SortDir = N'ASC'  AND @OrderBy = N'IsActive'       THEN iup.[IsActive]       END ASC,
        CASE WHEN @SortDir = N'DESC' AND @OrderBy = N'IsActive'       THEN iup.[IsActive]       END DESC,
        CASE WHEN @SortDir = N'ASC'  AND @OrderBy = N'FkUserId'       THEN iup.[FkUserId]       END ASC,
        CASE WHEN @SortDir = N'DESC' AND @OrderBy = N'FkUserId'       THEN iup.[FkUserId]       END DESC,
		CASE WHEN @SortDir = N'ASC'  AND @OrderBy = N'CreationDate'   THEN iup.[CreationDate]   END ASC,
        CASE WHEN @SortDir = N'DESC' AND @OrderBy = N'CreationDate'   THEN iup.[CreationDate]   END DESC
    OFFSET (@PageNumber - 1) * (@PageSize) ROWS
    FETCH NEXT (@PageSize) ROWS ONLY;

    -----------------------------------------
    -- Count total items for pagination
    -----------------------------------------
    SELECT @CountRows = COUNT(*)
    FROM [dbo].[AspNetInternalUserProfile] AS iup
    WHERE
        (@FullNameEn     IS NULL OR iup.[FullNameEn]    LIKE N'%' + @FullNameEn    + N'%') AND
        (@FullNameAr     IS NULL OR iup.[FullNameAr]    LIKE N'%' + @FullNameAr    + N'%') AND
        (@NationalId     IS NULL OR iup.[NationalId]    LIKE N'%' + @NationalId    + N'%') AND
        (@Email          IS NULL OR iup.[Email]         LIKE N'%' + @Email         + N'%') AND
        (@PhoneNumber    IS NULL OR iup.[PhoneNumber]   LIKE N'%' + @PhoneNumber   + N'%') AND
        (@FkJobId        IS NULL OR iup.[FkJobId]       = @FkJobId) AND
        (@FkDepartmentId IS NULL OR iup.[FkDepartmentId]= @FkDepartmentId) AND
        (@IsActive       IS NULL OR iup.[IsActive]      = @IsActive) AND
        (@FkUserId       IS NULL OR iup.[FkUserId]      = @FkUserId);

    -----------------------------------------
    -- Pagination Summary
    -----------------------------------------
    SELECT
        CEILING(@CountRows * 1.0 / NULLIF(@PageSize, 0)) AS TotalPages,
        @PageNumber AS CurrentPage,
        @PageSize   AS PageSize,
        @CountRows  AS TotalItems;
END


";
        migrationBuilder.Sql(sql);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder) { }
}
