using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace eservice.infrastructure.Migrations.StoredProcedure;

/// <inheritdoc />
public partial class Sp_Status : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        string sql =
            @" create or ALTER            PROCEDURE [dbo].[Lookup_Status_GetAllStatus]   
                                                                   @PageSize                                  INT,
                                                                   @PageNumber                                INT,
																   @OrderBy                                   NVARCHAR(250)  = 'CreationDate',
                                                                   @SortDir                                   NVARCHAR(10)   = 'DESC',
																   @Name  nvarchar(250) = null,
																   @NameAr  nvarchar(250) = null,
																   @IsActive  bit = null,
																   @StatusIds  nvarchar(max) = null
AS
BEGIN
     DECLARE @countrows DECIMAL;
-- Insert statements for procedure here
SELECT
	s.[Id]
   ,[Name]
   ,NameAr
   ,[IsActive]
   ,s.[CreationDate]
   ,s.[CreationUserId]
   ,s.[LastUpdateDate]
   ,s.[LastUpdateUserId]
   ,creationup.FullNameAr AS CreationUserName
   ,lastupdateup.FullNameAr AS LastUpdateUserName
FROM Lookup.Status s
LEFT JOIN Login.UserProfile creationup
	ON s.CreationUserId = creationup.Id
LEFT JOIN Login.UserProfile lastupdateup
	ON s.LastUpdateUserId = lastupdateup.Id
WHERE (Name LIKE '%' + @Name + '%'
OR @Name IS NULL)
and (NameAr LIKE '%' + @NameAr + '%'
OR @NameAr IS NULL)
AND (IsActive = @IsActive
OR @IsActive IS NULL)
AND (s.Id IN (SELECT
		*
	FROM [dbo].[splitstring](@StatusIds))
OR @StatusIds IS NULL)

ORDER BY CASE
	WHEN @OrderBy = N'Name' AND
		@SortDir = 'ASC' THEN Name
END ASC,
CASE
	WHEN @OrderBy = N'Name' AND
		@SortDir = 'DESC' THEN Name
END DESC,
CASE
	WHEN @OrderBy = N'NameAr' AND
		@SortDir = 'ASC' THEN NameAr
END ASC,
CASE
	WHEN @OrderBy = N'NameAr' AND
		@SortDir = 'DESC' THEN NameAr
END DESC,
CASE
	WHEN @OrderBy = N'CreationDate' AND
		@SortDir = 'ASC' THEN s.CreationDate
END ASC,
CASE
	WHEN @OrderBy = N'CreationDate' AND
		@SortDir = 'DESC' THEN s.CreationDate
END DESC,
CASE
	WHEN @OrderBy = N'IsActive' AND
		@SortDir = 'ASC' THEN IsActive
END ASC,
CASE
	WHEN @OrderBy = N'IsActive' AND
		@SortDir = 'DESC' THEN IsActive
END DESC
OFFSET (@PageNumber - 1) * (@PageSize) ROWS FETCH NEXT (@PageSize) ROWS ONLY;
SET @countrows = (SELECT
		COUNT(s.Id)
	FROM Lookup.Status s
	LEFT JOIN Login.UserProfile creationup
		ON s.CreationUserId = creationup.Id
	LEFT JOIN Login.UserProfile lastupdateup
		ON s.LastUpdateUserId = lastupdateup.Id
	WHERE (Name LIKE '%' + @Name + '%'
	OR @Name IS NULL)
	and (NameAr LIKE '%' + @NameAr + '%'
OR @NameAr IS NULL)
	AND (IsActive = @IsActive
	OR @IsActive IS NULL)
	AND (s.Id IN (SELECT
			*
		FROM [dbo].[splitstring](@StatusIds))
	OR @StatusIds IS NULL));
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
