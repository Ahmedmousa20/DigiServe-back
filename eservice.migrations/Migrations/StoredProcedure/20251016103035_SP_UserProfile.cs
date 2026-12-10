using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infra.Migrations.StoredProcedure;

/// <inheritdoc />
public partial class SP_UserProfile : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        string sql =
            @" create or ALTER             PROCEDURE [dbo].[Login_UserProfile_GetAllUserProfile]   
    @PageSize          INT,
    @PageNumber        INT,
    @OrderBy           NVARCHAR(250) = 'CreationDate',
    @SortDir           NVARCHAR(10)  = 'DESC',
    @FullName          NVARCHAR(250) = NULL,
    @FullNameAr        NVARCHAR(250) = NULL,
    @FirstName         NVARCHAR(250) = NULL,
    @FirstNameAr       NVARCHAR(250) = NULL,
    @MiddleName        NVARCHAR(250) = NULL,
    @MiddleNameAr      NVARCHAR(250) = NULL,
    @LastName          NVARCHAR(250) = NULL,
    @LastNameAr        NVARCHAR(250) = NULL,
    @NationalId        NVARCHAR(250) = NULL,
    @PassportNumber    NVARCHAR(250) = NULL,
    @Address           NVARCHAR(250) = NULL,
    @Email             NVARCHAR(250) = NULL,
    @PhoneNumber       NVARCHAR(250) = NULL,
    @Phone             NVARCHAR(250) = NULL,
    @JobTitle          NVARCHAR(250) = NULL,
    @JobTitleAr        NVARCHAR(250) = NULL,
    @ManagementName    NVARCHAR(250) = NULL,
    @CommissionName    NVARCHAR(250) = NULL,
    @FkGenderId        INT = NULL,
    @FkUserId          NVARCHAR(250) = NULL,
    @IsSecret          BIT = NULL,
    @FkCityId          INT = NULL,
    @IsEventLeader     BIT = NULL,
    @CanPrint          BIT = NULL,
	@IsActive          BIT = NULL,
    @UserProfileIds    NVARCHAR(MAX) = NULL,
    @UserName		   NVARCHAR(MAX) = NULL,
    @FkJobId		   INT = NULL,
    @FkDepartmentId		   INT = NULL
AS
BEGIN
    DECLARE @countrows DECIMAL;

    SELECT
        up.[Id]
       ,up.[FullNameEn]
       ,up.[FullNameAr]
       ,up.[NationalId]
       ,up.[PassportNumber]
       ,up.[Address]
       ,up.[Email]
       ,up.[PhoneNumber]
       ,up.[Phone]
       ,up.[CommissionName]
       ,up.[FkGenderId]
       ,up.[FkUserId]
       ,up.[ProfilePhoto]
       ,up.[FkCityId]
	   ,up.[IsActive]
       ,up.[CreationDate]
       ,up.[CreationUserId]
       ,up.[LastUpdateDate]
       ,up.[LastUpdateUserId]
	   ,job.[LookupAr] as JobAr
       ,job.[LookupEn] as JobEn
	   ,department.[LookupAr] as DepartmentAr
       ,department.[LookupEn] as DepartmentEn
	   ,u.UserName
    FROM [dbo].[AspNetUserProfiles] up
    LEFT JOIN [Lookup].[Lookup] job
        ON up.[FkJobId] = job.Id
	LEFT JOIN [Lookup].[Lookup] department
        ON up.[FkDepartmentId] = department.Id
	JOIN [dbo].[AspNetUsers] u
		ON up.FkUserId = u.Id
    WHERE (up.FullNameEn LIKE '%' + @FullName + '%'
	    OR up.FullNameAr LIKE '%' + @FullName + '%'
        OR @FullName IS NULL)
        AND (up.NationalId LIKE '%' + @NationalId + '%'
        OR @NationalId IS NULL)
        AND (up.PassportNumber LIKE '%' + @PassportNumber + '%'
        OR @PassportNumber IS NULL)
        AND (up.Address LIKE '%' + @Address + '%'
        OR @Address IS NULL)
        AND (up.Email LIKE '%' + @Email + '%'
        OR @Email IS NULL)
        AND (up.PhoneNumber LIKE '%' + @PhoneNumber + '%'
        OR @PhoneNumber IS NULL)
        AND (up.Phone LIKE '%' + @Phone + '%'
        OR @Phone IS NULL)
        AND (up.CommissionName LIKE '%' + @CommissionName + '%'
        OR @CommissionName IS NULL)
        AND (up.FkGenderId = @FkGenderId
        OR @FkGenderId IS NULL)
        AND (up.FkUserId LIKE '%' + @FkUserId + '%'
        OR @FkUserId IS NULL)
        AND (up.FkCityId = @FkCityId
        OR @FkCityId IS NULL)
		AND (up.IsActive = @IsActive
        OR @IsActive IS NULL)
		AND (up.[FkJobId] = @FkJobId
        OR @FkJobId IS NULL)
		AND (up.[FkDepartmentId] = @FkDepartmentId
        OR @FkDepartmentId IS NULL)
        AND (up.Id IN (SELECT * FROM [dbo].[splitstring](@UserProfileIds))
        OR @UserProfileIds IS NULL)
		AND (u.UserName LIKE '%' + @UserName + '%'
        OR @UserName IS NULL)
    ORDER BY CASE
        WHEN @OrderBy = N'FullNameAr' AND @SortDir = 'ASC' THEN up.FullNameAr
    END ASC,
    CASE
        WHEN @OrderBy = N'FullNameAr' AND @SortDir = 'DESC' THEN up.FullNameAr
    END DESC,
    CASE
        WHEN @OrderBy = N'NationalId' AND @SortDir = 'ASC' THEN up.NationalId
    END ASC,
    CASE
        WHEN @OrderBy = N'NationalId' AND @SortDir = 'DESC' THEN up.NationalId
    END DESC,
    CASE
        WHEN @OrderBy = N'PassportNumber' AND @SortDir = 'ASC' THEN up.PassportNumber
    END ASC,
    CASE
        WHEN @OrderBy = N'PassportNumber' AND @SortDir = 'DESC' THEN up.PassportNumber
    END DESC,
    CASE
        WHEN @OrderBy = N'Address' AND @SortDir = 'ASC' THEN up.Address
    END ASC,
    CASE
        WHEN @OrderBy = N'Address' AND @SortDir = 'DESC' THEN up.Address
    END DESC,
    CASE
        WHEN @OrderBy = N'Email' AND @SortDir = 'ASC' THEN up.Email
    END ASC,
    CASE
        WHEN @OrderBy = N'Email' AND @SortDir = 'DESC' THEN up.Email
    END DESC,
    CASE
        WHEN @OrderBy = N'PhoneNumber' AND @SortDir = 'ASC' THEN up.PhoneNumber
    END ASC,
    CASE
        WHEN @OrderBy = N'PhoneNumber' AND @SortDir = 'DESC' THEN up.PhoneNumber
    END DESC,
    CASE
        WHEN @OrderBy = N'Phone' AND @SortDir = 'ASC' THEN up.Phone
    END ASC,
    CASE
        WHEN @OrderBy = N'Phone' AND @SortDir = 'DESC' THEN up.Phone
    END DESC,
    CASE
        WHEN @OrderBy = N'CommissionName' AND @SortDir = 'ASC' THEN up.CommissionName
    END ASC,
    CASE
        WHEN @OrderBy = N'CommissionName' AND @SortDir = 'DESC' THEN up.CommissionName
    END DESC,
    CASE
        WHEN @OrderBy = N'FkGenderId' AND @SortDir = 'ASC' THEN up.FkGenderId
    END ASC,
    CASE
        WHEN @OrderBy = N'FkGenderId' AND @SortDir = 'DESC' THEN up.FkGenderId
    END DESC,
    CASE
        WHEN @OrderBy = N'FkUserId' AND @SortDir = 'ASC' THEN up.FkUserId
    END ASC,
    CASE
        WHEN @OrderBy = N'FkUserId' AND @SortDir = 'DESC' THEN up.FkUserId
    END DESC,
    CASE
        WHEN @OrderBy = N'FkCityId' AND @SortDir = 'ASC' THEN up.FkCityId
    END ASC,
    CASE
        WHEN @OrderBy = N'FkCityId' AND @SortDir = 'DESC' THEN up.FkCityId
    END DESC,
    CASE
        WHEN @OrderBy = N'IsActive' AND @SortDir = 'DESC' THEN up.IsActive
    END DESC,
    CASE
        WHEN @OrderBy = N'CreationDate' AND @SortDir = 'ASC' THEN up.CreationDate
    END ASC,
    CASE
        WHEN @OrderBy = N'CreationDate' AND @SortDir = 'DESC' THEN up.CreationDate
    END DESC
    OFFSET (@PageNumber - 1) * (@PageSize) ROWS FETCH NEXT (@PageSize) ROWS ONLY;

    SET @countrows = (SELECT
        COUNT(up.Id)
    FROM [dbo].[AspNetUserProfiles] up
    LEFT JOIN [Lookup].[Lookup] job
        ON up.[FkJobId] = job.Id
	LEFT JOIN [Lookup].[Lookup] department
        ON up.[FkDepartmentId] = department.Id
	JOIN [dbo].[AspNetUsers] u
		ON up.FkUserId = u.Id
    WHERE (up.FullNameEn LIKE '%' + @FullName + '%'
	    OR up.FullNameAr LIKE '%' + @FullName + '%'
        OR @FullName IS NULL)
        AND (up.NationalId LIKE '%' + @NationalId + '%'
        OR @NationalId IS NULL)
        AND (up.PassportNumber LIKE '%' + @PassportNumber + '%'
        OR @PassportNumber IS NULL)
        AND (up.Address LIKE '%' + @Address + '%'
        OR @Address IS NULL)
        AND (up.Email LIKE '%' + @Email + '%'
        OR @Email IS NULL)
        AND (up.PhoneNumber LIKE '%' + @PhoneNumber + '%'
        OR @PhoneNumber IS NULL)
        AND (up.Phone LIKE '%' + @Phone + '%'
        OR @Phone IS NULL)
        AND (up.CommissionName LIKE '%' + @CommissionName + '%'
        OR @CommissionName IS NULL)
        AND (up.FkGenderId = @FkGenderId
        OR @FkGenderId IS NULL)
        AND (up.FkUserId LIKE '%' + @FkUserId + '%'
        OR @FkUserId IS NULL)
        AND (up.FkCityId = @FkCityId
        OR @FkCityId IS NULL)
		   AND (up.IsActive = @IsActive
        OR @IsActive IS NULL)
		AND (up.[FkJobId] = @FkJobId
        OR @FkJobId IS NULL)
		AND (up.[FkDepartmentId] = @FkDepartmentId
        OR @FkDepartmentId IS NULL)
		AND (u.UserName LIKE '%' + @UserName + '%'
        OR @UserName IS NULL)
        AND (up.Id IN (SELECT * FROM [dbo].[splitstring](@UserProfileIds))
        OR @UserProfileIds IS NULL));

    SELECT
        CEILING(@countrows / @PageSize) AS TotalPages
       ,@PageNumber AS CurrentPage
       ,@PageSize AS PageSize
       ,@countrows AS TotalItems;
END






";
        migrationBuilder.Sql(sql);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder) { }
}
